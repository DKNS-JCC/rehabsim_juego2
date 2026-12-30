using UnityEngine;

namespace RehabSim
{
    // Enciende la señal que toca según lo que pasa en el puzle
    public class SenalesPuzlePalancas : MonoBehaviour
    {
        [SerializeField] private PuzlePalancas puzle;
        [SerializeField] private AjustesSenales ajustes;
        [SerializeField] private AudioSource altavoz;

        private void OnEnable()
        {
            puzle.Preparado += Apagar;
            puzle.Rearmado += Apagar;
            puzle.Acertada += AlAcertar;
            puzle.Fallada += AlFallar;
            puzle.Terminado += AlTerminar;
        }

        private void OnDisable()
        {
            puzle.Preparado -= Apagar;
            puzle.Rearmado -= Apagar;
            puzle.Acertada -= AlAcertar;
            puzle.Fallada -= AlFallar;
            puzle.Terminado -= AlTerminar;
        }

        private void Apagar()
        {
            foreach (Palanca palanca in puzle.Orden) palanca.Senal.Apagar();
        }

        private void AlAcertar(Palanca palanca)
        {
            palanca.Senal.Acertar(palanca.UltimaMano);
        }

        private void AlFallar(Palanca palanca)
        {
            palanca.Senal.Fallar(palanca.UltimaMano);
        }

        private void AlTerminar()
        {
            if (ajustes.sonidoResuelto != null) altavoz.PlayOneShot(ajustes.sonidoResuelto);
        }
    }
}
