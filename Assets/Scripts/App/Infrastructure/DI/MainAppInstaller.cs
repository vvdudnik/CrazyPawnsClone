using App.Infrastructure.AssetManagement;
using App.Infrastructure.StateMachine;
using App.Infrastructure.States;
using App.UI;
using App.UI.Factory;
using UnityEngine;
using Zenject;

namespace App.Infrastructure.DI
{
    public class MainAppInstaller : MonoInstaller<MainAppInstaller>
    {
       public GameObject AppLaunchPrefab;
       public GameObject CurtainPrefab;
        
        public override void InstallBindings()
        {
            RegisterStateMachine();
            Debug.LogError("init state machine");
            RegisterMainApplication();
            RegisterCurtain(); // TODO Delete later
            RegisterServices();

        }

        private void RegisterCurtain()
        {
            LoadCurtain curtain = Container
                .InstantiatePrefabForComponent<LoadCurtain>(CurtainPrefab);
            Container.Bind<LoadCurtain>().FromInstance(curtain);
        }

        private void RegisterMainApplication()
        {
            Container.Bind<MainApplication>().AsSingle();
            Container.Bind<SceneLoader>().AsSingle().NonLazy();
            AppLauncher appLauncher =
                Container.InstantiatePrefabForComponent<AppLauncher>(AppLaunchPrefab);
            Container.Bind<AppLauncher>().FromInstance(appLauncher);
        }

        private void RegisterStateMachine()
        {
            Container.BindInterfacesAndSelfTo<InitialState>().AsSingle();
            Container.BindInterfacesAndSelfTo<LoadProgressState>().AsSingle();
            Container.BindInterfacesAndSelfTo<LoadLobbyState>().AsSingle();
            Container.BindInterfacesAndSelfTo<LobbyLoopState>().AsSingle();
            Container.BindInterfacesAndSelfTo<LoadActionState>().AsSingle();
            Container.BindInterfacesAndSelfTo<ActionLoopState>().AsSingle();

            Container.BindFactory<InitialState, InitialState.Factory>().AsCached();
            Container.BindFactory<LoadProgressState, LoadProgressState.Factory>().WhenInjectedInto<ApplicationStateFactory>();
            Container.BindFactory<LoadLobbyState, LoadLobbyState.Factory>().WhenInjectedInto<ApplicationStateFactory>();
            Container.BindFactory<LobbyLoopState, LobbyLoopState.Factory>().WhenInjectedInto<ApplicationStateFactory>();
            Container.BindFactory<LoadActionState, LoadActionState.Factory>().WhenInjectedInto<ApplicationStateFactory>();
            Container.BindFactory<ActionLoopState, ActionLoopState.Factory>().WhenInjectedInto<ApplicationStateFactory>();
            Container.Bind<ApplicationStateFactory>().AsSingle();
            Container.Bind<IStateMachine>().To<ApplicationStateMachine>().AsSingle();
        }

        private void RegisterServices()
        {
            // Container.Bind<IConfigService>().To<ConfigService>().AsSingle();
            Container.Bind<IAssetProvider>().To<AssetProvider>().AsSingle();
            // Container.Bind<IConfigRegisterService>().To<ConfigRegistrationService>().AsSingle();
            // Container.Bind<ILocalizationService>().To<LocalizationService>().AsSingle();
            Container.Bind<IUIFactory>().To<UIFactory>().AsSingle();
        }


    }
}