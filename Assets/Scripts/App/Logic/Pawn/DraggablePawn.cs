using CrazyPawn;
using UnityEngine;

namespace App.Logic
{
    [RequireComponent(typeof(Pawn))]
    public class DraggablePawn : MonoBehaviour
    {
        public CrazyPawnSettings Settings;
        public BoardGenerator Board; // можно не задавать, тогда границы считаются по Settings

        private Pawn _pawn;
        private bool _drag;
        private Plane _plane = new Plane(Vector3.up, 0f);
        private bool _outside;

        void Awake()
        {
            _pawn = GetComponent<Pawn>();
        }


        void OnMouseDown()
        {
            if (!enabled)
            {
                return;
            }

            _drag = true;
        }


        void OnMouseUp()
        {
            if (!_drag)
            {
                return;
            }

            _drag = false;
            if (_outside)
            {
                Destroy(gameObject); // удалить, если отпустили вне доски
            }

            _pawn.SetDeleteTint(Settings?.DeleteMaterial, false);

        }


        void Update()
        {
            if (!_drag)
            {
                return;
            }
            var ray = UnityEngine.Camera.main.ScreenPointToRay(Input.mousePosition);
            if (_plane.Raycast(ray, out float t))
            {
                var pos = ray.GetPoint(t);
                pos.y = 0f;
                transform.position = pos;

                bool inside = IsInsideBoard(pos);
                _outside = !inside;
                _pawn.SetDeleteTint(Settings?.DeleteMaterial, _outside);
            }
        }


        bool IsInsideBoard(Vector3 pos)
        {
            if (Board)
            {
                return Board.IsInsideBoard(pos);
            }
            
            int n = Mathf.Max(1, Settings.CheckerboardSize);
            float half = n * Settings.CellSize * 0.5f;
            
            return (pos.x >= -half && pos.x <= half && pos.z >= -half && pos.z <= half);
        }
    }
}