using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace App.UI
{
    public class LoadCurtain : MonoBehaviour
    {
        [SerializeField] private CanvasGroup Curtain;
        [SerializeField] private float hideDuration = 1f;

        [Tooltip("Use unscaled time (ignores Time.timeScale).")]
        [SerializeField] private bool useUnscaledTime = false;

        private CancellationTokenSource _hideCts;

        public void Show()
        {
            CancelHideIfAny();
            gameObject.SetActive(true);
            if (Curtain != null) Curtain.alpha = 1f;
        }

        public void Hide()
        {
            // Prevent overlapping fades
            CancelHideIfAny();

            _hideCts = new CancellationTokenSource();
            HideInAsync(_hideCts.Token).Forget();
        }

        private async UniTaskVoid HideInAsync(CancellationToken token)
        {
            if (Curtain == null)
            {
                gameObject.SetActive(false);
                return;
            }

            // Ensure active while fading out
            if (!gameObject.activeSelf) gameObject.SetActive(true);

            float elapsed = 0f;
            float duration = Mathf.Max(0.0001f, hideDuration);

            // Frame-by-frame fade (smooth vs the original stepwise 0.03)
            while (Curtain.alpha > 0f)
            {
                float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
                elapsed += dt;
                Curtain.alpha = 1f - Mathf.Clamp01(elapsed / duration);

                // Yield to next frame, cancellable
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }

            Curtain.alpha = 0f;
            gameObject.SetActive(false);
        }

        private void OnDestroy() => CancelHideIfAny();

        private void CancelHideIfAny()
        {
            if (_hideCts == null) return;
            _hideCts.Cancel();
            _hideCts.Dispose();
            _hideCts = null;
        }
    }
}
