using System;
using System.Collections.Generic;
using App.Infrastructure.Objects;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace App.Infrastructure.Factory
{
    public class ObjectFactoryStorage
    {
        private readonly Dictionary<int, IObjectFactory> _factories = new Dictionary<int, IObjectFactory>();

        private readonly Dictionary<IObjectBehaviour, IObjectFactory> _objects =
            new Dictionary<IObjectBehaviour, IObjectFactory>();

        protected void AddFactory(int uid, IObjectFactory factory)
        {
            _factories[uid] = factory;
        }

        protected bool HasFactory(int uid)
        {
            return _factories.ContainsKey(uid);
        }

        protected void CreateObject(int uid, bool selfHandledDestroy, Action<IObjectBehaviour> completeCallBack)
        {
            if (_factories.TryGetValue(uid, out var factory))
            {
                factory.CreateObject((behaviour) =>
                {
                    if (behaviour != null)
                    {
                        if (!selfHandledDestroy)
                        {
                            _objects[behaviour] = factory;
                        }
                    }
                    else
                    {
                        Debug.LogError("no IObjectBehaviour for resource = " + uid);
                    }

                    completeCallBack?.Invoke(behaviour);
                });
            }
            else
            {
                Debug.LogError(
                    $"object factory component :: cannot find object factory for uid = {uid}, register it by calling AddFactory");
            }
        }

        public void DestroyObject(IObjectBehaviour behaviour)
        {
            if (_objects.TryGetValue(behaviour, out var factory))
            {
                _objects.Remove(behaviour);
                factory.DestroyObject(behaviour);
            }
            else
            {
                Debug.LogError($"object factory component :: cannot find object for = {behaviour}");
            }
        }

        public void Dispose()
        {
            foreach (var item in _factories)
            {
                item.Value.Dispose();
            }

            _factories.Clear();
            _objects.Clear();
        }
    }
}