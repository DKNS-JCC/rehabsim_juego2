using UnityEngine;

namespace RehabSim
{
    [CreateAssetMenu(menuName = "RehabSim/Ajustes de puerta")]
    public class AjustesPuerta : ScriptableObject
    {
        [Min(0f)] public float altura = 2.6f;
        [Min(0.1f)] public float duracion = 3f;
        public AudioClip sonido;
    }
}
