using App.Infrastructure.StateMachine;
using Cysharp.Threading.Tasks;
using Zenject;

namespace App.Infrastructure.States
{
    public class InitialState : IState
    {
        private const string Initial = "scene_entry";
        private readonly IStateMachine _stateMachine;
        private readonly SceneLoader _sceneLoader;
        //TO DO config service

        public InitialState(IStateMachine stateMachine, SceneLoader sceneLoader)
        {
            _stateMachine = stateMachine;
            _sceneLoader = sceneLoader;
            InitializeConfigs().Forget();
        }

        public void Enter()
        {
            LoadInitialScene().Forget();
        }

        public void Exit()
        {
        }

        private async UniTask InitializeConfigs()
        {
            // await _configRegisterService.Initialize();
        }


        private async UniTask LoadInitialScene()
        {
            await _sceneLoader.LoadAsync(Initial, EnterLoadLevel);
        }

        private void EnterLoadLevel()
        {
            _stateMachine.Enter<LoadProgressState>();
        }
        
        public class Factory : PlaceholderFactory<InitialState>
        {
        }
    }
}