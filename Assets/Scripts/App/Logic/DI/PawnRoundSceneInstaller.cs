using App.Infrastructure.AssetManagement;
using App.Levels.Factories;
using UnityEngine;
using Zenject;

namespace App.Logic.DI
{
    public class PawnRoundSceneInstaller : MonoInstaller<PawnRoundSceneInstaller>
    {
        public GameObject SpawnerPrefab;
        public GameObject ConnectionManagerPrefab;

        public override void InstallBindings()
        {
            Container.Bind<IObjectRegistryService>().To<ObjectRegistryService>().AsSingle().NonLazy();
            Container.Bind<IObjectFactoryService>().To<ObjectFactoryService>().AsSingle().NonLazy();

            ConnectionManager connectionManager =
                Container.InstantiatePrefabForComponent<ConnectionManager>(ConnectionManagerPrefab);
            Container.Bind<ConnectionManager>().FromInstance(connectionManager);


            PawnFieldSpawner pawnFieldSpawner =
                Container.InstantiatePrefabForComponent<PawnFieldSpawner>(SpawnerPrefab);
            Container.Bind<PawnFieldSpawner>().FromInstance(pawnFieldSpawner);
        }
    }
}