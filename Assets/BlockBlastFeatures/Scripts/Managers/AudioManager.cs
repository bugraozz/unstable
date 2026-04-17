using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioEventChannel _sfxEventChannel;
    [SerializeField] private AudioSource _audioSource;

    private bool _isMuted = false;
    private const string MuteKey = "AudioMuted";

    private void Awake()
    {
        if (_audioSource == null)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // Yükle
        _isMuted = PlayerPrefs.GetInt(MuteKey, 0) == 1;
        if (_audioSource != null) _audioSource.mute = _isMuted;
    }

    public void ToggleMute()
    {
        _isMuted = !_isMuted;
        if (_audioSource != null) _audioSource.mute = _isMuted;
        PlayerPrefs.SetInt(MuteKey, _isMuted ? 1 : 0);
        PlayerPrefs.Save();
    }

    public bool IsMuted() => _isMuted;

    private void OnEnable()
    {
        if (_sfxEventChannel != null)
        {
            _sfxEventChannel.OnAudioRequested += PlayAudio;
        }
    }

    private void OnDisable()
    {
        if (_sfxEventChannel != null)
        {
            _sfxEventChannel.OnAudioRequested -= PlayAudio;
        }
    }

    private void PlayAudio(AudioClip clip)
    {
        if (clip != null && _audioSource != null)
        {
            _audioSource.PlayOneShot(clip);
        }
        else
        {
           if (clip == null) Debug.LogWarning("AudioManager: Requested clip is null.");
        }
    }
}
