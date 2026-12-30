using System.Collections;
using UnityEngine;

namespace RehabSim
{
    // Enseña en el tablón el orden que ha elegido el puzle
    public class PistaPalancas : MonoBehaviour
    {
        [SerializeField] private PuzlePalancas puzle;
        [Tooltip("Lo que se oculta cuando la pista no es permanente")]
        [SerializeField] private GameObject contenido;
        [SerializeField] private MarcaPalanca[] marcas;
        [SerializeField] private float separacion = 0.25f;

        private void OnEnable()
        {
            puzle.Preparado += Actualizar;
            puzle.Rearmado += Ensenar;
        }

        private void OnDisable()
        {
            puzle.Preparado -= Actualizar;
            puzle.Rearmado -= Ensenar;
        }

        private void Actualizar()
        {
            int cantidad = puzle.Orden.Count;
            for (int i = 0; i < marcas.Length; i++)
            {
                bool usada = i < cantidad;
                marcas[i].gameObject.SetActive(usada);
                if (!usada) continue;

                marcas[i].Mostrar(puzle.Orden[i].Identidad);
                Vector3 posicion = marcas[i].transform.localPosition;
                posicion.x = (i - (cantidad - 1) / 2f) * separacion;
                marcas[i].transform.localPosition = posicion;
            }
            Ensenar();
        }

        private void Ensenar()
        {
            StopAllCoroutines();
            contenido.SetActive(true);
            if (!puzle.Dificultad.pistaSiempreVisible) StartCoroutine(OcultarLuego());
        }

        private IEnumerator OcultarLuego()
        {
            yield return new WaitForSeconds(puzle.Dificultad.segundosPista);
            contenido.SetActive(false);
        }
    }
}
