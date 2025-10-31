using UnityEngine;

namespace App.Logic
{
    public class CameraController : MonoBehaviour
    {
        [Header("Pan")]
        public LayerMask fieldMask;
        public float panSensitivity = 1.0f;
        public float panSmoothTime = 0.08f;

        [Header("Scroll")]
        public float ScrollSensitivity = 5f;

        [Header("Scroll Limits")]               
        public float boardY = 0f;                
        public float minHeightOverBoard = 2f;    
        public float maxHeightOverBoard = 30f;   

        private bool _drag;
        private Vector3 _lastHit;
        private Vector3 _panVelocity;
        private Vector3 _panTarget;
        private Camera _camera;

        void Awake()
        {
            var cameraInitialPosition = transform.position;
            _panTarget = cameraInitialPosition;
            _camera = GetComponent<Camera>();
            var clampedY = Mathf.Clamp(cameraInitialPosition.y, boardY + minHeightOverBoard, boardY + maxHeightOverBoard);
            if (!Mathf.Approximately(clampedY, transform.position.y))
            {
                var p = transform.position;
                p.y = clampedY;
                transform.position = p;
                _panTarget = p;
            }
        }

        void OnEnable()
        {
            _panTarget = transform.position;
            _panVelocity = Vector3.zero;
        }

        void Update()
        {
            if (!_camera) return;

            bool HitField(out Vector3 hitPoint)
            {
                var ray = _camera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out var hit, 2000f, fieldMask))
                {
                    hitPoint = hit.point;
                    return true;
                }
                hitPoint = default;
                return false;
            }

            if (Input.GetMouseButtonDown(0))
            {
                if (HitField(out _lastHit))
                {
                    _drag = true;
                    _panTarget = transform.position;
                    _panVelocity = Vector3.zero;
                }
            }

            if (Input.GetMouseButtonUp(0))
                _drag = false;

            if (_drag && HitField(out var hit))
            {
                var delta = hit - _lastHit;
                _lastHit = hit;
                var move = new Vector3(delta.x, 0f, delta.z) * panSensitivity;
                _panTarget -= move;
                _panTarget.y = Mathf.Clamp(_panTarget.y, boardY + minHeightOverBoard, boardY + maxHeightOverBoard);
            }

            if ((transform.position - _panTarget).sqrMagnitude > 1e-6f)
            {
                transform.position = Vector3.SmoothDamp(
                    transform.position, _panTarget,
                    ref _panVelocity, panSmoothTime
                );
            }
            else
            {
                transform.position = _panTarget;
                _panVelocity = Vector3.zero;
            }

            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.0001f)
            {
                var r = _camera.ScreenPointToRay(Input.mousePosition);
                var dir = r.direction.normalized;

                Vector3 desired = transform.position + dir * scroll * ScrollSensitivity;
                desired.y = Mathf.Clamp(desired.y, boardY + minHeightOverBoard, boardY + maxHeightOverBoard);

                transform.position = desired;
                _panTarget = desired;
                _panVelocity = Vector3.zero;
            }
        }
    }
}
