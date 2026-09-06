using Assets.MAIN.Common.Scripts.Domain;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;

public class SoundService : Singleton<SoundService>
{
    [SerializeField] private SEClips _seClips;
    [SerializeField] private BGMClips _bgmClips;

    [SerializeField] private AudioSource _bgmAudioSourceA;
    [SerializeField] private AudioSource _bgmAudioSourceB;
    [SerializeField] private AudioSource _seAudioSource;

    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private AudioMixerSnapshot _snapshotA;
    [SerializeField] private AudioMixerSnapshot _snapshotB;

    private BGMType _currentBGMType = BGMType.None;
    private bool _isActiveSourceA = false;

    private const float THRESHOLD_VOLUME = -50f; // 音量がこの値以下の場合は無音扱いにする

    protected override void Awake()
    {
        base.Awake();      
    }

    /// <summary>
    /// 指定したSEを鳴らす
    /// </summary>
    /// <param name="type"></param>
    /// <param name="volumePercent">音量のパーセント（0〜100%）</param>
    public void PlaySE(SEType type, float volumePercent = 100f)
    {
        SEClip clip = _seClips.GetSEClip(type);
        if (clip == null) return;

        float volume = ConvertPercentToVolume(volumePercent);

        _seAudioSource.PlayOneShot(clip.Clip, volume);
    }

    /// <summary>
    /// 指定時間かけて指定したBGMをクロスフェードで鳴らす
    /// </summary>
    /// <param name="type">指定BGM</param>
    /// <param name="volumePercent">音量のパーセント（0〜100%）</param>
    /// <param name="fadeTime">指定時間</param>
    /// <returns></returns>
    public async UniTask PlayBGM(BGMType type, float volumePercent = 100f, float fadeTime = 1f)
    {
        if(type == _currentBGMType) return;

        BGMClip clip = _bgmClips.GetBGMClip(type);
        if (clip == null) return;

        float volume = ConvertPercentToVolume(volumePercent);

        _currentBGMType = type;
        AudioSource nextSource = _isActiveSourceA ? _bgmAudioSourceB : _bgmAudioSourceA;

        // 次のBGMセット
        nextSource.clip = clip.Clip;
        nextSource.volume = volume;
        nextSource.Play();

        await TransitionActiveSnapshot(fadeTime);
    }

    /// <summary>
    /// 指定時間かけて未使用のAudioSourceにTransitionさせて音を止める
    /// </summary>
    /// <param name="fadeTime">指定時間</param>
    /// <returns></returns>
    public async UniTask StopBGM(float fadeTime = 1f)
    {
        await TransitionActiveSnapshot(fadeTime);
        _currentBGMType = BGMType.None;
    }

    /// <summary>
    /// 指定時間かけてAudioSourceAとBの音量をクロスフェードさせる関数
    /// </summary>
    /// <param name="fadeTime">指定時間</param>
    /// <returns></returns>
    private async UniTask TransitionActiveSnapshot(float fadeTime)
    {
        AudioMixerSnapshot targetSnapshot = _isActiveSourceA ? _snapshotB : _snapshotA;

        //クロスフェード
        targetSnapshot.TransitionTo(fadeTime);

        // フェード待機
        await UniTask.Delay(System.TimeSpan.FromSeconds(fadeTime));

        // 前のAudioSource停止
        if (_isActiveSourceA)
        {
            _bgmAudioSourceA.Stop();
            _bgmAudioSourceA.clip = null;
        }
        else
        {
            _bgmAudioSourceB.Stop();
            _bgmAudioSourceB.clip = null;
        }

        _isActiveSourceA = !_isActiveSourceA;
    }

    /// <summary>
    /// 音量のパーセントをVolumeに変換する関数
    /// </summary>
    /// <param name="percent"></param>
    /// <returns></returns>
    private float ConvertPercentToVolume(float percent)
    {
        // 0〜100%
        percent = Mathf.Clamp(percent, 0f, 100f);
        return percent / 100f;
    }

    /// <summary>
    /// 現在の音量を取得する関数
    /// </summary>
    /// <param name="audioType">取得する音量</param>
    /// <returns>-80～20の現在の音量</returns>
    public float GetVolume(AudioType audioType)
    {
        switch (audioType)
        {
            case AudioType.MasterVolume:
                _audioMixer.GetFloat("Master", out float masterVolume);
                return masterVolume;
            case AudioType.BGMVolume:
                _audioMixer.GetFloat("BGM", out float bgmVolume);
                return bgmVolume;
            case AudioType.SEVolume:
                _audioMixer.GetFloat("SE", out float seVolume);
                return seVolume;
            default:
                Debug.LogWarning($"Invalid audio type: {audioType}");
                return 0f;
        }
    }

    /// <summary>
    /// 音量を設定する関数
    /// </summary>
    /// <param name="audioType">設定する音量</param>
    /// <param name="volume">-80～20の音量</param>
    public void SetVolume(AudioType audioType, float volume)
    {
        if(volume <= THRESHOLD_VOLUME)
        {// 音量が-50以下の場合は無音扱いにする
            volume = -80f;
        }
        volume = Mathf.Clamp(volume, -80, 20f);
        switch (audioType)
        {
            case AudioType.MasterVolume:
                _audioMixer.SetFloat("Master", volume);
                break;
            case AudioType.BGMVolume:
                _audioMixer.SetFloat("BGM", volume);
                break;
            case AudioType.SEVolume:
                _audioMixer.SetFloat("SE", volume);
                break;
            default:
                Debug.LogWarning($"Invalid audio type: {audioType}");
                break;
        }
    }
}

public enum AudioType
{
    None = 0,
    MasterVolume = 1,
    BGMVolume = 2,
    SEVolume = 3,
    Max = 4
}
