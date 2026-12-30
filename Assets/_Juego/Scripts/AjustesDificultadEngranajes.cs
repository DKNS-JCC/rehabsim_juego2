using UnityEngine;

namespace RehabSim
{
    [CreateAssetMenu(menuName = "RehabSim/Dificultad de los engranajes")]
    public class AjustesDificultadEngranajes : ScriptableObject
    {
        [Range(1, 5)] public int numeroEngranajes = 3;
        public bool ordenAleatorio = true;
        [Tooltip("Cada hueco enseña el color y la forma de su pieza. Si no, solo el tamaño")]
        public bool huecosConColor = true;
        [Tooltip("Metros a los que el eje atrae la pieza")]
        [Range(0.05f, 0.25f)] public float distanciaEncaje = 0.14f;
    }
}
