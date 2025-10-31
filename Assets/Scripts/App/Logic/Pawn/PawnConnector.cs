using UnityEngine;

namespace App.Logic
{
    public class PawnConnector : MonoBehaviour
    {
        public Pawn Owner;
        public ConnectionManager Manager;


        void OnMouseDown() { Manager?.BeginOrCompleteConnection(this); }


        void OnMouseDrag() { Manager?.DragFrom(this); }


        void OnMouseUp() { Manager?.EndDrag(this); }
    }    
}
