using App.Infrastructure.StateMachine;
using App.UI;
using App.UI.Factory;
using Cysharp.Threading.Tasks;
using Zenject;

namespace App.Infrastructure.States
{
    public class LoadLobbyState : IPayloadedState<string>
    {
        private readonly IStateMachine _stateMachine;
        private readonly IUIFactory _uiFactory;
        private readonly SceneLoader _sceneLoader;
        private readonly LoadCurtain _curtain;

        public LoadLobbyState(IStateMachine stateMachine, IUIFactory uiFactory, SceneLoader sceneLoader, LoadCurtain curtain)
        {
            _stateMachine = stateMachine;
            _uiFactory = uiFactory;
            _sceneLoader = sceneLoader;
            _curtain = curtain;
        }

        public void Enter(string sceneName)
        {
            _curtain.Show();
            LoadLobbyScene(sceneName).Forget();
        }

        private async  UniTask LoadLobbyScene(string sceneName)
        {
            await _sceneLoader.LoadAsync(sceneName, OnLoaded);
        }

        public void Exit()
        {
            _curtain.Hide();
        }

        private void OnLoaded()
        {
            InitializeUI();
            _stateMachine.Enter<LobbyLoopState>();
        }

        private void InitializeUI()
        {
            InitUIRoot();
            InitLobbyMainMenu();
        }
        
        private void InitUIRoot()
        {
            _uiFactory.CreateUIRoot();
        }

        private void InitLobbyMainMenu()
        {
             _uiFactory.CreateLobbyMainMenu();
        }
        
        public class Factory : PlaceholderFactory<LoadLobbyState>
        {
        }
    }
}