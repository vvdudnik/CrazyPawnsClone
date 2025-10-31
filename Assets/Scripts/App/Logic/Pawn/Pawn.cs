using App.Infrastructure.Objects;
using UnityEngine;

namespace App.Logic
{
    public class Pawn : ObjectBehaviour
    {
        [Header("Refs")] public Renderer BodyRenderer; // параллелепипед
        public Renderer[] ConnectorRenderers; // 4 шара по углам верхней грани


        [HideInInspector] public Material[] _bodyMaterials;
        [HideInInspector] public Material[] _connectorMats;


        void Awake()
        {
            if (BodyRenderer) _bodyMaterials = BodyRenderer.sharedMaterials;
            if (ConnectorRenderers != null)
            {
                _connectorMats = new Material[ConnectorRenderers.Length];
                for (int i = 0; i < ConnectorRenderers.Length; i++)
                    _connectorMats[i] = ConnectorRenderers[i].sharedMaterial;
            }
        }


        public void SetDeleteTint(Material deleteMat, bool enable)
        {
            if (!BodyRenderer || deleteMat == null)
            {
                return;
            }
            
            BodyRenderer.sharedMaterial = SelectColour(deleteMat, enable);
            if (ConnectorRenderers != null)
            {
                foreach (var connectorRenderer in ConnectorRenderers)
                {
                    if (connectorRenderer)
                    {
                        connectorRenderer.sharedMaterial = SelectColour(deleteMat, enable);
                    }
                }
            }
        }

        private Material SelectColour(Material deleteMat, bool enable)
        {
            return enable
                ? deleteMat
                : (_bodyMaterials != null && _bodyMaterials.Length > 0
                    ? _bodyMaterials[0]
                    : BodyRenderer.sharedMaterial);
        }
    }
}