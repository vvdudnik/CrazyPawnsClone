using System;
using System.Collections.Generic;
using System.Linq;
using Toolbox.Settings;
using UnityEngine;

namespace App.Infrastructure.AssetManagement
{
    public class ResourceLoadRegistry<T, TK> : SystemSettings<TK> where T : Enum where TK : ScriptableObject
    {
        [SerializeField]
        private Toolbox.Settings.SerializableDictionary<T, GameObject> _items = new Toolbox.Settings.SerializableDictionary<T, GameObject>();

        public GameObject Get(T key)
        {
            if (_items.ContainsKey(key))
            {
                return _items[key];
            }

            Debug.LogError("no object with key = " + key + " in registry, add it yo the registry scriptable object");
            return null;
        }
        
        public Dictionary<T, GameObject> GetAll()
        {
            return _items.ToDictionary(x => x.Key, x => x.Value);
        }
    }
}