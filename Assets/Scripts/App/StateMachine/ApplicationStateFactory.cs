using System;
using App.Infrastructure.States;
using UnityEngine;

namespace App.Infrastructure.StateMachine
{
    public class ApplicationStateFactory
    {
        private readonly InitialState.Factory _initialStateFactory;
        private readonly LoadProgressState.Factory _loadProcessStateFactory;
        private readonly LoadLobbyState.Factory _loadLobbyStateFactory;
        private readonly LobbyLoopState.Factory _lobbyLoopStateFactory;
        private readonly LoadActionState.Factory _loadActionStateFactory;
        private readonly ActionLoopState.Factory _actionLoopStateFactory;

        public ApplicationStateFactory(InitialState.Factory initialStateFactory, LoadProgressState.Factory loadProcessStateFactory, 
            LoadLobbyState.Factory loadLobbyStateFactory, LobbyLoopState.Factory lobbyLoopStateFactory, 
            LoadActionState.Factory loadActionStateFactory, ActionLoopState.Factory actionLoopStateFactory)
        {
            _initialStateFactory = initialStateFactory;
            _loadProcessStateFactory = loadProcessStateFactory;
            _loadLobbyStateFactory = loadLobbyStateFactory;
            _lobbyLoopStateFactory = lobbyLoopStateFactory;
            _loadActionStateFactory = loadActionStateFactory;
            _actionLoopStateFactory = actionLoopStateFactory;
        }
        
        internal IExitableState CreateState(Type stateType)
        {
            switch (stateType)
            {
                case Type _ when stateType == typeof(InitialState):
                    return _initialStateFactory.Create();
                case Type _ when stateType == typeof(LoadProgressState):
                    return _loadProcessStateFactory.Create();
                case Type _ when stateType == typeof(LoadLobbyState):
                    return _loadLobbyStateFactory.Create();
                case Type _ when stateType == typeof(LobbyLoopState):
                    return _lobbyLoopStateFactory.Create();
                case Type _ when stateType == typeof(LoadActionState):
                    return _loadActionStateFactory.Create();
                case Type _ when stateType == typeof(ActionLoopState):
                    return _actionLoopStateFactory.Create();
                default:
                    Debug.LogError($"state factory :: no factory for {stateType}");
                    return null;
            }
        }

    }
}