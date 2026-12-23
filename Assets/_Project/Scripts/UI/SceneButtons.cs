using JamTemplate.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JamTemplate.UI
{
    /// <summary>
    /// ボタンのOnClickから呼ぶシーン移動。
    /// SceneLoaderはシーンをまたいで残るためインスペクターで直接つなげないので、これを間に挟む。
    /// </summary>
    public class SceneButtons : MonoBehaviour
    {
        /// <summary>
        /// タイトルへ戻る。
        /// </summary>
        public void GoToTitle()
        {
            Load(SceneNames.Title);
        }

        /// <summary>
        /// ゲームを始める（リトライにも使う）。
        /// </summary>
        public void GoToGame()
        {
            Load(SceneNames.Game);
        }

        /// <summary>
        /// ゲームを終了する。エディタでは再生を止める。WebGLでは何も起きない。
        /// </summary>
        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void Load(string sceneName)
        {
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.Load(sceneName);
                return;
            }

            // Systemsプレハブがなくても最低限シーン移動はできるようにする
            Debug.LogWarning("SceneLoaderがないため、フェードなしで移動します。");
            SceneManager.LoadScene(sceneName);
        }
    }
}
