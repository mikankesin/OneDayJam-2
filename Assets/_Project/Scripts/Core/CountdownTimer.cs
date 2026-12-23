using System;
using TMPro;
using UnityEngine;

namespace JamTemplate.Core
{
    /// <summary>
    /// 制限時間のカウントダウン。0になったらOnTimeUpを出す。
    /// </summary>
    public class CountdownTimer : MonoBehaviour
    {
        private const float ZeroTime = 0f;

        [SerializeField] private float _duration = 60f;
        [SerializeField] private TMP_Text _label;

        private float _remaining;
        private bool _isRunning;

        public event Action OnTimeUp;

        public float Remaining => _remaining;
        public bool IsRunning => _isRunning;

        private void Awake()
        {
            _remaining = _duration;
            UpdateLabel();
        }

        private void Update()
        {
            if (!_isRunning) return;

            _remaining -= Time.deltaTime;
            if (_remaining <= ZeroTime)
            {
                _remaining = ZeroTime;
                _isRunning = false;
                UpdateLabel();
                OnTimeUp?.Invoke();
                return;
            }

            UpdateLabel();
        }

        /// <summary>
        /// 残り時間を最初に戻して数え始める。
        /// </summary>
        public void StartTimer()
        {
            _remaining = _duration;
            _isRunning = true;
            UpdateLabel();
        }

        /// <summary>
        /// 残り時間を残したまま止める。ゲーム終了時に使う。
        /// </summary>
        public void Stop()
        {
            _isRunning = false;
        }

        /// <summary>
        /// 残り時間を増やす（マイナスで減らす）。時間ボーナスやペナルティ用。
        /// </summary>
        public void AddTime(float seconds)
        {
            _remaining = Mathf.Max(ZeroTime, _remaining + seconds);
            UpdateLabel();
        }

        private void UpdateLabel()
        {
            if (_label == null) return;

            // 「0.3秒」を「0」と見せると終わったように見えるので、切り上げて表示する
            _label.text = Mathf.CeilToInt(_remaining).ToString();
        }
    }
}
