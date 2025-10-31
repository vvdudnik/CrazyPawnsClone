using System;
using System.Collections.Generic;
using App.Infrastructure.AssetManagement.Registries;
using UnityEngine;

namespace App.Infrastructure.AssetManagement
{
    public class ObjectRegistryService : IObjectRegistryService
    {
        private const int PoolSize = 10;
        private readonly Dictionary<int, ObjectSpecification> _specifications = new Dictionary<int, ObjectSpecification>();
        private readonly Dictionary<int, GameObject> _prefabs = new Dictionary<int, GameObject>();

        public ObjectRegistryService()
        {
            Load();
        }


        GameObject IObjectRegistryService.GetPrefab(int uid)
        {
            return _prefabs[uid];
        }
        
        bool IObjectRegistryService.HasSpecification(int uid)
        {
            return _specifications.ContainsKey(uid);
        }

        ObjectSpecification IObjectRegistryService.GetSpecification(int uid)
        {
            return _specifications[uid];
        }

        List<ObjectSpecification> IObjectRegistryService.GetAllRequiredSpecifications()
        {
            var result = new List<ObjectSpecification>();
            foreach (var pair in _specifications)
            {
                result.Add(pair.Value);
            }
            
            return result;
        }

        private void Load()
        {
            var interactableObjects = InteractableObjectsRegistry.Instance.GetAll();
            RegisterResourceLoad(ResourceType.InteractableObject, interactableObjects);
        }

        private void RegisterResourceLoad<T>(ResourceType resourceType, Dictionary<T, GameObject> data) where T : Enum
        {
            foreach (var pair in data)
            {
                var resourceId = Convert.ToInt16(pair.Key);
                var prefab = pair.Value;
                RegisterResourceLoad(resourceType, resourceId, prefab);
            }
        }

        private void RegisterResourceLoad(ResourceType resourceType, short resourceId, GameObject prefab)
        {
            var specification = new ObjectSpecification(resourceType, resourceId, PoolSize); // todo pool size
            _prefabs[specification.Uid] = prefab;
            _specifications[specification.Uid] = specification;
        }
    }
    
}