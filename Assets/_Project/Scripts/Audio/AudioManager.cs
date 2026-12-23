using UnityEngine;

namespace JamTemplate.Audio
{
    /// <summary>
    /// BGMとSEを鳴らす。Systemsプレハブに付いていて、シーンをまたいでBGMが途切れない。
    /// 音を鳴らしたいスクリプトから、専用スクリプトを作らずに直接呼ぶ想定
    /// （例：AudioManager.Instance.PlaySe(_jumpSe)）。
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private const float DefaultVolumeScale = 1f;

        [SerializeField] private AudioSource _bgmSource;
        [SerializeField] private AudioSource _seSource;

        public static AudioManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>
        /// BGMをループで流す。同じ曲が流れているときは最初から流し直さない
        /// （タイトルとリザルトで同じ曲を使ったときに途切れないようにするため）。
        /// </summary>
        public void PlayBgm(AudioClip clip)
        {
            if (clip == null) return;
            if (_bgmSource.clip == clip && _bgmSource.isPlaying) return;

            _bgmSource.clip = clip;
            _bgmSource.loop = true;
            _bgmSource.Play();
        }

        /// <summary>
        /// BGMを止める。
        /// </summary>
        public void StopBgm()
        {
            _bgmSource.Stop();
        }

        /// <summary>
        /// SEを1回鳴らす。PlayOneShotを使うので、同じSEを連続で鳴らしても前の音が切れない。
        /// </summary>
        public void PlaySe(AudioClip clip, float volumeScale = DefaultVolumeScale)
        {
            if (clip == null) return;

            _seSource.PlayOneShot(clip, volumeScale);
        }

        /// <summary>
        /// BGMの音量を変える（0〜1）。
        /// </summary>
        public void SetBgmVolume(float volume)
        {
            _bgmSource.volume = Mathf.Clamp01(volume);
        }

        /// <summary>
        /// SEの音量を変える（0〜1）。
        /// </summary>
        public void SetSeVolume(float volume)
        {
            _seSource.volume = Mathf.Clamp01(volume);
        }
    }
}
