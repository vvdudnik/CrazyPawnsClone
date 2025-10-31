using CrazyPawn;
using UnityEngine;

namespace App.Logic
{
    [ExecuteAlways]
    public class BoardGenerator : MonoBehaviour
    {
        public CrazyPawnSettings Settings;
        public MeshRenderer BoardRenderer; // Квад с материалом Unlit/Color или Standard

        void OnValidate()
        {
            UpdateBoard();
        }

        void Start()
        {
            UpdateBoard();
        }


        void UpdateBoard()
        {
            if (!Settings || !BoardRenderer)
                return;

            int n = Mathf.Max(1, Settings.CheckerboardSize);
            float s = Settings.CellSize;
            float size = n * s;
            transform.localScale = new Vector3(size, size, 1f);


            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    bool isDark = (x + y) % 2 == 0;
                    tex.SetPixel(x, y, isDark ? Settings.BlackCellColor : Settings.WhiteCellColor);
                }
            }

            tex.Apply();
            var mat = BoardRenderer.sharedMaterial;
            if (mat && mat.HasProperty("_MainTex"))
            {
                mat.mainTexture = tex;
            }


            // центрируем в (0,0,0)
            transform.position = Vector3.zero;
        }


        public bool IsInsideBoard(Vector3 worldPos)
        {
            int n = Mathf.Max(1, Settings.CheckerboardSize);
            float half = n * Settings.CellSize * 0.5f;
            return (worldPos.x >= -half && worldPos.x <= half && worldPos.z >= -half && worldPos.z <= half);
        }
    }
}