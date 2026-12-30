using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Valve.VR.InteractionSystem;

namespace RehabSim
{
    // Hay que llevar cada engranaje a su eje. Con todos puestos, el mecanismo gira
    public class PuzleEngranajes : PuzleConPasos
    {
        [Serializable]
        private struct Mesa
        {
            public Transform soporte;
            [Tooltip("Donde descansa la pieza")]
            public Transform sitio;
        }

        // Altura a la que están montados en la sala, sobre el suelo
        private const float AlturaMontajeMesa = 0.8f;
        // Con el ratón cuesta acertar la profundidad, así que cuenta menos
        private const float ProfundidadConRaton = 0.2f;

        [SerializeField] private AjustesEngranajes ajustes;
        [SerializeField] private AjustesDificultadEngranajes dificultad;
        [SerializeField] private AjustesPaciente paciente;
        [Tooltip("Los ejes se reparten en su plano XY")]
        [SerializeField] private Transform mecanismo;
        [Tooltip("Altura del suelo de la sala, en su espacio local")]
        [SerializeField] private float alturaSuelo = 0.1f;
        [SerializeField] private Transform motor;
        [SerializeField] private Transform salida;
        [SerializeField] private IdentidadEngranaje identidadFija;
        [SerializeField] private EjeEngranaje[] ejes;
        [SerializeField] private Engranaje[] engranajes;
        [SerializeField] private Mesa[] mesas;

        private class Intento
        {
            public float tiempo;
            public bool avisado;
        }

        private readonly List<Engranaje> elegidos = new List<Engranaje>();
        private readonly Dictionary<Engranaje, Intento> intentos = new Dictionary<Engranaje, Intento>();
        private Engranaje[] puestos = new Engranaje[0];
        private float[] alturasMesa;
        private int[] dientes;
        private float[] direcciones;
        private float[] giros;
        private float giroMotor;
        private float tiempoGirando;

        // Los engranajes en juego, en el orden de sus ejes
        public IReadOnlyList<Engranaje> Elegidos => elegidos;
        public IReadOnlyList<EjeEngranaje> Ejes => ejes;
        public override string NombreDificultad => dificultad.name;
        public override int Piezas => elegidos.Count;
        public override string Detalle => string.Join("-", elegidos.Select(pieza => pieza.Identidad.nombre));
        public override IEnumerable<SenalPalanca> Senales => ejes.Take(elegidos.Count).Select(eje => eje.Senal);

        private void Awake()
        {
            alturasMesa = mesas.Select(mesa => mesa.soporte.localPosition.y).ToArray();
        }

        private void OnEnable()
        {
            foreach (Engranaje pieza in engranajes) pieza.Soltado += AlSoltar;
        }

        private void OnDisable()
        {
            foreach (Engranaje pieza in engranajes) pieza.Soltado -= AlSoltar;
        }

        public override void Preparar()
        {
            StopAllCoroutines();
            giroMotor = 0f;
            tiempoGirando = 0f;

            Elegir();
            ColocarMesas();
            ColocarEjes();
            AvisarPreparado();
        }

        private void Elegir()
        {
            int maximo = Mathf.Min(engranajes.Length, Mathf.Min(ejes.Length, mesas.Length));
            int cantidad = Mathf.Clamp(dificultad.numeroEngranajes, 1, maximo);

            List<Engranaje> bolsa = new List<Engranaje>(engranajes);
            if (dificultad.ordenAleatorio) Barajar(bolsa);
            elegidos.Clear();
            elegidos.AddRange(bolsa.Take(cantidad));
            puestos = new Engranaje[cantidad];

            intentos.Clear();
            foreach (Engranaje pieza in elegidos) intentos.Add(pieza, new Intento());
            foreach (Engranaje pieza in engranajes)
            {
                pieza.SoltarSinAvisar();
                pieza.gameObject.SetActive(elegidos.Contains(pieza));
            }
        }

        private void ColocarMesas()
        {
            List<Engranaje> reparto = new List<Engranaje>(elegidos);
            if (dificultad.ordenAleatorio) Barajar(reparto);

            for (int i = 0; i < mesas.Length; i++)
            {
                bool usada = i < reparto.Count;
                mesas[i].soporte.gameObject.SetActive(usada);
                if (!usada) continue;

                bool baja = paciente.piezasBajas && i % 2 == 1;
                float altura = baja
                    ? paciente.alturaPiezasBajas
                    : paciente.alturaMesas + (i % 3 - 1) * paciente.variacionMesas;
                Vector3 posicion = mesas[i].soporte.localPosition;
                posicion.y = alturasMesa[i] + altura - AlturaMontajeMesa;
                mesas[i].soporte.localPosition = posicion;
                reparto[i].DejarEn(mesas[i].sitio);
            }
        }

        // Pone los ejes en zigzag, a la distancia justa para que los dientes engranen
        private void ColocarEjes()
        {
            Vector3 centro = mecanismo.localPosition;
            centro.y = alturaSuelo + paciente.alturaMecanismo;
            mecanismo.localPosition = centro;

            int total = elegidos.Count + 2;
            dientes = new int[total];
            direcciones = new float[total];
            giros = new float[total];
            Vector2[] puntos = new Vector2[total];

            for (int i = 0; i < total; i++)
            {
                bool fijo = i == 0 || i == total - 1;
                dientes[i] = fijo ? identidadFija.dientes : elegidos[i - 1].Identidad.dientes;
                if (i == 0) continue;

                float angulo = i % 2 == 1 ? ajustes.zigzag : -ajustes.zigzag;
                float distancia = (dientes[i - 1] + dientes[i]) * ajustes.modulo / 2f;
                float radianes = angulo * Mathf.Deg2Rad;
                direcciones[i] = angulo;
                puntos[i] = puntos[i - 1] + new Vector2(Mathf.Cos(radianes), Mathf.Sin(radianes)) * distancia;
            }

            Vector2 minimo = puntos.Aggregate(Vector2.Min);
            Vector2 maximo = puntos.Aggregate(Vector2.Max);
            Vector2 mitad = (minimo + maximo) / 2f;
            CalcularGiros();

            Situar(motor, puntos[0] - mitad);
            Situar(salida, puntos[total - 1] - mitad);
            GirarFijos();
            for (int i = 0; i < ejes.Length; i++)
            {
                bool usado = i < elegidos.Count;
                ejes[i].gameObject.SetActive(usado);
                if (!usado) continue;
                Situar(ejes[i].transform, puntos[i + 1] - mitad);
                ejes[i].Mostrar(elegidos[i].Identidad, dificultad.huecosConColor, giros[i + 1]);
            }
        }

        private static void Situar(Transform pieza, Vector2 punto)
        {
            pieza.localPosition = new Vector3(punto.x, punto.y, pieza.localPosition.z);
        }

        // Cada engranaje gira al revés que el anterior, con un diente frente a un hueco
        private void CalcularGiros()
        {
            giros[0] = giroMotor;
            for (int i = 1; i < giros.Length; i++)
            {
                float fase = (direcciones[i] - giros[i - 1]) * dientes[i - 1] / 360f;
                giros[i] = direcciones[i] + 180f - (0.5f - fase) * 360f / dientes[i];
            }
        }

        private void GirarFijos()
        {
            motor.localRotation = Quaternion.Euler(0f, 0f, giros[0]);
            salida.localRotation = Quaternion.Euler(0f, 0f, giros[giros.Length - 1]);
        }

        private void Update()
        {
            if (puzle.Resuelto) Girar();
            else foreach (Engranaje pieza in elegidos) Vigilar(pieza);

            for (int i = 0; i < puestos.Length; i++)
            {
                if (puestos[i] == null) continue;
                Quaternion giro = mecanismo.rotation * Quaternion.Euler(0f, 0f, giros[i + 1]);
                puestos[i].Seguir(ejes[i].transform.position, giro);
            }
        }

        private void Girar()
        {
            // Espera a que la última pieza termine de encajar
            tiempoGirando += Time.deltaTime;
            float arranque = (tiempoGirando - ajustes.duracionEncaje) / ajustes.segundosArranque;
            giroMotor += ajustes.velocidadGiro * Mathf.Clamp01(arranque) * Time.deltaTime;
            CalcularGiros();
            GirarFijos();
        }

        private void Vigilar(Engranaje pieza)
        {
            if (pieza.Mano == null || puzle.Resuelto) return;

            int cercano = BuscarEje(pieza, pieza.Mano, out bool esElSuyo);
            Intento intento = intentos[pieza];
            if (cercano < 0)
            {
                intento.tiempo = 0f;
                intento.avisado = false;
            }
            else if (esElSuyo)
            {
                Encajar(pieza, cercano);
            }
            else
            {
                intento.tiempo += Time.deltaTime;
                if (intento.tiempo >= ajustes.segundosError) Fallar(pieza, cercano, pieza.Mano);
            }
        }

        private void AlSoltar(Engranaje pieza, Hand mano)
        {
            if (puzle.Resuelto || !intentos.ContainsKey(pieza)) return;
            int cercano = BuscarEje(pieza, mano, out bool esElSuyo);
            if (cercano < 0) return;
            if (esElSuyo) Encajar(pieza, cercano);
            else Fallar(pieza, cercano, mano);
            intentos[pieza].tiempo = 0f;
            intentos[pieza].avisado = false;
        }

        // Su eje tiene preferencia; si no está al alcance, el libre más cercano
        private int BuscarEje(Engranaje pieza, Hand mano, out bool esElSuyo)
        {
            int mejor = -1;
            float menor = dificultad.distanciaEncaje;
            esElSuyo = false;
            for (int i = 0; i < elegidos.Count; i++)
            {
                if (!ejes[i].Libre) continue;
                float distancia = Distancia(pieza, ejes[i], mano);
                if (distancia > dificultad.distanciaEncaje) continue;
                if (elegidos[i] == pieza)
                {
                    esElSuyo = true;
                    return i;
                }
                if (distancia > menor) continue;
                menor = distancia;
                mejor = i;
            }
            return mejor;
        }

        private float Distancia(Engranaje pieza, EjeEngranaje eje, Hand mano)
        {
            Vector3 separacion = mecanismo.InverseTransformVector(pieza.transform.position - eje.transform.position);
            if (mano != null && mano.noSteamVRFallbackCamera != null) separacion.z *= ProfundidadConRaton;
            return separacion.magnitude;
        }

        private void Encajar(Engranaje pieza, int indice)
        {
            Hand mano = pieza.Mano;
            puestos[indice] = pieza;
            ejes[indice].Ocupar();
            pieza.Colocar();
            AvisarAcierto(ejes[indice].Senal, mano);
            if (puestos.All(puesto => puesto != null)) Terminar();
        }

        private void Fallar(Engranaje pieza, int indice, Hand mano)
        {
            Intento intento = intentos[pieza];
            if (intento.avisado) return;
            intento.avisado = true;
            AvisarFallo(ejes[indice].Senal, mano);
            StartCoroutine(ApagarLuego(ejes[indice]));
        }

        private IEnumerator ApagarLuego(EjeEngranaje eje)
        {
            yield return new WaitForSeconds(ajustes.duracionAviso);
            if (eje.Libre) eje.Senal.Apagar();
        }
    }
}
