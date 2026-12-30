using System;
using UnityEngine;
using Valve.VR.InteractionSystem;

namespace RehabSim
{
    [RequireComponent(typeof(Interactable))]
    public class Palanca : MonoBehaviour
    {
        [SerializeField] private AjustesPalanca ajustes;
        [SerializeField] private IdentidadPalanca identidad;
        [SerializeField] private SenalPalanca senal;
        [SerializeField] private Transform pivote;

        private Interactable interactable;
        private float angulo;
        private float desfase;
        private GrabTypes agarre;
        private Hand mano;

        public event Action<Palanca> Accionada;
        public bool Bajada { get; private set; }
        public bool Activa { get; set; } = true;
        public IdentidadPalanca Identidad => identidad;
        public SenalPalanca Senal => senal;
        public Hand UltimaMano { get; private set; }

        private void Awake()
        {
            interactable = GetComponent<Interactable>();
            angulo = ajustes.anguloSubida;
            Girar();
        }

        private void OnDisable()
        {
            Soltar();
        }

        // SteamVR llama a este método cuando una mano toca la palanca
        private void OnHandHoverBegin(Hand nueva)
        {
            if (ajustes.modo != ModoPalanca.Tocar) return;
            UltimaMano = nueva;
            Accionar();
        }

        // SteamVR llama a este método en cada fotograma mientras la mano la toca
        private void HandHoverUpdate(Hand actual)
        {
            if (ajustes.modo != ModoPalanca.Agarrar) return;

            if (mano == null)
            {
                GrabTypes tipo = actual.GetGrabStarting();
                if (tipo != GrabTypes.None && Activa && !Bajada) Agarrar(actual, tipo);
            }
            else if (mano == actual)
            {
                if (!Activa || !mano.IsGrabbingWithType(agarre)) Soltar();
                else Arrastrar();
            }
        }

        private void OnHandHoverEnd(Hand actual)
        {
            if (mano == actual) Soltar();
        }

        private void Agarrar(Hand nueva, GrabTypes tipo)
        {
            mano = nueva;
            UltimaMano = nueva;
            agarre = tipo;
            desfase = Mathf.DeltaAngle(AnguloHacia(PosicionMano()), angulo);
            mano.HoverLock(interactable);
        }

        private void Soltar()
        {
            if (mano == null) return;
            mano.HoverUnlock(interactable);
            mano = null;
        }

        private void Arrastrar()
        {
            // Sin gafas se juega con el ratón: basta con mantener el clic
            if (mano.noSteamVRFallbackCamera != null)
            {
                MoverA(Mathf.MoveTowards(angulo, ajustes.anguloBajada, ajustes.gradosPorSegundo * Time.deltaTime));
                return;
            }

            Vector3 posicion = PosicionMano();
            if (Vector3.Distance(posicion, pivote.position) > ajustes.distanciaMaxima)
            {
                Soltar();
                return;
            }
            MoverA(AnguloHacia(posicion) + desfase);
        }

        private void MoverA(float destino)
        {
            float minimo = Mathf.Min(ajustes.anguloSubida, ajustes.anguloBajada);
            float maximo = Mathf.Max(ajustes.anguloSubida, ajustes.anguloBajada);
            angulo = Mathf.Clamp(Mathf.DeltaAngle(0f, destino), minimo, maximo);
            Girar();

            float recorrido = Mathf.InverseLerp(ajustes.anguloSubida, ajustes.anguloBajada, angulo);
            if (recorrido < ajustes.recorridoNecesario) return;
            Soltar();
            Accionar();
        }

        private Vector3 PosicionMano()
        {
            return mano.hoverSphereTransform.position;
        }

        private float AnguloHacia(Vector3 posicion)
        {
            Vector3 local = pivote.parent.InverseTransformPoint(posicion) - pivote.localPosition;
            return Mathf.Atan2(local.z, local.y) * Mathf.Rad2Deg;
        }

        [ContextMenu("Probar: accionar")]
        public void Accionar()
        {
            if (Bajada || !Activa) return;
            Bajada = true;
            Accionada?.Invoke(this);
        }

        public void Subir()
        {
            Soltar();
            Bajada = false;
        }

        private void Update()
        {
            if (mano != null) return;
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
