using System;
using System.Collections.Generic;
using App.Infrastructure.States;

namespace App.Infrastructure.StateMachine
{
    public class ApplicationStateMachine : IStateMachine
    {
         private readonly Dictionary<Type, IExitableState> _states = new Dictionary<Type, IExitableState>();
        private IExitableState _activeState;
        private readonly ApplicationStateFactory _stateFactory;

        public ApplicationStateMachine(ApplicationStateFactory stateFactory)
        {
            _stateFactory = stateFactory;
        }
        public void Enter<TState>() where TState : class, IState
        {
            var state = ChangeState<TState>();
            state.Enter();
        }

        public void Enter<TState, TPayload>(TPayload payload) where TState : class, IPayloadedState<TPayload>
        {
            var state = ChangeState<TState>();
            state.Enter(payload);
        }

        public TState ChangeState<TState>() where TState : class, IExitableState
        {
            _activeState?.Exit();
            var state = GetState<TState>();
            _activeState = state;
            return state;
        }

        public TState GetState<TState>() where TState : class, IExitableState
        {
            var stateType = typeof(TState);
            IExitableState state;
            if (! _states.TryGetValue(stateType, out state))
            {
                state = _stateFactory.CreateState(stateType);
                _states[stateType] = state;
            }

            return state as TState;
        }
    }
}