# Jam Template

短期ゲームジャム用のUnityテンプレート（個人用）。
Title → Game → Result の流れ、フェード付きシーン移動、BGM/SE、制限時間、ポーズ、スコアの受け渡しが最初から動く。

---

## テンプレート自体を作るとき（最初の1回だけ）

1. Unity Hub で **Universal 3D** の空プロジェクトを作り、このファイル一式を入れる
2. Unity で `Window > TextMeshPro > Import TMP Essential Resources` を実行
3. メニュー `Jam > Setup Template (2D)` か `(3D)` を実行
   → シーン3つ・Systemsプレハブ・フォルダ・Build Settings が自動でできる
4. Titleシーンから再生して、START → 時間切れ → RESULT → RETRY まで動くか確かめる
5. Sourcetree でコミットして GitHub に push
6. GitHub のリポジトリの **Settings > General > 「Template repository」にチェック**

## ジャムごとに使うとき

1. GitHub のテンプレートリポジトリで **Use this template > Create a new repository**
2. Sourcetree で新しいリポジトリをクローン
3. Unity Hub の **Add** でクローンしたフォルダを開く（Unityのバージョンはテンプレと同じにする）
4. 下の「ジャム開始時チェック」をやる


---

## フォルダ

```
Assets/_Project/
  Scenes/      Title / Game / Result
  Scripts/
    Core/      GameManager, SceneLoader, CountdownTimer, PauseInput, GameSession ...
    Audio/     AudioManager, BgmPlayer
    UI/        SceneButtons, ScoreView, ResultView
    Editor/    JamTemplateSetup（テンプレを作るときだけ使う）
  Prefabs/
  Art/
  Audio/       BGM / SE
  UI/
  Resources/   Systems.prefab（起動時に自動で作られる。消さない）
```

ゲームに使うものはすべて `Assets/_Project/` の中に置く。

## よく使う呼び出し

```cs
// スコアを足す
GameSession.AddScore(10);

// ゲームを終える（true = クリア、false = ゲームオーバー）
GameManager.Instance.Finish(false);

// 今プレイ中か（ポーズ中や終了後は動かさない）
if (!GameManager.Instance.IsPlaying) return;

// SEを鳴らす
AudioManager.Instance.PlaySe(_jumpSe);

// 制限時間を増やす・減らす
_timer.AddTime(5f);
```

- シーンのBGMは、各シーンの `BgmPlayer` にAudioClipを入れるだけ
- 開始前に「3, 2, 1」を入れたいときは、GameManager の **Is Auto Start** を切り、演出の最後で `GameManager.Instance.StartGame()` を呼ぶ