using UnityEngine;

namespace RehabSim
{
    [CreateAssetMenu(menuName = "RehabSim/Ajustes de paciente")]
    public class AjustesPaciente : ScriptableObject
    {
        [Tooltip("Metros del suelo a la base de las palancas")]
        [Range(0.5f, 1.1f)] public float alturaPalancas = 0.8f;
    }
}
