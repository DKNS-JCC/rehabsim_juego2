using UnityEngine;
using Valve.VR.InteractionSystem;

namespace RehabSim
{
    // Enciende la señal que toca según lo que pasa en el puzle
    public class SenalesPuzle : MonoBehaviour
    {
        [SerializeField] private PuzleConPasos puzle;
        [SerializeField] private AjustesSenales ajustes;
        [SerializeField] private AudioSource altavoz;

        private void OnEnable()
        {
            puzle.Preparado += Apagar;
            puzle.Rearmado += Apagar;
            puzle.Acierto += AlAcertar;
            puzle.Fallo += AlFallar;
            puzle.Terminado += AlTerminar;
        }

        private void OnDisable()
        {
            puzle.Preparado -= Apagar;
            puzle.Rearmado -= Apagar;
            puzle.Acierto -= AlAcertar;
            puzle.Fallo -= AlFallar;
            puzle.Terminado -= AlTerminar;
        }

        private void Apagar()
        {
            foreach (SenalPalanca senal in puzle.Senales) senal.Apagar();
        }

        private void AlAcertar(SenalPalanca senal, Hand mano)
        {
            senal.Acertar(mano);
        }

        private void AlFallar(SenalPalanca senal, Hand mano)
        {
            senal.Fallar(mano);
        }

        private void AlTerminar()
        {
            if (ajustes.sonidoResuelto != null) altavoz.PlayOneShot(ajustes.sonidoResuelto);
        }
    }
}
