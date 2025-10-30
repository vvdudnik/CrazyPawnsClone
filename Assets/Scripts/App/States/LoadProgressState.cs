using App.Infrastructure.StateMachine;
using Zenject;

namespace App.Infrastructure.States
{
    public class LoadProgressState : IState
    {
        private const string LobbySceneName = "scene_lobby";
        private readonly IStateMachine _gameStateMachine;


        public LoadProgressState(IStateMachine gameStateMachine)
        {
            _gameStateMachine = gameStateMachine;
        }

        public void Enter()  
        {
            LoadProgressOrInitNew();
            _gameStateMachine.Enter<LoadLobbyState,string>(LobbySceneName);        
        }

        public void Exit()
        {
        }

        private void LoadProgressOrInitNew()
        {
        }
        
        public class Factory : PlaceholderFactory<LoadProgressState>
        {
        }
        
    }
}