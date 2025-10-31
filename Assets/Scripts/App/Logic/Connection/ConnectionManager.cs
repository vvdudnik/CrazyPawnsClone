using System.Collections.Generic;
using CrazyPawn;
using UnityEngine;

namespace App.Logic
{
    public class ConnectionManager : MonoBehaviour
    {
        public CrazyPawnSettings Settings;
        public Material LineMaterial; // Unlit/Color белый (1,1,1)


        private PawnConnector _pending; // коннектор, откуда стартовали
        private readonly List<PawnConnector> _all = new();


        void Start()
        {
            // собрать все существующие коннекторы в сцене
            _all.Clear();
            _all.AddRange(FindObjectsOfType<PawnConnector>());
            foreach (var c in _all)
                if (c)
                    c.Manager = this;
        }


        public void Register(PawnConnector c)
        {
            if (!_all.Contains(c))
            {
                _all.Add(c);
                c.Manager = this;
            }
        }


        public void BeginOrCompleteConnection(PawnConnector c)
        {
            if (_pending == null)
            {
                _pending = c;
                SetConnectorsHighlight(true, c.Owner);
            }
            else
            {
                TryConnect(_pending, c);
                ClearPending();
            }
        }


        public void DragFrom(PawnConnector c)
        {
            if (_pending == null)
            {
                _pending = c;
                SetConnectorsHighlight(true, c.Owner);
            }
        }


        public void EndDrag(PawnConnector c)
        {
// завершение драга: если отпустили над другим валидным коннектором — соединим через OnMouseDown второго
            ClearPending();
        }


        void TryConnect(PawnConnector a, PawnConnector b)
        {
            Debug.LogError("!!! try to connect");
            if (a == null || b == null) return;
            if (a == b) return; // один и тот же
            if (a.Owner == b.Owner) return; // нельзя соединять коннекторы одной фигуры


            var go = new GameObject("ConnectionLine");
            var line = go.AddComponent<ConnectionLine>();
            line.Initialize(a.transform, b.transform, Settings.LineWidth, LineMaterial);
        }


        void SetConnectorsHighlight(bool on, Pawn exceptOfOwner)
        {
            if (!Settings || !Settings.ActiveConnectorMaterial) return;
            foreach (var c in _all)
            {
                if (!c || !c.Owner || c.Owner == exceptOfOwner) continue; // нельзя хайтлайтить свои
                var r = c.GetComponent<Renderer>();
                if (!r) continue;
                if (on) r.sharedMaterial = Settings.ActiveConnectorMaterial;
                else
                {
// восстановим материал из Pawn
                    int idx = System.Array.IndexOf(c.Owner.ConnectorRenderers, r);
                    if (idx >= 0 && idx < c.Owner._connectorMats.Length)
                        r.sharedMaterial = c.Owner._connectorMats[idx];
                }
            }
        }


        void ClearPending()
        {
            SetConnectorsHighlight(false, _pending ? _pending.Owner : null);
            _pending = null;
        }
    }
    
    
}