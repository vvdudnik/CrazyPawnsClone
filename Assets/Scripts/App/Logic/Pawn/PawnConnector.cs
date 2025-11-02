using System;
using UnityEngine;

namespace App.Logic
{
    public class PawnConnector : MonoBehaviour
    {
        public Pawn Owner;
        public ConnectionManager Manager;
        private Material _initialMaterial;
        private MeshRenderer _meshRenderer;


        private void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
            _initialMaterial = _meshRenderer.sharedMaterial;
        }

        public void ResetMaterial()
        {
            _meshRenderer.sharedMaterial = _initialMaterial;
        }

        public void SetMaterial(Material material)
        {
            _meshRenderer.sharedMaterial = material;
        }
        void OnMouseDown()
        {
            Manager?.OnMouseDownHandler(this);
        }
        
    }
}