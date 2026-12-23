using System.IO;
using JamTemplate.Audio;
using JamTemplate.Core;
using JamTemplate.UI;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace JamTemplate.EditorTools
{
    /// <summary>
    /// テンプレートを作るときに1回だけ実行するセットアップ（メニュー：Jam > Setup Template）。
    /// シーンやプレハブを手で組むと参照の付け忘れが起きやすいので、コードでまとめて作る。
    /// </summary>
    public static class JamTemplateSetup
    {
        private const string DialogTitle = "Jam Setup";
        private const string RootFolder = "Assets/_Project";
        private const string ScenesFolder = RootFolder + "/Scenes";
        private const string SystemsPrefabPath = RootFolder + "/Resources/Systems.prefab";
        private const string TmpSettingsName = "TMP Settings";
        private const string MainCameraTag = "MainCamera";

        private const float ReferenceWidth = 1920f;
        private const float ReferenceHeight = 1080f;
        private const float CanvasMatch = 0.5f;
        private const int FadeSortingOrder = 999;
        private const float TransparentAlpha = 0f;

        private const float TextWidth = 900f;
        private const float TextHeightRate = 1.5f;
        private const float TitleFontSize = 120f;
        private const float BodyFontSize = 64f;
        private const float ButtonFontSize = 48f;
        private const float ButtonWidth = 400f;
        private const float ButtonHeight = 90f;

        private static readonly string[] ProjectFolders =
        {
            "Scenes", "Scripts", "Prefabs", "Art", "Audio/BGM", "Audio/SE", "UI", "Resources"
        };

        private static readonly Vector3 Camera2DPosition = new Vector3(0f, 0f, -10f);
        private static readonly Vector3 Camera3DPosition = new Vector3(0f, 1f, -10f);
        private static readonly Vector3 LightRotation = new Vector3(50f, -30f, 0f);

        private static readonly Vector2 TitlePosition = new Vector2(0f, 200f);
        private static readonly Vector2 SubPosition = new Vector2(0f, 40f);
        private static readonly Vector2 FirstButtonPosition = new Vector2(0f, -150f);
        private static readonly Vector2 SecondButtonPosition = new Vector2(0f, -270f);
        private static readonly Vector2 TopLeftPosition = new Vector2(-500f, 460f);
        private static readonly Vector2 TopRightPosition = new Vector2(500f, 460f);

        private static readonly Color BackgroundColor = new Color(0.15f, 0.15f, 0.2f);
        private static readonly Color ButtonColor = Color.white;
        private static readonly Color ButtonTextColor = new Color(0.1f, 0.1f, 0.1f);
        private static readonly Color PausePanelColor = new Color(0f, 0f, 0f, 0.6f);

        [MenuItem("Jam/Setup Template (2D)")]
        private static void Setup2D()
        {
            Setup(true);
        }

        [MenuItem("Jam/Setup Template (3D)")]
        private static void Setup3D()
        {
            Setup(false);
        }

        private static void Setup(bool is2D)
        {
            if (Resources.Load<TMP_Settings>(TmpSettingsName) == null)
            {
                EditorUtility.DisplayDialog(DialogTitle,
                    "TextMeshProの必須リソースが入っていません。\n" +
                    "Window > TextMeshPro > Import TMP Essential Resources を実行してから、もう一度実行してください。",
                    "OK");
                return;
            }

            string titleScenePath = GetScenePath(SceneNames.Title);
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(titleScenePath) != null)
            {
                bool canOverwrite = EditorUtility.DisplayDialog(DialogTitle,
                    "シーンがすでにあります。作り直して上書きしますか？", "上書きする", "やめる");
                if (!canOverwrite) return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            CreateFolders();
            CreateSystemsPrefab();
            string titlePath = CreateTitleScene(is2D);
            string gamePath = CreateGameScene(is2D);
            string resultPath = CreateResultScene(is2D);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(titlePath, true),
                new EditorBuildSettingsScene(gamePath, true),
                new EditorBuildSettingsScene(resultPath, true)
            };

            EditorSceneManager.OpenScene(titlePath);
            EditorUtility.DisplayDialog(DialogTitle, "セットアップが終わりました。Titleシーンから再生できます。", "OK");
        }

        private static void CreateFolders()
        {
            foreach (string folder in ProjectFolders)
            {
                string path = RootFolder + "/" + folder;
                if (AssetDatabase.IsValidFolder(path)) continue;

                Directory.CreateDirectory(path);
            }

            AssetDatabase.Refresh();
        }

        private static void CreateSystemsPrefab()
        {
            var root = new GameObject("Systems");
            var sceneLoader = root.AddComponent<SceneLoader>();
            var audioManager = root.AddComponent<AudioManager>();

            var bgmSource = CreateChild("BgmSource", root.transform).AddComponent<AudioSource>();
            bgmSource.playOnAwake = false;
            bgmSource.loop = true;

            var seSource = CreateChild("SeSource", root.transform).AddComponent<AudioSource>();
            seSource.playOnAwake = false;

            GameObject fadeCanvasObject = CreateChild("FadeCanvas", root.transform);
            var fadeCanvas = fadeCanvasObject.AddComponent<Canvas>();
            fadeCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            fadeCanvas.sortingOrder = FadeSortingOrder;
            fadeCanvasObject.AddComponent<GraphicRaycaster>();

            var fadeGroup = fadeCanvasObject.AddComponent<CanvasGroup>();
            fadeGroup.alpha = TransparentAlpha;
            fadeGroup.blocksRaycasts = false;

            var fadeImage = CreateChild("FadeImage", fadeCanvasObject.transform).AddComponent<Image>();
            fadeImage.color = Color.black;
            Stretch(fadeImage.rectTransform);

            SetReference(sceneLoader, "_fadeGroup", fadeGroup);
            SetReference(audioManager, "_bgmSource", bgmSource);
            SetReference(audioManager, "_seSource", seSource);

            PrefabUtility.SaveAsPrefabAsset(root, SystemsPrefabPath);
            Object.DestroyImmediate(root);
        }

        private static string CreateTitleScene(bool is2D)
        {
            RectTransform canvas = CreateBaseScene(is2D);
            var sceneButtons = new GameObject("SceneButtons").AddComponent<SceneButtons>();
            new GameObject("BgmPlayer").AddComponent<BgmPlayer>();

            CreateText(canvas, "TitleLabel", "GAME TITLE", TitleFontSize, TitlePosition);
            CreateButton(canvas, "StartButton", "START", FirstButtonPosition, sceneButtons.GoToGame);
            CreateButton(canvas, "QuitButton", "QUIT", SecondButtonPosition, sceneButtons.QuitGame);

            return SaveScene(SceneNames.Title);
        }

        private static string CreateGameScene(bool is2D)
        {
            RectTransform canvas = CreateBaseScene(is2D);
            new GameObject("BgmPlayer").AddComponent<BgmPlayer>();

            var systemsObject = new GameObject("GameSystems");
            var gameManager = systemsObject.AddComponent<GameManager>();
            var timer = systemsObject.AddComponent<CountdownTimer>();
            var pauseInput = systemsObject.AddComponent<PauseInput>();
            var sceneButtons = systemsObject.AddComponent<SceneButtons>();

            TextMeshProUGUI scoreLabel = CreateText(canvas, "ScoreLabel", "SCORE 0", BodyFontSize, TopLeftPosition);
            var scoreView = scoreLabel.gameObject.AddComponent<ScoreView>();
            TextMeshProUGUI timerLabel = CreateText(canvas, "TimerLabel", "60", BodyFontSize, TopRightPosition);

            var pausePanel = CreateChild("PausePanel", canvas).AddComponent<Image>();
            pausePanel.color = PausePanelColor;
            Stretch(pausePanel.rectTransform);
            CreateText(pausePanel.transform, "PauseLabel", "PAUSE", TitleFontSize, TitlePosition);
            CreateButton(pausePanel.transform, "ResumeButton", "RESUME", FirstButtonPosition, gameManager.Resume);
            CreateButton(pausePanel.transform, "TitleButton", "TITLE", SecondButtonPosition, sceneButtons.GoToTitle);
            pausePanel.gameObject.SetActive(false);

            SetReference(scoreView, "_label", scoreLabel);
            SetReference(timer, "_label", timerLabel);
            SetReference(gameManager, "_timer", timer);
            SetReference(pauseInput, "_gameManager", gameManager);
            SetReference(pauseInput, "_pausePanel", pausePanel.gameObject);

            return SaveScene(SceneNames.Game);
        }

        private static string CreateResultScene(bool is2D)
        {
            RectTransform canvas = CreateBaseScene(is2D);
            new GameObject("BgmPlayer").AddComponent<BgmPlayer>();

            var resultObject = new GameObject("Result");
            var resultView = resultObject.AddComponent<ResultView>();
            var sceneButtons = resultObject.AddComponent<SceneButtons>();

            TextMeshProUGUI resultLabel = CreateText(canvas, "ResultLabel", "RESULT", TitleFontSize, TitlePosition);
            TextMeshProUGUI scoreLabel = CreateText(canvas, "ScoreLabel", "SCORE 0", BodyFontSize, SubPosition);
            CreateButton(canvas, "RetryButton", "RETRY", FirstButtonPosition, sceneButtons.GoToGame);
            CreateButton(canvas, "TitleButton", "TITLE", SecondButtonPosition, sceneButtons.GoToTitle);

            SetReference(resultView, "_resultLabel", resultLabel);
            SetReference(resultView, "_scoreLabel", scoreLabel);

            return SaveScene(SceneNames.Result);
        }

        private static RectTransform CreateBaseScene(bool is2D)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(is2D);
            if (!is2D)
            {
                CreateLight();
            }

            CreateEventSystem();
            return CreateCanvas();
        }

        private static void CreateCamera(bool is2D)
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = MainCameraTag;
            cameraObject.transform.position = is2D ? Camera2DPosition : Camera3DPosition;

            var cam = cameraObject.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = BackgroundColor;
            cam.orthographic = is2D;
            cameraObject.AddComponent<AudioListener>();
        }

        private static void CreateLight()
        {
            var lightObject = new GameObject("Directional Light");
            lightObject.transform.rotation = Quaternion.Euler(LightRotation);

            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
        }

        private static void CreateEventSystem()
        {
            var eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            eventSystemObject.AddComponent<InputSystemUIInputModule>();
#else
            eventSystemObject.AddComponent<StandaloneInputModule>();
#endif
        }

        private static RectTransform CreateCanvas()
        {
            var canvasObject = new GameObject("Canvas");
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
            scaler.matchWidthOrHeight = CanvasMatch;

            canvasObject.AddComponent<GraphicRaycaster>();
            return (RectTransform)canvasObject.transform;
        }

        private static TextMeshProUGUI CreateText(Transform parent, string name, string text, float fontSize, Vector2 position)
        {
            var label = CreateChild(name, parent).AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = fontSize;
            label.alignment = TextAlignmentOptions.Center;
            label.rectTransform.sizeDelta = new Vector2(TextWidth, fontSize * TextHeightRate);
            label.rectTransform.anchoredPosition = position;
            return label;
        }

        private static void CreateButton(Transform parent, string name, string text, Vector2 position, UnityAction onClick)
        {
            GameObject buttonObject = CreateChild(name, parent);
            var image = buttonObject.AddComponent<Image>();
            image.color = ButtonColor;
            image.rectTransform.sizeDelta = new Vector2(ButtonWidth, ButtonHeight);
            image.rectTransform.anchoredPosition = position;

            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;
            UnityEventTools.AddPersistentListener(button.onClick, onClick);

            TextMeshProUGUI label = CreateText(buttonObject.transform, "Label", text, ButtonFontSize, Vector2.zero);
            label.color = ButtonTextColor;
            Stretch(label.rectTransform);
        }

        private static GameObject CreateChild(string name, Transform parent)
        {
            var child = new GameObject(name);
            child.transform.SetParent(parent, false);
            return child;
        }

        private static void Stretch(RectTransform rectTransform)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }

        private static void SetReference(Object target, string fieldName, Object value)
        {
            var serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(fieldName);
            if (property == null)
            {
                Debug.LogError($"{target.GetType().Name} に {fieldName} が見つかりません。変数名を変えた場合はセットアップ側も直してください。");
                return;
            }

            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static string GetScenePath(string sceneName)
        {
            return ScenesFolder + "/" + sceneName + ".unity";
        }

        private static string SaveScene(string sceneName)
        {
            string path = GetScenePath(sceneName);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), path);
            return path;
        }
    }
}
