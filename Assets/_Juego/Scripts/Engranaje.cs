using System;
using UnityEngine;
using Valve.VR.InteractionSystem;

namespace RehabSim
{
    // Engranaje que se coge con el agarre de SteamVR. Sabe volver a su mesa si se
    // cae y quedarse fijo en un eje; dónde encaja lo decide PuzleEngranajes
    public class Engranaje : Throwable
    {
        [Header("Engranaje")]
        [SerializeField] private IdentidadEngranaje identidad;
        [SerializeField] private AjustesEngranajes ajustes;
        [SerializeField] private AjustesPaciente paciente;
        [SerializeField] private Collider colision;

        // Evita que la misma pulsación que lo coge lo suelte
        private const float EsperaPulsacion = 0.3f;

        private Transform sitio;
        private float tiempoFuera;
        private bool recolocando;
        private float encaje;
        private Vector3 posicionInicial;
        private Quaternion giroInicial;

        public event Action<Engranaje, Hand> Soltado;
        public IdentidadEngranaje Identidad => identidad;
        public Hand Mano { get; private set; }
        public bool Colocado { get; private set; }

        public void DejarEn(Transform nuevoSitio)
        {
            sitio = nuevoSitio;
            Colocado = false;
            tiempoFuera = 0f;
            SoltarSinAvisar();
            Congelar();
            transform.SetPositionAndRotation(sitio.position, sitio.rotation);
        }

        public void Colocar()
        {
            Colocado = true;
            SoltarSinAvisar();
            Congelar();
            encaje = 0f;
            posicionInicial = transform.position;
            giroInicial = transform.rotation;
        }

        // El puzle lo llama en cada fotograma mientras está colocado
        public void Seguir(Vector3 posicion, Quaternion giro)
        {
            encaje = Mathf.Min(1f, encaje + Time.deltaTime / ajustes.duracionEncaje);
            float suavizado = Mathf.SmoothStep(0f, 1f, encaje);
            transform.SetPositionAndRotation(
                Vector3.Lerp(posicionInicial, posicion, suavizado),
                Quaternion.Slerp(giroInicial, giro, suavizado));
        }

        private void Update()
        {
            if (Mano != null || Colocado || sitio == null) return;

            bool lejos = Vector3.Distance(transform.position, sitio.position) > ajustes.distanciaMesa;
            tiempoFuera = lejos ? tiempoFuera + Time.deltaTime : 0f;
            if (tiempoFuera >= ajustes.segundosVuelta) DejarEn(sitio);
        }

        public void SoltarSinAvisar()
        {
            if (Mano == null) return;
            recolocando = true;
            Mano.DetachObject(gameObject, restoreOriginalParent);
            recolocando = false;
        }

        private void Congelar()
        {
            if (!rigidbody.isKinematic)
            {
                rigidbody.linearVelocity = Vector3.zero;
                rigidbody.angularVelocity = Vector3.zero;
            }
            rigidbody.isKinematic = true;
        }

        protected override void HandHoverUpdate(Hand mano)
        {
            if (!Colocado && Mano == null) base.HandHoverUpdate(mano);
        }

        protected override void OnAttachedToHand(Hand mano)
        {
            Mano = mano;
            tiempoFuera = 0f;
            // En la mano no choca con nada, para que no empuje al paciente
            colision.isTrigger = true;
            base.OnAttachedToHand(mano);
        }

        protected override void HandAttachedUpdate(Hand mano)
        {
            if (!paciente.agarreConUnaPulsacion)
            {
                base.HandAttachedUpdate(mano);
                return;
            }

            bool otraPulsacion = Time.time - attachTime > EsperaPulsacion
                && mano.GetGrabStarting() != GrabTypes.None;
            if (otraPulsacion) mano.DetachObject(gameObject, restoreOriginalParent);
        }

        protected override void OnDetachedFromHand(Hand mano)
        {
            Mano = null;
            colision.isTrigger = false;
            rigidbody.isKinematic = false;
            base.OnDetachedFromHand(mano);

            // Cae a plomo: no se puede lanzar
            rigidbody.linearVelocity = Vector3.zero;
            rigidbody.angularVelocity = Vector3.zero;
            if (!recolocando) Soltado?.Invoke(this, mano);
        }
    }
}
