using UnityEngine;

namespace CrazyPawn
{
    [CreateAssetMenu(menuName = "CrazyPawn/Settings", fileName = "CrazyPawnSettings")]
    public class CrazyPawnSettings : ScriptableObject
    {
        [Header("Initial Spawn")]
        [SerializeField] public float InitialZoneRadius = 10f;
        [SerializeField] public int InitialPawnCount = 7;

        [Header("Materials")]
        [SerializeField] public Material DeleteMaterial;
        [SerializeField] public Material ActiveConnectorMaterial;

        [Header("Board")]
        [SerializeField] public int CheckerboardSize = 18;
        [SerializeField] public Color BlackCellColor = Color.yellow;
        [SerializeField] public Color WhiteCellColor = Color.green;
        
        [Header("Visuals")]
        public float CellSize = 1.5f; // размер клетки по ТЗ
        public float LineWidth = 0.07f; // толщина линии соединений
    }
}