using App.Infrastructure.Service;
using UnityEngine;

namespace App.Infrastructure.AssetManagement
{
    public interface IAssetProvider : IService
    {
        GameObject Instantiate(string pathToPrefab);
        GameObject Instantiate(string pathToPrefab, Vector3 at);

        public GameObject Instantiate(string pathToPrefab, Transform parent);

    }
}