using System;
using App.Infrastructure.AssetManagement.Registries;
using App.Infrastructure.Objects;
using App.Infrastructure.Service;

namespace App.Levels.Factories
{
    public interface IObjectFactoryService : IService
    {
        public void CreateInteractableObject(InteractableObjectsId resourceId, Action<IObjectBehaviour> completeCallBack);

        void DestroyObject(ObjectBehaviour behaviour);
    }
}