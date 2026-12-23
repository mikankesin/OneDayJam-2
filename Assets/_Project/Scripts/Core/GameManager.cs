using System;
using System.Collections;
using UnityEngine;

namespace JamTemplate.Core
{
    /// <summary>
    /// Gameシーンの状態（開始前・プレイ中・ポーズ・終了）をまとめて管理する。
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public enum GameState
        {
            Ready,
            Playing,
            Paused,
            Finished
        }

        private const float NormalTimeScale = 1f;
        private const float PausedTimeScale = 0f;

        [SerializeField] private CountdownTimer _timer;
        [SerializeField] private bool _isAutoStart = true;
        [SerializeField] private bool _isClearOnTimeUp = true;
        [SerializeField] private float _resultDelay = 1f;

        private GameState _state = GameState.Ready;

        public event Action<GameState> OnStateChanged;

        public static GameManager Instance { get; private set; }
        public GameState State => _state;
        public bool IsPlaying => _state == GameState.Playing;

        private void Awake()
        {
            Instance = this;
            GameSession.Reset();
        }

        private void OnEnable()
        {
            if (_timer != null)
            {
                _timer.OnTimeUp += HandleTimeUp;
            }
        }

        private void Start()
        {
            if (_isAutoStart)
            {
                StartGame();
            }
        }

        private void OnDisable()
        {
            if (_timer != null)
            {
                _timer.OnTimeUp -= HandleTimeUp;
            }
        }

        private void OnDestroy()
        {
            // ポーズ中にシーンを抜けても、次のシーンが止まったままにならないようにする
            Time.timeScale = NormalTimeScale;
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>
        /// プレイを始める。開始前に「3, 2, 1」などの演出を入れたいときは
        /// _isAutoStartを切って、演出の最後でこれを呼ぶ。
        /// </summary>
        public void StartGame()
        {
            if (_state != GameState.Ready) return;

            if (_timer != null)
            {
                _timer.StartTimer();
            }

            ChangeState(GameState.Playing);
        }

        /// <summary>
        /// ポーズする。プレイ中のときだけ効く。
        /// </summary>
        public void Pause()
        {
            if (_state != GameState.Playing) return;

            Time.timeScale = PausedTimeScale;
            ChangeState(GameState.Paused);
        }

        /// <summary>
        /// ポーズを解除する。ポーズ中のときだけ効く。
        /// </summary>
        public void Resume()
        {
            if (_state != GameState.Paused) return;

            Time.timeScale = NormalTimeScale;
            ChangeState(GameState.Playing);
        }

        /// <summary>
        /// ポーズ ⇔ プレイ中 を切り替える。ポーズボタン1つで済むようにするため。
        /// </summary>
        public void TogglePause()
        {
            if (_state == GameState.Playing)
            {
                Pause();
            }
            else if (_state == GameState.Paused)
            {
                Resume();
            }
        }

        /// <summary>
        /// ゲームを終えてResultシーンへ進む。
        /// 終わった瞬間に切り替わると何が起きたか分からないので、少し待ってから進む。
        /// </summary>
        public void Finish(bool isCleared)
        {
            if (_state == GameState.Finished) return;

            Time.timeScale = NormalTimeScale;
            if (_timer != null)
            {
                _timer.Stop();
            }

            GameSession.SetResult(isCleared);
            ChangeState(GameState.Finished);
            StartCoroutine(GoToResultRoutine());
        }

        private void HandleTimeUp()
        {
            Finish(_isClearOnTimeUp);
        }

        private void ChangeState(GameState state)
        {
            _state = state;
            OnStateChanged?.Invoke(_state);
        }

        private IEnumerator GoToResultRoutine()
        {
            yield return new WaitForSeconds(_resultDelay);

            if (SceneLoader.Instance == null)
            {
                Debug.LogWarning("SceneLoaderがないため、Resultシーンへ進めません。");
                yield break;
            }

            SceneLoader.Instance.Load(SceneNames.Result);
        }
    }
}
