using UnityEngine;

namespace JamTemplate.Core
{
    /// <summary>
    /// ゲーム起動時に、全シーン共通のSystemsプレハブ（SceneLoader・AudioManager）を1つだけ作る。
    /// どのシーンから再生しても動くようにするため、シーンには置かずに起動時に自動で作る。
    /// </summary>
    public static class SystemsBootstrapper
    {
        private const string SystemsPrefabPath = "Systems";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CreateSystems()
        {
            var prefab = Resources.Load<GameObject>(SystemsPrefabPath);
            if (prefab == null)
            {
                Debug.LogWarning("Systemsプレハブが見つかりません。メニューの Jam > Setup Template を実行してください。");
                return;
            }

            GameObject systems = Object.Instantiate(prefab);
            systems.name = prefab.name;
            Object.DontDestroyOnLoad(systems);
        }
    }
}
