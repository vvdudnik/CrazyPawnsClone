using UnityEngine;

namespace App.Logic
{
    public class Pawn : MonoBehaviour
    {
        [Header("Refs")] public Renderer BodyRenderer; // параллелепипед
        public Renderer[] ConnectorRenderers; // 4 шара по углам верхней грани


        [HideInInspector] public Material[] _bodyMats;
        [HideInInspector] public Material[] _connectorMats;


        void Awake()
        {
            if (BodyRenderer) _bodyMats = BodyRenderer.sharedMaterials;
            if (ConnectorRenderers != null)
            {
                _connectorMats = new Material[ConnectorRenderers.Length];
                for (int i = 0; i < ConnectorRenderers.Length; i++)
                    _connectorMats[i] = ConnectorRenderers[i].sharedMaterial;
            }
        }


        public void SetDeleteTint(Material deleteMat, bool enable)
        {
            if (!BodyRenderer || deleteMat == null) return;
            BodyRenderer.sharedMaterial = enable ? deleteMat : (_bodyMats != null && _bodyMats.Length > 0 ? _bodyMats[0] : BodyRenderer.sharedMaterial);
            if (ConnectorRenderers != null)
                foreach (var r in ConnectorRenderers)
                    if (r) r.sharedMaterial = enable ? deleteMat : r.sharedMaterial; // коннекторы окрашиваем вместе с телом
        }
    }
}
