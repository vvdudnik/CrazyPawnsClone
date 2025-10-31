using UnityEngine;

namespace App.Logic
{
    [RequireComponent(typeof(LineRenderer))]
    public class ConnectionLine : MonoBehaviour
    {
        private Transform _a, _b;
        private LineRenderer _lr;


        public void Initialize(Transform a, Transform b, float width, Material mat)
        {
            _a = a; _b = b;
            _lr = GetComponent<LineRenderer>();
            _lr.positionCount = 2;
            _lr.useWorldSpace = true;
            _lr.material = mat; // должен быть Unlit/Color белый
            _lr.startWidth = _lr.endWidth = Mathf.Max(0.001f, width);
            Update();
        }


        void Update()
        {
            if (!_a || !_b) { Destroy(gameObject); return; }
            _lr.SetPosition(0, _a.position);
            _lr.SetPosition(1, _b.position);
        }
    }    
}
