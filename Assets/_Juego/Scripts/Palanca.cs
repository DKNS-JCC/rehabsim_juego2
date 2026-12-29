using System;
using UnityEngine;
using Valve.VR.InteractionSystem;

namespace RehabSim
{
    [RequireComponent(typeof(Interactable))]
    public class Palanca : MonoBehaviour
    {
        [SerializeField] private AjustesPalanca ajustes;
        [SerializeField] private Transform pivote;

        private float angulo;

        public event Action<Palanca> Accionada;
        public bool Bajada { get; private set; }

        private void Awake()
        {
            angulo = ajustes.anguloSubida;
            Girar();
        }

        // SteamVR llama a este método cuando una mano toca la palanca
        private void OnHandHoverBegin(Hand mano)
        {
            Accionar();
        }

        [ContextMenu("Probar: accionar")]
        public void Accionar()
        {
            if (Bajada) return;
            Bajada = true;
            Accionada?.Invoke(this);
        }

        public void Subir()
        {
            Bajada = false;
        }

        private void Update()
        {
            float destino = Bajada ? ajustes.anguloBajada : ajustes.anguloSubida;
            angulo = Mathf.MoveTowards(angulo, destino, ajustes.gradosPorSegundo * Time.deltaTime);
            Girar();
        }

        private void Girar()
        {
            pivote.localRotation = Quaternion.Euler(angulo, 0f, 0f);
        }
    }
}