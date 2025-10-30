using App.Infrastructure.Service;
using App.Infrastructure.States;

namespace App.Infrastructure.StateMachine
{
    public interface IStateMachine : IService
    {
        void Enter<TState>() where TState : class, IState;
        void Enter<TState, TPayload>(TPayload payload) where TState : class, IPayloadedState<TPayload>;
    }
}