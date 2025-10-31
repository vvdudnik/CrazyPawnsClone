using System;
using System.Collections;
using App.Infrastructure.AssetManagement;
using App.Infrastructure.Objects;
using App.Infrastructure.Pool;
using UnityEngine;

namespace App.Infrastructure.Factory
{
    public class ResourceLoadFactory : IObjectFactory
    {
        private readonly GameObjectPool<ObjectBehaviour> _pool;
        private readonly ObjectSpecification _specification;
        private readonly IObjectRegistryService _registryService;
        
        public ResourceLoadFactory(ObjectSpecification specification, IObjectRegistryService objectRegistryService)
        {
            _specification = specification;
            _registryService = objectRegistryService;
            var prefab = _registryService.GetPrefab(_specification.Uid);

            if (prefab != null)
            {
                _pool = new GameObjectPool<ObjectBehaviour>(prefab, specification.PoolSize);
            }
        }

        void IObjectFactory.CreateObject(Action<IObjectBehaviour> completeCallback)
        {
            if (_pool == null)
            {
                Debug.LogError("no pool created for specification: type = " + _specification.ResourceType + ", id = " + _specification.ResourceId);
                return;
            }
            
            var poolObject = _pool.Acquire();
            if (poolObject == null)
            {
                Debug.LogError($"asset factory :: add {typeof(ObjectBehaviour)} script to resource id = {_specification.ResourceId} and type = {_specification.ResourceType}");
                return;
            }
            
            poolObject.Create();
            completeCallback?.Invoke(poolObject);
        }

        void IObjectFactory.DestroyObject(IObjectBehaviour objectBehaviour)
        {
            var behaviour = (ObjectBehaviour)objectBehaviour;
            var poolObject = behaviour.GetComponent<ObjectBehaviour>();
            objectBehaviour.Destroy();
            ReleaseObject(poolObject);
        }
        
        IEnumerator IObjectFactory.Initialize()
        {
            yield return null;
        }

        private void ReleaseObject(ObjectBehaviour poolObject)
        {
            _pool.Release(poolObject);
        }

        void IDisposable.Dispose()
        {
            
        }
    }
}