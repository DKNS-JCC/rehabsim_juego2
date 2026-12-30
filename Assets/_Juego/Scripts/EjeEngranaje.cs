using UnityEngine;

namespace RehabSim
{
    // Hueco del mecanismo: enseña qué engranaje falta
    public class EjeEngranaje : MonoBehaviour
    {
        [SerializeField] private AjustesEngranajes ajustes;
        [SerializeField] private SenalPalanca senal;
        [SerializeField] private Transform hueco;
        [SerializeField] private MeshFilter mallaSilueta;
        [SerializeField] private Renderer dibujoSilueta;
        [SerializeField] private MeshFilter mallaSimbolo;
        [SerializeField] private Renderer dibujoSimbolo;

        private static readonly int ColorBase = Shader.PropertyToID("_BaseColor");
        private MaterialPropertyBlock bloque;

        public SenalPalanca Senal => senal;
        public IdentidadEngranaje Identidad { get; private set; }
        public bool Libre { get; private set; }

        public void Mostrar(IdentidadEngranaje identidad, bool conColor, float giro)
        {
            Identidad = identidad;
            Libre = true;
            hueco.gameObject.SetActive(true);
            mallaSilueta.sharedMesh = identidad.silueta;
            mallaSilueta.transform.localRotation = Quaternion.Euler(0f, 0f, giro);
            mallaSimbolo.sharedMesh = identidad.simbolo;
            mallaSimbolo.gameObject.SetActive(conColor);

            Pintar(dibujoSilueta, conColor
                ? Color.Lerp(ajustes.fondoHueco, identidad.color, ajustes.mezclaColor)
                : ajustes.huecoSinColor);
            Pintar(dibujoSimbolo, identidad.color);
        }

        public void Ocupar()
        {
            Libre = false;
            hueco.gameObject.SetActive(false);
        }

        private void Pintar(Renderer dibujo, Color color)
        {
            bloque ??= new MaterialPropertyBlock();
            bloque.SetColor(ColorBase, color);
            dibujo.SetPropertyBlock(bloque);
        }
    }
}
