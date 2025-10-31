using App.Levels.Factories;
using CrazyPawn;
using UnityEngine;

namespace App.Logic
{
    [RequireComponent(typeof(Pawn))]
    public class DraggablePawn : MonoBehaviour
    {
        public CrazyPawnSettings Settings;
        private Pawn _pawn;
        private bool _drag;
        private Plane _plane = new Plane(Vector3.up, 0f);
        private bool _outside;
        private IObjectFactoryService _objectFactoryService;

        public void Initialize(IObjectFactoryService objectFactoryService)
        {
            _objectFactoryService = objectFactoryService;
        }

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
            _pawn.SetDeleteTint(Settings.DeleteMaterial, false);
            if (_outside)
            {
                _objectFactoryService.DestroyObject(_pawn);
            }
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
                _pawn.SetDeleteTint(Settings.DeleteMaterial, _outside);
            }
        }


        bool IsInsideBoard(Vector3 pos)
        {
            int n = Mathf.Max(1, Settings.CheckerboardSize);
            float half = n * Settings.CellSize * 0.5f;
            return (pos.x >= -half && pos.x <= half && pos.z >= -half && pos.z <= half);
        }
    }
}