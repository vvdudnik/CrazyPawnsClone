using App.Infrastructure.AssetManagement.Registries;
using App.Levels.Factories;
using CrazyPawn;
using UnityEngine;
using Zenject;

namespace App.Logic
{
    public class PawnFieldSpawner : MonoBehaviour
    {
        public CrazyPawnSettings Settings;

        private IObjectFactoryService _objectFactoryService;
        private ConnectionManager _connectionManager;


        [Inject]
        public void Construct(IObjectFactoryService objectFactoryService, ConnectionManager connectionManager)
        {
            _objectFactoryService = objectFactoryService;
            _connectionManager = connectionManager;
            Spawm();
        }

        private void Spawm()
        {
            for (int i = 0; i < Settings.InitialPawnCount; i++)
            {
                Vector2 p = Random.insideUnitCircle * Settings.InitialZoneRadius;
                //var pawnGO = Instantiate(PawnPrefab, new Vector3(p.x, 0f, p.y), Quaternion.identity);
                _objectFactoryService.CreateInteractableObject(InteractableObjectsId.Pawn, behaviour =>
                {
                    if (behaviour is Pawn pawnBehaviour)
                    {
                        pawnBehaviour.transform.position = new Vector3(p.x, 0f, p.y);
                        var drag = pawnBehaviour.GetComponent<DraggablePawn>();
                        var connectors = pawnBehaviour.GetComponentsInChildren<PawnConnector>();
                        if (drag)
                        {
                            drag.Initialize(_objectFactoryService);
                            drag.Settings = Settings;
                        }

                        foreach (var pawnConnector in connectors)
                        {
                            pawnConnector.Owner = pawnBehaviour; 
                            _connectionManager.Register(pawnConnector);
                        }
                    }
                    else
                    {
                        Debug.LogError($"pawn field spawner :: wrong behaviour type {behaviour}");
                    }
                });




            }
        }
    }
}

