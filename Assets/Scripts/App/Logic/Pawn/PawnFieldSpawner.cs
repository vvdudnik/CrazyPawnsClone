using CrazyPawn;
using UnityEngine;

namespace App.Logic
{
    public class PawnFieldSpawner : MonoBehaviour
    {
        public CrazyPawnSettings Settings;
        public GameObject PawnPrefab; // Templates/Pawn
        public ConnectionManager ConnectionManager;


        void Start()
        {
            for (int i = 0; i < Settings.InitialPawnCount; i++)
            {
                Vector2 p = Random.insideUnitCircle * Settings.InitialZoneRadius;
                var pawnGO = Instantiate(PawnPrefab, new Vector3(p.x, 0f, p.y), Quaternion.identity);
                var pawn = pawnGO.GetComponent<Pawn>();
                var drag = pawnGO.GetComponent<DraggablePawn>();
                var connectors = pawnGO.GetComponentsInChildren<PawnConnector>();


                if (drag) { drag.Settings = Settings; }
                foreach (var c in connectors) { c.Owner = pawn; ConnectionManager?.Register(c); }
            }
        }
    }
}

