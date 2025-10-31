using System.Collections.Generic;
using CrazyPawn;
using UnityEngine;

namespace App.Logic
{
    public class ConnectionManager : MonoBehaviour
    {
        public CrazyPawnSettings Settings;
        public Material LineMaterial;
        public LayerMask connectorMask = ~0;
        private PawnConnector _pending;
        private readonly List<PawnConnector> _connectors = new();

        public void Register(PawnConnector connector)
        {
            if (!_connectors.Contains(connector))
            {
                _connectors.Add(connector);
                connector.Manager = this;
            }
        }

        void Update()
        {
            if (_pending == null)
            {
                return;
            }

            if (Input.GetMouseButtonUp(0))
            {
                var target = RaycastConnectorUnderMouse();
                if (target && target != _pending)
                {
                    TryConnect(_pending, target);
                }

                ClearPending(); //!!!
            }
        }

        public void BeginOrCompleteConnection(PawnConnector c)
        {
            if (_pending == null)
            {
                _pending = c;
                SetConnectorsHighlight(true, c.Owner);
            }
            else
            {
                Debug.LogError("!!! Try");
                TryConnect(_pending, c);
                ClearPending();
            }
        }

        public void DragFrom(PawnConnector c)
        {
            if (_pending == null)
            {
                _pending = c;
                SetConnectorsHighlight(true, c.Owner);
            }
        }

        private PawnConnector RaycastConnectorUnderMouse()
        {
            var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out var hit, 1000f, connectorMask))
                return hit.collider.GetComponent<PawnConnector>();
            return null;
        }

        void TryConnect(PawnConnector beginConnector, PawnConnector endConnector)
        {
            if (beginConnector == null || endConnector == null)
            {
                return;
            }

            if (beginConnector == endConnector)
            {
                return;
            }

            if (beginConnector.Owner == endConnector.Owner)
            {
                return;
            }

            var go = new GameObject("ConnectionLine");
            var line = go.AddComponent<ConnectionLine>();
            line.Initialize(beginConnector.transform, endConnector.transform, Settings.LineWidth, LineMaterial);
        }

        void SetConnectorsHighlight(bool turnOnColour, Pawn exceptOfOwner)
        {
            if (!Settings || !Settings.ActiveConnectorMaterial)
            {
                return;
            }

            foreach (var connector in _connectors)
            {
                if (!connector || !connector.Owner || connector.Owner == exceptOfOwner)
                {
                    continue;
                }

                var connectorRenderer = connector.GetComponent<Renderer>();
                if (!connectorRenderer)
                {
                    continue;
                }

                if (turnOnColour)
                {
                    connectorRenderer.sharedMaterial = Settings.ActiveConnectorMaterial;
                }
                else
                {
                    int idx = System.Array.IndexOf(connector.Owner.ConnectorRenderers, connectorRenderer);
                    if (idx >= 0 && idx < connector.Owner._connectorMats.Length)
                    {
                        connectorRenderer.sharedMaterial = connector.Owner._connectorMats[idx];
                    }
                }
            }
        }

        void ClearPending()
        {
            Debug.LogError("!!! clear");
            SetConnectorsHighlight(false, _pending ? _pending.Owner : null);
            _pending = null;
        }
    }
}