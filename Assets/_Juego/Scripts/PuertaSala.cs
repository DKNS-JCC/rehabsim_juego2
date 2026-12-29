using UnityEngine;

namespace RehabSim
{
    public class Puerta : MonoBehaviour
    {
        [SerializeField] private AjustesPuerta ajustes;

        private Vector3 posicionCerrada;
        private float progreso;
        private bool abriendo;

        private void Awake()
        {
            posicionCerrada = transform.localPosition;
        }

        public void Abrir()
        {
            abriendo = true;
        }

        private void Update()
        {
            if (!abriendo || progreso >= 1f) return;

            progreso = Mathf.Min(1f, progreso + Time.deltaTime / ajustes.duracion);
            float suavizado = Mathf.SmoothStep(0f, 1f, progreso);
            transform.localPosition = posicionCerrada + Vector3.up * (ajustes.altura * suavizado);
        }
    }
}