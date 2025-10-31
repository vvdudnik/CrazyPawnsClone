using UnityEngine;

namespace App.Infrastructure.Objects
{
    public class ObjectBehaviour : MonoBehaviour, IObjectBehaviour
    {
        public virtual void OnPoolOut()
        {
        }

        public virtual void OnPoolIn()
        {
        }

        public virtual void Create()
        {
        }

        public virtual void Destroy()
        {

        }
    }
}