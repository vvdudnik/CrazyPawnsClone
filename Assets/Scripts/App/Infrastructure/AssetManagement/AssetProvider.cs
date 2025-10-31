using UnityEngine;

namespace App.Infrastructure.AssetManagement
{
    public class AssetProvider : IAssetProvider
    {
        public GameObject Instantiate(string pathToPrefab)
        {
            var prefab = Resources.Load<GameObject>(pathToPrefab);
            return Object.Instantiate(prefab);
        }

        public GameObject Instantiate(string pathToPrefab, Vector3 at)
        {
            var prefab = Resources.Load<GameObject>(pathToPrefab);
            return Object.Instantiate(prefab, at, Quaternion.identity);
        }

        public GameObject Instantiate(string pathToPrefab, Transform parent)
        {
            var prefab = Resources.Load<GameObject>(pathToPrefab);
            return Object.Instantiate(prefab, parent);
        }
    }
}