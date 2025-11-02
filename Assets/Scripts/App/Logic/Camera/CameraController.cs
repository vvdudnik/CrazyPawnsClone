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

        
        private bool TryGetNearestHit(out RaycastHit hit)
        {
            var ray = _camera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit, 2000f)) return true;
            hit = default;
            return false;
        }

        void Update()
        {
            if (!_camera)
            {
                return;
            }
            CalculateCameraTarget();
            Smoothing();
            ChangeScroll();
        }

        private void CalculateCameraTarget()
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (TryGetNearestHit(out var nearest))
                {
                    bool nearestIsField = ((1 << nearest.collider.gameObject.layer) & fieldMask.value) != 0;
                    if (nearestIsField)
                    {
                        _drag = true;
                        _lastHit = nearest.point; // стартовая точка по поверхности поля
                        _panTarget = transform.position;
                        _panVelocity = Vector3.zero;
                    }
                }
            }

            if (Input.GetMouseButtonUp(0))
            {
                _drag = false;
            }

            if (_drag && TryGetFieldHit(out var fieldPoint)) //берем точку с поля
            {
                var delta = fieldPoint - _lastHit;
                _lastHit = fieldPoint;

                var move = new Vector3(delta.x, 0f, delta.z) * panSensitivity;
                _panTarget -= move;
                _panTarget.y = Mathf.Clamp(
                    _panTarget.y,
                    boardY + minHeightOverBoard,
                    boardY + maxHeightOverBoard
                );
            }
        }

        private void Smoothing()
        {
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
        }

        private void ChangeScroll()
        {
            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.0001f)
            {
                if (!IsMouseOverField())
                {
                    return;
                }
                var r = _camera.ScreenPointToRay(Input.mousePosition);
                var dir = r.direction.normalized;

                Vector3 desired = transform.position + dir * scroll * ScrollSensitivity;
                desired.y = Mathf.Clamp(desired.y, boardY + minHeightOverBoard, boardY + maxHeightOverBoard);

                transform.position = desired;
                _panTarget = desired;
                _panVelocity = Vector3.zero;
            }
        }
        private bool IsMouseOverField()
        {
            var ray = _camera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out var hit, 2000f))
            {
                return ((1 << hit.collider.gameObject.layer) & fieldMask.value) != 0;
            }
            return false;
        }

        private bool TryGetFieldHit(out Vector3 point)
        {
            var ray = _camera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out var hit, 2000f, fieldMask))
            {
                point = hit.point;
                return true;
            }

            point = default;
            return false;
        }
    }
}