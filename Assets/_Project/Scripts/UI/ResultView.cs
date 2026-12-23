using JamTemplate.Core;
using TMPro;
using UnityEngine;

namespace JamTemplate.UI
{
    /// <summary>
    /// Resultシーンで、クリアしたかとスコアを表示する。
    /// </summary>
    public class ResultView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _resultLabel;
        [SerializeField] private TMP_Text _scoreLabel;
        [SerializeField] private string _clearText = "CLEAR!";
        [SerializeField] private string _failText = "GAME OVER";
        [SerializeField] private string _scoreFormat = "SCORE {0}";

        private void Start()
        {
            if (_resultLabel != null)
            {
                _resultLabel.text = GameSession.IsCleared ? _clearText : _failText;
            }

            if (_scoreLabel != null)
            {
                _scoreLabel.text = string.Format(_scoreFormat, GameSession.Score);
            }
        }
    }
}
