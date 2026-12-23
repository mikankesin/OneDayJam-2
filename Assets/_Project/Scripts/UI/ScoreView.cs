using JamTemplate.Core;
using TMPro;
using UnityEngine;

namespace JamTemplate.UI
{
    /// <summary>
    /// 今のスコアを表示する。スコアが変わったときだけ書き換える。
    /// </summary>
    public class ScoreView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _label;
        [SerializeField] private string _format = "SCORE {0}";

        private void OnEnable()
        {
            GameSession.OnScoreChanged += HandleScoreChanged;
            UpdateLabel(GameSession.Score);
        }

        private void OnDisable()
        {
            GameSession.OnScoreChanged -= HandleScoreChanged;
        }

        private void HandleScoreChanged(int score)
        {
            UpdateLabel(score);
        }

        private void UpdateLabel(int score)
        {
            if (_label == null) return;

            _label.text = string.Format(_format, score);
        }
    }
}
