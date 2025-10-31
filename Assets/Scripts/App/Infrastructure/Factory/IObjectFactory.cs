using System;
using System.Collections;
using App.Infrastructure.Objects;

namespace App.Infrastructure.Factory
{
    public interface IObjectFactory : IDisposable
    {
        void CreateObject(Action<IObjectBehaviour> completeCallback); 
        void DestroyObject(IObjectBehaviour objectBehaviour);
        IEnumerator Initialize();
    }
}