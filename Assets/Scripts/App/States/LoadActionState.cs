using App.Infrastructure.StateMachine;
using App.UI;
using Cysharp.Threading.Tasks;
using Zenject;

namespace App.Infrastructure.States
{
    public class LoadActionState : IPayloadedState<SceneData>
    {
        private readonly IStateMachine _stateMachine;
        private readonly SceneLoader _sceneLoader;
        private readonly LoadCurtain _curtain;
        private SceneData _sceneData;

        public LoadActionState(IStateMachine stateMachine, SceneLoader sceneLoader, LoadCurtain curtain)
        {
            _stateMachine = stateMachine;
            _sceneLoader = sceneLoader;
            _curtain = curtain;
        }

        public void Enter(SceneData sceneData)
        {
            _curtain.Show();
            _sceneData = sceneData;
            _sceneLoader.LoadAsync(_sceneData.ParentScene,OnMainSceneLoaded).Forget();
        }

        public void Exit()
        {
            _curtain.Hide();
        }

        private void OnMainSceneLoaded()
        {
            _sceneLoader.LoadAsync(_sceneData.SceneName, OnInnerSceneLoaded,true).Forget();
        }

        private void OnInnerSceneLoaded()
        {
            _stateMachine.Enter<ActionLoopState>();
        }
        
        public class Factory : PlaceholderFactory<LoadActionState>
        {
        }
    }
}