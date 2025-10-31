using System;
using App.Infrastructure.AssetManagement;
using App.Infrastructure.AssetManagement.Registries;
using App.Infrastructure.Factory;
using App.Infrastructure.Objects;
using UnityEngine;

namespace App.Levels.Factories
{
    public class ObjectFactoryService : ObjectFactoryStorage, IObjectFactoryService
    {
        private readonly IObjectRegistryService _registryService;

        public ObjectFactoryService(IObjectRegistryService registryService)
        {
            _registryService = registryService;
            Load();
        }

        private void Load()
        {
            var specifications = _registryService.GetAllRequiredSpecifications();
            foreach (var specification in specifications)
            {
                AddFactory(specification);
            }
        }

        void IObjectFactoryService.CreateInteractableObject(InteractableObjectsId resourceId,
            Action<IObjectBehaviour> completeCallBack)
        {
            CreateObjectAsync((byte)ResourceType.InteractableObject, (short)resourceId,
                false, completeCallBack);
        }


        void IObjectFactoryService.DestroyObject(ObjectBehaviour behaviour)
        {
            DestroyObject(behaviour);
        }

        private void AddFactory(ObjectSpecification specification)
        {
            IObjectFactory newFactory = new ResourceLoadFactory(specification, _registryService);
            AddFactory(specification.Uid, newFactory);
        }
        
        private void CreateObjectAsync(byte resourceType, short resourceId, bool selfHandledDestroy,
            Action<IObjectBehaviour> completeCallBack)
        {
            var uid = ResourceUtil.GetUid(resourceType, resourceId);

            if (!HasFactory(uid))
            {
                if (!_registryService.HasSpecification(uid))
                {
                    Debug.LogError(
                        $"object factory :: no specification for resource {resourceType} and id = {resourceId}, " +
                        $"register it in resource registry and registry module");
                    return;
                }

                var specification = _registryService.GetSpecification(uid);
                AddFactory(specification);

            }

            CreateObject(uid, selfHandledDestroy, completeCallBack);
        }
    
    }
}