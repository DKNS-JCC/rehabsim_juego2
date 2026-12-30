using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RehabSim
{
    public class PuzlePalancas : MonoBehaviour
    {
        [Serializable]
        private struct Puesto
        {
            public Palanca palanca;
            public Transform pedestal;
        }

        // Altura a la que está montada la palanca en el pedestal, sobre el suelo
        private const float AlturaMontaje = 0.8f;

        [SerializeField] private Puzle puzle;
        [SerializeField] private AjustesPalanca ajustes;
        [SerializeField] private AjustesDificultadPalancas dificultad;
        [SerializeField] private AjustesPaciente paciente;
        [Tooltip("Se usan las primeras, tantas como pida la dificultad")]
        [SerializeField] private Puesto[] puestos;

        private readonly List<Palanca> orden = new List<Palanca>();
        private float[] alturasSuelo;
        private int siguiente;

        public event Action Preparado;
        public event Action<Palanca> Acertada;
        public event Action<Palanca> Fallada;
        public event Action Rearmado;
        public event Action Terminado;

        public IReadOnlyList<Palanca> Orden => orden;
        public AjustesDificultadPalancas Dificultad => dificultad;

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

        private void Start()
        {
            Preparar();
        }

        // Coloca las palancas y elige el orden. Lo llama también Puzle al reiniciar
        public void Preparar()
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

            if (dificultad.ordenAleatorio) Barajar();
            Rearmar();
            Preparado?.Invoke();
        }

        private void Barajar()
        {
            for (int i = orden.Count - 1; i > 0; i--)
            {
                int otro = Random.Range(0, i + 1);
                (orden[i], orden[otro]) = (orden[otro], orden[i]);
            }
        }

        private void AlAccionar(Palanca palanca)
        {
            if (puzle.Resuelto) return;

            if (palanca != orden[siguiente])
            {
                foreach (Palanca otra in orden) otra.Activa = false;
                Fallada?.Invoke(palanca);
                StartCoroutine(RearmarTrasPausa());
                return;
            }

            siguiente++;
            Acertada?.Invoke(palanca);
            if (siguiente < orden.Count) return;
            puzle.Resolver();
            Terminado?.Invoke();
        }

        private IEnumerator RearmarTrasPausa()
        {
            yield return new WaitForSeconds(ajustes.pausaTrasError);
            Rearmar();
            Rearmado?.Invoke();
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
