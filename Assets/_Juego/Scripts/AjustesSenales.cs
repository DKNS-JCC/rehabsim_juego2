using UnityEngine;

namespace RehabSim
{
    [CreateAssetMenu(menuName = "RehabSim/Ajustes de señales")]
    public class AjustesSenales : ScriptableObject
    {
        [Header("Luz")]
        public Color apagado = new Color(0.12f, 0.12f, 0.12f);
        public Color acierto = new Color(0.2f, 1f, 0.35f);
        public Color error = new Color(1f, 0.35f, 0.1f);
        [Tooltip("No pasar de 3: los destellos rápidos pueden provocar crisis")]
        [Range(0.5f, 3f)] public float parpadeosPorSegundo = 1.5f;

        [Header("Sonido")]
        public AudioClip sonidoAcierto;
        public AudioClip sonidoError;
        public AudioClip sonidoResuelto;

        [Header("Vibración del mando")]
        [Min(0f)] public float duracionAcierto = 0.1f;
        [Min(0f)] public float duracionError = 0.4f;
        [Min(1f)] public float frecuencia = 80f;
        [Range(0f, 1f)] public float intensidad = 0.6f;
    }
}
