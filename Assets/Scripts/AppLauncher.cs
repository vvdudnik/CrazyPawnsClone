using App.Infrastructure.States;
using UnityEngine;
using Zenject;

namespace App.Infrastructure
{
    public class AppLauncher : MonoBehaviour
    {
        private MainApplication _instance;
        private void Awake()
        {
            _instance.StateMachine.Enter<InitialState>();
        }

        [Inject]
        public void Construct(MainApplication app)
        {
            _instance = app;
            Debug.LogError("constract instance");
        }
    }
}