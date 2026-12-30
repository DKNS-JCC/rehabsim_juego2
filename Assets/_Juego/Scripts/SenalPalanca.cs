using UnityEngine;
using Valve.VR;
using Valve.VR.InteractionSystem;

namespace RehabSim
{
    // Luz, sonido y vibración de una pieza: una palanca o un eje
    public class SenalPalanca : MonoBehaviour
    {
        [SerializeField] private AjustesSenales ajustes;
        [SerializeField] private Renderer piloto;
        [SerializeField] private AudioSource altavoz;

        private static readonly int ColorBase = Shader.PropertyToID("_BaseColor");
        private MaterialPropertyBlock bloque;
        private bool parpadeando;
        private float inicioParpadeo;

        private void Awake()
        {
            Apagar();
        }

        public void Acertar(Hand mano)
        {
            parpadeando = false;
            Pintar(ajustes.acierto);
            Sonar(ajustes.sonidoAcierto);
            Vibrar(mano, ajustes.duracionAcierto);
        }

        public void Fallar(Hand mano)
        {
            parpadeando = true;
            inicioParpadeo = Time.time;
            Sonar(ajustes.sonidoError);
            Vibrar(mano, ajustes.duracionError);
        }

        public void Apagar()
        {
            parpadeando = false;
            Pintar(ajustes.apagado);
        }

        private void Update()
        {
            if (!parpadeando) return;
            float fase = Mathf.Repeat((Time.time - inicioParpadeo) * ajustes.parpadeosPorSegundo, 1f);
            Pintar(fase < 0.5f ? ajustes.error : ajustes.apagado);
        }

        private void Pintar(Color color)
        {
            bloque ??= new MaterialPropertyBlock();
            bloque.SetColor(ColorBase, color);
            piloto.SetPropertyBlock(bloque);
        }

        private void Sonar(AudioClip sonido)
        {
            if (sonido != null) altavoz.PlayOneShot(sonido);
        }

        private void Vibrar(Hand mano, float duracion)
        {
            // Sin SteamVR en marcha no hay mando que vibre y la llamada fallaría
            if (mano == null || !SteamVR.active || duracion <= 0f) return;
            mano.TriggerHapticPulse(duracion, ajustes.frecuencia, ajustes.intensidad);
        }
    }
}
