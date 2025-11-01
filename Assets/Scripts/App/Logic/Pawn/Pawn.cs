using App.Infrastructure.Objects;
using UnityEngine;
using UnityEngine.Serialization;

namespace App.Logic
{
    public class Pawn : ObjectBehaviour
    {
        [Header("Refs")] 
        public Renderer BodyRenderer; // параллелепипед
        public PawnConnector[] PawnConnectors; // 4 шара по углам верхней грани


        [HideInInspector] public Renderer[] _connectorRenderers;
        [HideInInspector] public Material[] _bodyMaterials;
        [HideInInspector] public Material[] _connectorMaterials;


        void Awake()
        {
            if (BodyRenderer)
            {
                _bodyMaterials = BodyRenderer.sharedMaterials;
            }
            
            if (PawnConnectors != null)
            {
                _connectorMaterials = new Material[PawnConnectors.Length];
                _connectorRenderers = new Renderer[PawnConnectors.Length];
                for (int i = 0; i < PawnConnectors.Length; i++)
                {
                    _connectorRenderers[i] = PawnConnectors[i].GetComponent<Renderer>();
                    _connectorMaterials[i] = _connectorRenderers[i].sharedMaterial;
                }
            }
        }


        public void SetDeleteTint(Material deleteMat, bool enable)
        {
            if (!BodyRenderer || deleteMat == null)
            {
                return;
            }
            
            BodyRenderer.sharedMaterial = SelectColour(deleteMat, enable);
            if (PawnConnectors != null)
            {
                foreach (var connectorRenderer in _connectorRenderers)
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