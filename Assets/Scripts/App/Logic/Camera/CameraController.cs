using UnityEngine;

namespace App.Logic
{
    public class CameraController : MonoBehaviour
    {
        public float PanSensitivity = 1f;
        public float DollySensitivity = 5f;
        private Plane _plane = new Plane(Vector3.up, 0f);
        private bool _drag;
        private Vector3 _lastHit;


        void Update()
        {
            var ray = UnityEngine.Camera.main.ScreenPointToRay(Input.mousePosition);
            if (_plane.Raycast(ray, out float t))
            {
                Vector3 hit = ray.GetPoint(t);
                if (Input.GetMouseButtonDown(0)) { _drag = true; _lastHit = hit; }
                if (Input.GetMouseButtonUp(0)) _drag = false;
                if (_drag)
                {
                    Vector3 delta = hit - _lastHit;
                    transform.position -= new Vector3(delta.x, 0f, delta.z) * PanSensitivity;
                    _lastHit = hit;
                }
            }


            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.0001f)
            {
                var r = UnityEngine.Camera.main.ScreenPointToRay(Input.mousePosition);
                Vector3 dir = r.direction.normalized;
                transform.position += dir * scroll * DollySensitivity;
            }
        }
    }    
}
