using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace App.Infrastructure
{
    public class SceneLoader
    {
        public async UniTask LoadAsync(string sceneName, Action onLoad = null, bool isInnerScene = false)
        {
            AsyncOperation asyncOperation;

            if (isInnerScene)
            {
                asyncOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            }
            else
            {
                asyncOperation = LoadMainScene(sceneName, onLoad);
                if (asyncOperation == null)
                    return;
            }

            // Wait until the scene is fully loaded
            await asyncOperation.ToUniTask();

            // Optional delay to ensure everything initializes properly
            await UniTask.Delay(TimeSpan.FromSeconds(1));

            onLoad?.Invoke();
        }

        private AsyncOperation LoadMainScene(string sceneName, Action onLoad = null)
        {
            if (SceneManager.GetActiveScene().name == sceneName)
            {
                onLoad?.Invoke();
                return null;
            }

            return SceneManager.LoadSceneAsync(sceneName);
        }
    }
}