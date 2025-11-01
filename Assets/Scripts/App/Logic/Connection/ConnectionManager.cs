using System.Collections.Generic;
using App.Infrastructure.AssetManagement.Registries;
using App.Levels.Factories;
using CrazyPawn;
using UnityEngine;
using Zenject;

namespace App.Logic
{
    public class ConnectionManager : MonoBehaviour
    {
        public CrazyPawnSettings Settings;
        public Material LineMaterial;
        public LayerMask connectorMask = ~0;
        private PawnConnector _pending;
        private readonly List<PawnConnector> _connectors = new();
        private readonly List<ConnectionLine> _connectionLines = new();
        private IObjectFactoryService _objectFactoryService;

        [Inject]
        public void Construct(IObjectFactoryService objectFactoryService)
        {
            _objectFactoryService = objectFactoryService;
        }
        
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

            CreateConnectionLine(beginConnector, endConnector);
        }

        private void CreateConnectionLine(PawnConnector beginConnector, PawnConnector endConnector)
        {
            _objectFactoryService.CreateInteractableObject(InteractableObjectsId.Connection, behaviour =>
            {
                if (behaviour is ConnectionLine connectionLine)
                {
                    connectionLine.Initialize(this, beginConnector, endConnector, Settings.LineWidth, LineMaterial);
                    _connectionLines.Add(connectionLine);
                }
                else
                {
                    Debug.LogError($"connection manager :: wrong behaviour type {behaviour}");
                }
            });
        }

        public void DestroyConnectionLine(ConnectionLine connectionLine)
        {
            _connectionLines.Remove(connectionLine);
            _objectFactoryService.DestroyObject(connectionLine);
        }

        public List<ConnectionLine> GetConnectionLines(Pawn pawn)
        {
            var connectionLines = new List<ConnectionLine>();
            foreach (var connectionLine in _connectionLines)
            {
                if (connectionLine.IsConnectedTo(pawn))
                {
                    connectionLines.Add(connectionLine);
                }
            }

            return connectionLines;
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
                    int idx = System.Array.IndexOf(connector.Owner.PawnConnectors, connectorRenderer);
                    if (idx >= 0 && idx < connector.Owner._connectorMaterials.Length)
                    {
                        connectorRenderer.sharedMaterial = connector.Owner._connectorMaterials[idx];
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