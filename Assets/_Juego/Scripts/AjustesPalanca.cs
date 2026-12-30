using UnityEngine;

namespace RehabSim
{
    [CreateAssetMenu(menuName = "RehabSim/Ajustes de palanca")]
    public class AjustesPalanca : ScriptableObject
    {
        [Tooltip("Agarrar: hay que cogerla y bajarla. Tocar: basta con rozarla")]
        public ModoPalanca modo = ModoPalanca.Agarrar;
        [Tooltip("Parte del recorrido que hay que bajarla para que cuente")]
        [Range(0.1f, 1f)] public float recorridoNecesario = 0.8f;
        [Tooltip("Si la mano se aleja más de estos metros, la palanca se suelta")]
        [Min(0.1f)] public float distanciaMaxima = 0.5f;
        public float anguloSubida = 30f;
        public float anguloBajada = -45f;
        [Min(1f)] public float gradosPorSegundo = 120f;
        [Min(0f)] public float pausaTrasError = 1.5f;
    }
}
