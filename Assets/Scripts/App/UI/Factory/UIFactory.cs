using App.Infrastructure.AssetManagement;
using App.Infrastructure.StateMachine;
using UnityEngine;

namespace App.UI.Factory
{
    class UIFactory : IUIFactory
    {
        private readonly IAssetProvider _assets;
        private readonly IStateMachine _stateMachine;

        private Transform _uiRoot;

        public UIFactory(IAssetProvider assets, IStateMachine stateMachine)
        {
            _assets = assets;
            _stateMachine = stateMachine;
        }
        void IUIFactory.CreateLobbyMainMenu()
        {
            GameObject menuGameObject = _assets.Instantiate(AssetPath.LobbyMainMenuPath, _uiRoot);
            MainMenuBehaviour mainMenuBehaviour = menuGameObject.GetComponent<MainMenuBehaviour>();
            mainMenuBehaviour.Construct(_stateMachine);
        }

        void IUIFactory.CreateUIRoot()
        {
            _uiRoot = _assets.Instantiate(AssetPath.UIRootPath).transform;
        }
    }
}