using App.Infrastructure;
using App.Infrastructure.StateMachine;
using App.Infrastructure.States;
using UnityEngine;
using UnityEngine.UI;

namespace App.UI
{
    public class MainMenuBehaviour : MonoBehaviour
    {
        private const string ActionSceneName = "scene_action";
        private const string PawnSceneKey = "pawn_scene";
    
        [SerializeField] private Button _pownSceneButton;
        private IStateMachine _stateMachine;
    

        public void Construct(IStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
            SubscribeButtons();
        }

        private void SubscribeButtons()
        {
            _pownSceneButton.onClick.AddListener(OnRoundStart);
        }

        private void OnRoundStart()
        {
            var sceneData = new SceneData(ActionSceneName, PawnSceneKey);
            _stateMachine.Enter<LoadActionState, SceneData>(sceneData);
        }
    }
}