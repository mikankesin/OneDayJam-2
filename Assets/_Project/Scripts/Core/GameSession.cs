using System;

namespace JamTemplate.Core
{
    /// <summary>
    /// 1回のプレイの結果（スコア・クリアしたか）を持つ。
    /// GameシーンからResultシーンへ値を渡すため、シーンをまたいで残るstaticにしている。
    /// </summary>
    public static class GameSession
    {
        public static event Action<int> OnScoreChanged;

        public static int Score { get; private set; }
        public static bool IsCleared { get; private set; }

        /// <summary>
        /// プレイ開始時に結果を空にする。
        /// 表示側が古いスコアのまま残らないよう、リセット時にも通知を出す。
        /// </summary>
        public static void Reset()
        {
            Score = 0;
            IsCleared = false;
            OnScoreChanged?.Invoke(Score);
        }

        /// <summary>
        /// スコアを足す。どこからでも呼べるようにstaticにしている（例：GameSession.AddScore(10)）。
        /// </summary>
        public static void AddScore(int amount)
        {
            Score += amount;
            OnScoreChanged?.Invoke(Score);
        }

        /// <summary>
        /// クリアしたかどうかを記録する。Resultシーンの表示の切り替えに使う。
        /// </summary>
        public static void SetResult(bool isCleared)
        {
            IsCleared = isCleared;
        }
    }
}
