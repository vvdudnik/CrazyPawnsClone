using UnityEngine;

namespace App.Logic
{
    public class PawnConnector : MonoBehaviour
    {
        public Pawn Owner;
        public ConnectionManager Manager;


        void OnMouseDown()
        {
            Debug.LogError($"!!! OnMouseDown {this.GetHashCode()}");
            Manager?.BeginOrCompleteConnection(this);
        }


        void OnMouseDrag()
        {
            Manager?.DragFrom(this);
        }
        
    }    
}
