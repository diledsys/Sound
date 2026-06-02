using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioMenuController : MonoBehaviour
{
    private const float MinVolumeLevel = 0.0001f;
    private const float MutedVolumeDb = -80f;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer _audioMixer;

    [Header("Sound Sources")]
    [SerializeField] private AudioSource _sound1Source;
    [SerializeField] private AudioSource _sound2Source;
    [SerializeField] private AudioSource _sound3Source;

    [Header("Clips")]
    [SerializeField] private AudioClip _buttonSound1;
    [SerializeField] private AudioClip _buttonSound2;
    [SerializeField] private AudioClip _buttonSound3;

    [Header("Sliders")]
    [SerializeField] private Slider _masterSlider;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _sfxSlider;

    [Header("Toggles")]
    [SerializeField] private Toggle _sound1Toggle;
    [SerializeField] private Toggle _sound2Toggle;
    [SerializeField] private Toggle _sound3Toggle;
    [SerializeField] private Toggle _muteToggle;

    private float _lastMasterVolume = 1f;

    private void Start()
    {
        InitSlider(_masterSlider);
        InitSlider(_musicSlider);
        InitSlider(_sfxSlider);

        _masterSlider.onValueChanged.AddListener(SetMasterVolume);
        _musicSlider.onValueChanged.AddListener(SetMusicVolume);
        _sfxSlider.onValueChanged.AddListener(SetSfxVolume);

        _sound1Toggle.onValueChanged.AddListener(SetSound1);
        _sound2Toggle.onValueChanged.AddListener(SetSound2);
        _sound3Toggle.onValueChanged.AddListener(SetSound3);
        _muteToggle.onValueChanged.AddListener(SetMute);

        InitSource(_sound1Source, _buttonSound1);
        InitSource(_sound2Source, _buttonSound2);
        InitSource(_sound3Source, _buttonSound3);

        SetMasterVolume(_masterSlider.value);
        SetMusicVolume(_musicSlider.value);
        SetSfxVolume(_sfxSlider.value);
    }

    public void SetSound1(bool isOn)
    {
        SetSound(_sound1Source, isOn);
    }

    public void SetSound2(bool isOn)
    {
        SetSound(_sound2Source, isOn);
    }

    public void SetSound3(bool isOn)
    {
        SetSound(_sound3Source, isOn);
    }

    public void SetMute(bool isMuted)
    {
        if (isMuted)
        {
            _audioMixer.SetFloat("MasterVolume", MutedVolumeDb);
        }
        else
        {
            SetMasterVolume(_lastMasterVolume);
        }
    }

    public void SetMasterVolume(float level)
    {
        _lastMasterVolume = level;
        SetMixerVolume("MasterVolume", level);
    }

    public void SetMusicVolume(float level)
    {
        SetMixerVolume("MusicVolume", level);
    }

    public void SetSfxVolume(float level)
    {
        SetMixerVolume("SFXVolume", level);
    }

    private void SetSound(AudioSource source, bool isOn)
    {
        if (isOn)
        {
            if (source.isPlaying == false)
                source.Play();
        }
        else
        {
            source.Stop();
        }
    }

    private void InitSource(AudioSource source, AudioClip clip)
    {
        source.clip = clip;
        source.loop = true;
        source.playOnAwake = false;
        source.mute = false;
    }

    private void InitSlider(Slider slider)
    {
        slider.minValue = MinVolumeLevel;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;

        if (slider.value < MinVolumeLevel)
            slider.value = 1f;
    }

    private void SetMixerVolume(string parameterName, float level)
    {
        level = Mathf.Clamp(level, MinVolumeLevel, 1f);

        float volumeDb = Mathf.Log10(level) * 20f;

        bool result = _audioMixer.SetFloat(parameterName, volumeDb);
    }
}