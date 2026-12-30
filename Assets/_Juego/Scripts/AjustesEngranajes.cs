using UnityEngine;

namespace RehabSim
{
    [CreateAssetMenu(menuName = "RehabSim/Ajustes de engranajes")]
    public class AjustesEngranajes : ScriptableObject
    {
        [Header("Mecanismo")]
        [Tooltip("Radio = dientes x módulo / 2. Las mallas están hechas para este valor")]
        [Min(0.001f)] public float modulo = 0.016f;
        [Tooltip("Inclinación del zigzag que forman los ejes, en grados")]
        [Range(0f, 45f)] public float zigzag = 35f;
        [Tooltip("Grados por segundo del primer engranaje al resolver")]
        [Min(0f)] public float velocidadGiro = 40f;
        [Min(0.1f)] public float segundosArranque = 2f;

        [Header("Encaje")]
        [Min(0.01f)] public float duracionEncaje = 0.3f;
        [Tooltip("Tiempo sobre un eje que no es el suyo antes de avisar")]
        [Min(0f)] public float segundosError = 0.7f;
        [Min(0f)] public float duracionAviso = 1.5f;

        [Header("Piezas caídas")]
        [Tooltip("Si una pieza suelta queda más lejos de su mesa, vuelve sola")]
        [Min(0.1f)] public float distanciaMesa = 0.35f;
        [Min(0f)] public float segundosVuelta = 3f;

        [Header("Huecos")]
        public Color fondoHueco = new Color(0.85f, 0.84f, 0.8f);
        public Color huecoSinColor = new Color(0.55f, 0.55f, 0.55f);
        [Range(0f, 1f)] public float mezclaColor = 0.45f;
    }
}
