using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RehabSim
{
    public class PuzlePalancas : PuzleConPasos
    {
        [Serializable]
        private struct Puesto
        {
            public Palanca palanca;
            public Transform pedestal;
        }

        // Altura a la que está montada la palanca en el pedestal, sobre el suelo
        private const float AlturaMontaje = 0.8f;

        [SerializeField] private AjustesPalanca ajustes;
        [SerializeField] private AjustesDificultadPalancas dificultad;
        [SerializeField] private AjustesPaciente paciente;
        [Tooltip("Se usan las primeras, tantas como pida la dificultad")]
        [SerializeField] private Puesto[] puestos;

        private readonly List<Palanca> orden = new List<Palanca>();
        private float[] alturasSuelo;
        private int siguiente;

        public IReadOnlyList<Palanca> Orden => orden;
        public AjustesDificultadPalancas Dificultad => dificultad;
        public override string NombreDificultad => dificultad.name;
        public override int Piezas => orden.Count;
        public override string Detalle => string.Join("-", orden.Select(palanca => palanca.Identidad.nombre));
        public override IEnumerable<SenalPalanca> Senales => orden.Select(palanca => palanca.Senal);

        private void Awake()
        {
            alturasSuelo = new float[puestos.Length];
            for (int i = 0; i < puestos.Length; i++) alturasSuelo[i] = puestos[i].pedestal.localPosition.y;
        }

        private void OnEnable()
        {
            foreach (Puesto puesto in puestos) puesto.palanca.Accionada += AlAccionar;
        }

        private void OnDisable()
        {
            foreach (Puesto puesto in puestos) puesto.palanca.Accionada -= AlAccionar;
        }

        // Coloca las palancas y elige el orden
        public override void Preparar()
        {
            StopAllCoroutines();
            siguiente = 0;
            orden.Clear();

            int cantidad = Mathf.Clamp(dificultad.numeroPalancas, 1, puestos.Length);
            for (int i = 0; i < puestos.Length; i++)
            {
                Transform pedestal = puestos[i].pedestal;
                Vector3 posicion = pedestal.localPosition;
                posicion.y = alturasSuelo[i] + paciente.alturaPalancas - AlturaMontaje;
                pedestal.localPosition = posicion;
                pedestal.gameObject.SetActive(i < cantidad);
                if (i < cantidad) orden.Add(puestos[i].palanca);
            }

            if (dificultad.ordenAleatorio) Barajar(orden);
            Rearmar();
            AvisarPreparado();
        }

        private void AlAccionar(Palanca palanca)
        {
            if (puzle.Resuelto) return;

            if (palanca != orden[siguiente])
            {
                foreach (Palanca otra in orden) otra.Activa = false;
                AvisarFallo(palanca.Senal, palanca.UltimaMano);
                StartCoroutine(RearmarTrasPausa());
                return;
            }

            siguiente++;
            AvisarAcierto(palanca.Senal, palanca.UltimaMano);
            if (siguiente == orden.Count) Terminar();
        }

        private IEnumerator RearmarTrasPausa()
        {
            yield return new WaitForSeconds(ajustes.pausaTrasError);
            Rearmar();
            AvisarRearmado();
        }

        private void Rearmar()
        {
            siguiente = 0;
            foreach (Palanca palanca in orden)
            {
                palanca.Subir();
                palanca.Activa = true;
            }
        }
    }
}
