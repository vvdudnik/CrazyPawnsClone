
using App.Infrastructure.StateMachine;
using Zenject;

namespace App.Infrastructure.States
{
    public class LobbyLoopState : IState
    {
        private readonly IStateMachine _stateMachine;
        private const string ActionSceneName = "scene_action";
        private const string InnerSceneName = "hand_mode_scene";

        public LobbyLoopState(IStateMachine stateMachine)
        {
            _stateMachine = stateMachine;

        }
        public void Exit()
        {
        }

        public void Enter()
        {
            //MoveToDefaultActionScene();
        }

        private void MoveToDefaultActionScene()
        {
            var sceneData = new SceneData(ActionSceneName, InnerSceneName);
            _stateMachine.Enter<LoadActionState, SceneData>(sceneData);
        }
        
        public class Factory : PlaceholderFactory<LobbyLoopState>
        {
        }
    }
}