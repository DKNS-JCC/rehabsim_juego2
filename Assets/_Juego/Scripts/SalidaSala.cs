using UnityEngine;
using UnityEngine.Events;

namespace RehabSim
{
    // Al salir de la sala enseña el cartel y, si hay otra sala, abre el paso
    public class SalidaSala : MonoBehaviour
    {
        [SerializeField] private Puzle puzle;
        [SerializeField] private ZonaJugador zona;
        [SerializeField] private GameObject cartel;
        [SerializeField] private Puerta puertaSiguiente;
        [Tooltip("Vacío mientras no haya otra sala: la puerta del fondo no se abre")]
        [SerializeField] private GameObject salaSiguiente;
        [SerializeField] private UnityEvent alSalir;

        public bool Completada { get; private set; }

        private void Awake()
        {
            cartel.SetActive(false);
        }

        private void Update()
        {
            if (!Completada && puzle.Resuelto && zona.JugadorDentro) Completar();
        }

        private void Completar()
        {
            Completada = true;
            cartel.SetActive(true);
            if (salaSiguiente != null)
            {
                salaSiguiente.SetActive(true);
                puertaSiguiente.Abrir();
            }
            alSalir.Invoke();
        }

        public void Reiniciar()
        {
            Completada = false;
            cartel.SetActive(false);
            puertaSiguiente.Cerrar();
        }
    }
}
