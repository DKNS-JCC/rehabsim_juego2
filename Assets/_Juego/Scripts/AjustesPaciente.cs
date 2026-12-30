using UnityEngine;

namespace RehabSim
{
    [CreateAssetMenu(menuName = "RehabSim/Ajustes de paciente")]
    public class AjustesPaciente : ScriptableObject
    {
        [Header("Alturas sobre el suelo, en metros")]
        [Tooltip("Base de las palancas")]
        [Range(0.5f, 1.1f)] public float alturaPalancas = 0.8f;
        [Tooltip("Mesas de las piezas")]
        [Range(0.5f, 1.1f)] public float alturaMesas = 0.85f;
        [Tooltip("Cuánto sube o baja cada mesa respecto a esa altura")]
        [Range(0f, 0.2f)] public float variacionMesas = 0.1f;
        [Tooltip("Centro del mecanismo de engranajes")]
        [Range(0.9f, 1.6f)] public float alturaMecanismo = 1.25f;

        [Header("Esfuerzo")]
        [Tooltip("Algunas piezas quedan bajas y obligan a agacharse")]
        public bool piezasBajas = false;
        [Range(0.3f, 0.6f)] public float alturaPiezasBajas = 0.4f;
        [Tooltip("Una pulsación coge y otra suelta, sin mantener apretado")]
        public bool agarreConUnaPulsacion = false;
    }
}
