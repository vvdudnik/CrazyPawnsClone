using Zenject;

namespace App.Infrastructure.States
{
    public class ActionLoopState : IState
    {
        public void Exit()
        {
        }

        public void Enter()
        {
        }

        public class Factory : PlaceholderFactory<ActionLoopState>
        {
        }
    }
}