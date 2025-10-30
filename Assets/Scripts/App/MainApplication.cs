using App.Infrastructure.StateMachine;
using Zenject;

namespace App
{
    public class MainApplication
    {
        public readonly IStateMachine StateMachine;
    
        [Inject]
        public MainApplication(IStateMachine stateMachine)
        {
            StateMachine = stateMachine;
        }
    }
}