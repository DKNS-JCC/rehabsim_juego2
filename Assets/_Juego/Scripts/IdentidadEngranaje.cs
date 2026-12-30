using UnityEngine;

namespace RehabSim
{
    [CreateAssetMenu(menuName = "RehabSim/Identidad de engranaje")]
    public class IdentidadEngranaje : ScriptableObject
    {
        public string nombre;
        [Min(3)] public int dientes = 12;
        public Color color = Color.white;
        [Tooltip("Silueta para el hueco del mecanismo")]
        public Mesh silueta;
        public Mesh simbolo;
    }
}
