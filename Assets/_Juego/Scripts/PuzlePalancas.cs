using System.Collections;
using UnityEngine;

namespace RehabSim
{
    public class PuzlePalancas : MonoBehaviour
    {
        [SerializeField] private Puzle puzle;
        [SerializeField] private AjustesPalanca ajustes;
        [Tooltip("Las palancas, en el orden correcto")]
        [SerializeField] private Palanca[] orden;

        private int siguiente;
        private bool reiniciando;

        private void OnEnable()
        {
            foreach (Palanca palanca in orden) palanca.Accionada += AlAccionar;
        }

        private void OnDisable()
        {
            foreach (Palanca palanca in orden) palanca.Accionada -= AlAccionar;
        }

        private void AlAccionar(Palanca palanca)
        {
            if (reiniciando || puzle.Resuelto) return;

            if (palanca != orden[siguiente])
            {
                StartCoroutine(Reiniciar());
                return;
            }

            siguiente++;
            if (siguiente == orden.Length) puzle.Resolver();
        }

        private IEnumerator Reiniciar()
        {
            reiniciando = true;
            yield return new WaitForSeconds(ajustes.pausaTrasError);
            foreach (Palanca palanca in orden) palanca.Subir();
            siguiente = 0;
            reiniciando = false;
        }
    }
}