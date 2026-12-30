using UnityEngine;
using Valve.VR.InteractionSystem;

namespace RehabSim
{
    // Caja que sabe si la cabeza del jugador está dentro. Solo lee al jugador
    public class ZonaJugador : MonoBehaviour
    {
        [SerializeField] private Vector3 tamano = Vector3.one;

        public bool JugadorDentro
        {
            get
            {
                Player jugador = Player.instance;
                Transform cabeza = jugador != null ? jugador.hmdTransform : null;
                return cabeza != null && Contiene(cabeza.position);
            }
        }

        public bool Contiene(Vector3 punto)
        {
            Vector3 local = transform.InverseTransformPoint(punto);
            return Mathf.Abs(local.x) <= tamano.x / 2f
                && Mathf.Abs(local.y) <= tamano.y / 2f
                && Mathf.Abs(local.z) <= tamano.z / 2f;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(Vector3.zero, tamano);
        }
    }
}
