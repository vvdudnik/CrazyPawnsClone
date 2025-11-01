using App.Infrastructure.Objects;
using UnityEngine;

namespace App.Logic
{
    [RequireComponent(typeof(LineRenderer))]
    public class ConnectionLine : ObjectBehaviour
    {
        private Transform _beginConnectorTransform; 
        private Transform _endConnectorTransform;
        private LineRenderer _lineRenderer;
        private Pawn _beginPawn;
        private Pawn _endPawn;
        private ConnectionManager _connectionManager;

        public void Initialize(ConnectionManager connectionManager, PawnConnector beginConnector, PawnConnector endConnector, float width, Material mat)
        {
            _connectionManager = connectionManager;
            _beginPawn = beginConnector.Owner;
            _endPawn = endConnector.Owner;
            _beginConnectorTransform = beginConnector.transform;
            _endConnectorTransform = endConnector.transform;
            _lineRenderer = GetComponent<LineRenderer>();
            _lineRenderer.positionCount = 2;
            _lineRenderer.useWorldSpace = true;
            _lineRenderer.material = mat;
            _lineRenderer.startWidth = _lineRenderer.endWidth = Mathf.Max(0.001f, width);
            Update();
        }


        void Update()
        {
            if (!_beginConnectorTransform || !_endConnectorTransform)
            {
                _connectionManager.DestroyConnectionLine(this);
                return;
            }

            _lineRenderer.SetPosition(0, _beginConnectorTransform.position);
            _lineRenderer.SetPosition(1, _endConnectorTransform.position);
        }

        public bool IsConnectedTo(Pawn pawn)
        {
            return pawn == _beginPawn || pawn == _endPawn;
        }
    }
}