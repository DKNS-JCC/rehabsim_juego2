using UnityEngine;

namespace RehabSim
{
    [CreateAssetMenu(menuName = "RehabSim/Ajustes de palanca")]
    public class AjustesPalanca : ScriptableObject
    {
        public float anguloSubida = 30f;
        public float anguloBajada = -45f;
        [Min(1f)] public float gradosPorSegundo = 120f;
        [Min(0f)] public float pausaTrasError = 1.5f;
    }
}