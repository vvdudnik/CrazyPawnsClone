using System.Collections.Generic;
using App.Infrastructure.Service;
using UnityEngine;

namespace App.Infrastructure.AssetManagement
{
    public interface IObjectRegistryService : IService
    {
        public GameObject GetPrefab(int uid);
        public bool HasSpecification(int uid);
        public ObjectSpecification GetSpecification(int uid);
        public List<ObjectSpecification> GetAllRequiredSpecifications();



    }
}