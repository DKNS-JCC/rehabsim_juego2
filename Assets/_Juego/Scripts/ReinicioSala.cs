using UnityEngine;

namespace RehabSim
{
    // Quien acompaña al paciente reinicia la sala desde el teclado del PC
    public class ReinicioSala : MonoBehaviour
    {
        [SerializeField] private Puzle puzle;
        [Tooltip("Solo se reinicia con el jugador aquí, para no cerrarle la puerta encima")]
        [SerializeField] private ZonaJugador interior;
        [SerializeField] private KeyCode tecla = KeyCode.R;

        private void Update()
        {
            if (Input.GetKeyDown(tecla)) Reiniciar();
        }

        [ContextMenu("Probar: reiniciar")]
        public void Reiniciar()
        {
            if (!interior.JugadorDentro)
            {
                Debug.LogWarning("No se reinicia: el jugador tiene que estar dentro de la sala", this);
                return;
            }
            puzle.Reiniciar();
        }
    }
}
