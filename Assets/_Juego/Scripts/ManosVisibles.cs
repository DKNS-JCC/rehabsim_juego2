using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

namespace RehabSim
{
    // Las manos de SteamVR usan un material que URP no dibuja. Aquí se dibuja una
    // copia que sigue los mismos huesos, sin modificar nada del jugador
    public class ManosVisibles : MonoBehaviour
    {
        [SerializeField] private Material material;
        [SerializeField, Min(0.1f)] private float segundosEntreBusquedas = 0.5f;

        private readonly Dictionary<SkinnedMeshRenderer, SkinnedMeshRenderer> copias =
            new Dictionary<SkinnedMeshRenderer, SkinnedMeshRenderer>();
        private readonly List<SkinnedMeshRenderer> perdidas = new List<SkinnedMeshRenderer>();
        private float proximaBusqueda;

        private void LateUpdate()
        {
            if (Time.time >= proximaBusqueda)
            {
                proximaBusqueda = Time.time + segundosEntreBusquedas;
                Buscar();
            }

            perdidas.Clear();
            foreach (KeyValuePair<SkinnedMeshRenderer, SkinnedMeshRenderer> par in copias)
            {
                if (par.Key == null) perdidas.Add(par.Key);
                else par.Value.enabled = par.Key.enabled && par.Key.gameObject.activeInHierarchy;
            }
            foreach (SkinnedMeshRenderer original in perdidas)
            {
                Destroy(copias[original].gameObject);
                copias.Remove(original);
            }
        }

        private void Buscar()
        {
            Player jugador = Player.instance;
            if (jugador == null) return;

            foreach (Hand mano in jugador.hands)
            {
                if (mano == null) continue;
                foreach (SkinnedMeshRenderer original in mano.GetComponentsInChildren<SkinnedMeshRenderer>())
                {
                    if (!copias.ContainsKey(original)) copias.Add(original, Copiar(original));
                }
            }
        }

        private SkinnedMeshRenderer Copiar(SkinnedMeshRenderer original)
        {
            GameObject objeto = new GameObject("Mano visible");
            objeto.transform.SetParent(transform, false);
            SkinnedMeshRenderer copia = objeto.AddComponent<SkinnedMeshRenderer>();
            copia.sharedMesh = original.sharedMesh;
            copia.bones = original.bones;
            copia.rootBone = original.rootBone;
            copia.updateWhenOffscreen = true;

            Material[] materiales = new Material[original.sharedMesh.subMeshCount];
            for (int i = 0; i < materiales.Length; i++) materiales[i] = material;
            copia.sharedMaterials = materiales;
            return copia;
        }
    }
}
