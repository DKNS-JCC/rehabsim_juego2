using UnityEngine;
using UnityEngine.Events;

namespace RehabSim
{
    public class Puzle : MonoBehaviour
    {
        [SerializeField] private UnityEvent alResolver;

        public bool Resuelto { get; private set; }

        [ContextMenu("Probar: resolver")]
        public void Resolver()
        {
            if (Resuelto) return;
            Resuelto = true;
            alResolver.Invoke();
        }
    }
}