using UnityEngine;

namespace RehabSim
{
    [CreateAssetMenu(menuName = "RehabSim/Dificultad de las palancas")]
    public class AjustesDificultadPalancas : ScriptableObject
    {
        [Range(1, 5)] public int numeroPalancas = 3;
        [Tooltip("Si no, el orden es el de la lista del puzle")]
        public bool ordenAleatorio = true;
        public bool pistaSiempreVisible = true;
        [Tooltip("Segundos que se ve la pista al empezar y tras cada error, si no está siempre visible")]
        [Min(1f)] public float segundosPista = 8f;
    }
}
