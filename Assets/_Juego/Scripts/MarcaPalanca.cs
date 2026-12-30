using UnityEngine;

namespace RehabSim
{
    // Dibuja el símbolo de una palanca, en la propia palanca o en el tablón
    public class MarcaPalanca : MonoBehaviour
    {
        [SerializeField] private MeshFilter malla;
        [SerializeField] private MeshRenderer dibujo;
        [Tooltip("Opcional: se muestra al empezar")]
        [SerializeField] private IdentidadPalanca inicial;

        private void Awake()
        {
            if (inicial != null) Mostrar(inicial);
        }

        public void Mostrar(IdentidadPalanca identidad)
        {
            malla.sharedMesh = identidad.simbolo;
            dibujo.sharedMaterial = identidad.material;
        }
    }
}
