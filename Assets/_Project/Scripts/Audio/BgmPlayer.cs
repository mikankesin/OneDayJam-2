using UnityEngine;

namespace JamTemplate.Audio
{
    /// <summary>
    /// シーンに置いておくと、そのシーンが始まったときにBGMを流す。
    /// シーンごとのBGMをインスペクターだけで決められるようにするため。
    /// </summary>
    public class BgmPlayer : MonoBehaviour
    {
        [SerializeField] private AudioClip _bgm;

        private void Start()
        {
            if (AudioManager.Instance == null) return;

            AudioManager.Instance.PlayBgm(_bgm);
        }
    }
}
