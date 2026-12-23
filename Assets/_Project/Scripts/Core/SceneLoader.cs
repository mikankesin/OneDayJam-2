using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JamTemplate.Core
{
    /// <summary>
    /// フェード付きでシーンを切り替える。Systemsプレハブに付いていて、シーンをまたいで残る。
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        private const float TransparentAlpha = 0f;
        private const float OpaqueAlpha = 1f;
        private const float NormalTimeScale = 1f;

        [SerializeField] private CanvasGroup _fadeGroup;
        [SerializeField] private float _fadeDuration = 0.3f;

        private bool _isLoading;

        public static SceneLoader Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            SetFadeAlpha(TransparentAlpha);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>
        /// フェードアウト → シーン読み込み → フェードインの順で切り替える。
        /// 読み込み中に連打されても二重に読み込まないよう、読み込み中は無視する。
        /// </summary>
        public void Load(string sceneName)
        {
            if (_isLoading) return;

            StartCoroutine(LoadRoutine(sceneName));
        }

        private IEnumerator LoadRoutine(string sceneName)
        {
            _isLoading = true;
            yield return Fade(TransparentAlpha, OpaqueAlpha);

            // ポーズ中に切り替えても、次のシーンが止まったままにならないようにする
            Time.timeScale = NormalTimeScale;
            yield return SceneManager.LoadSceneAsync(sceneName);

            yield return Fade(OpaqueAlpha, TransparentAlpha);
            _isLoading = false;
        }

        private IEnumerator Fade(float from, float to)
        {
            if (_fadeGroup == null) yield break;

            float elapsed = 0f;
            while (elapsed < _fadeDuration)
            {
                // ポーズ中（timeScale = 0）でもフェードが進むよう、unscaledを使う
                elapsed += Time.unscaledDeltaTime;
                SetFadeAlpha(Mathf.Lerp(from, to, elapsed / _fadeDuration));
                yield return null;
            }

            SetFadeAlpha(to);
        }

        private void SetFadeAlpha(float alpha)
        {
            if (_fadeGroup == null) return;

            _fadeGroup.alpha = alpha;
            _fadeGroup.blocksRaycasts = alpha > TransparentAlpha;
        }
    }
}
