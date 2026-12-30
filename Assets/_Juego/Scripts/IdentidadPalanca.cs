using UnityEngine;

namespace RehabSim
{
    // Color y forma de una palanca. La forma ayuda a quien no distingue bien los colores
    [CreateAssetMenu(menuName = "RehabSim/Identidad de palanca")]
    public class IdentidadPalanca : ScriptableObject
    {
        public string nombre;
        public Material material;
        public Mesh simbolo;
    }
}
