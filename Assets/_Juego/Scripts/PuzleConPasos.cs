using System;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

namespace RehabSim
{
    // Lo común a los puzles que se resuelven paso a paso. Las señales y el
    // registro solo conocen esta clase, así sirven para cualquier sala
    public abstract class PuzleConPasos : MonoBehaviour
    {
        [SerializeField] protected Puzle puzle;

        public event Action Preparado;
        public event Action Rearmado;
        public event Action<SenalPalanca, Hand> Acierto;
        public event Action<SenalPalanca, Hand> Fallo;
        public event Action Terminado;

        public abstract string NombreDificultad { get; }
        public abstract int Piezas { get; }
        public abstract string Detalle { get; }
        public abstract IEnumerable<SenalPalanca> Senales { get; }

        // Deja el puzle listo para empezar. Lo llama también Puzle al reiniciar
        public abstract void Preparar();

        protected virtual void Start()
        {
            Preparar();
        }

        protected void AvisarPreparado() => Preparado?.Invoke();
        protected void AvisarRearmado() => Rearmado?.Invoke();
        protected void AvisarAcierto(SenalPalanca senal, Hand mano) => Acierto?.Invoke(senal, mano);
        protected void AvisarFallo(SenalPalanca senal, Hand mano) => Fallo?.Invoke(senal, mano);

        protected void Terminar()
        {
            puzle.Resolver();
            Terminado?.Invoke();
        }

        protected static void Barajar<T>(IList<T> lista)
        {
            for (int i = lista.Count - 1; i > 0; i--)
            {
                int otro = UnityEngine.Random.Range(0, i + 1);
                (lista[i], lista[otro]) = (lista[otro], lista[i]);
            }
        }
    }
}
