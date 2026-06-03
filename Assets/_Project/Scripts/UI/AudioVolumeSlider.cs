using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class AudioVolumeSlider : MonoBehaviour
{
    private const float MinLinearVolume = 0.0001f;
    private const float MaxLinearVolume = 1f;
    private const float DecibelMultiplier = 20f;

    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private string _parameterName = AudioMixerParameter.MasterVolume;

    private Slider _slider;

    private void Awake()
    {
        _slider = GetComponent<Slider>();

        _slider.minValue = MinLinearVolume;
        _slider.maxValue = MaxLinearVolume;
        _slider.wholeNumbers = false;

        if (_slider.value < MinLinearVolume)
            _slider.value = MaxLinearVolume;
    }

    private void OnEnable()
    {
        _slider.onValueChanged.AddListener(SetVolume);
        SetVolume(_slider.value);
    }

    private void OnDisable()
    {
        _slider.onValueChanged.RemoveListener(SetVolume);
    }

    private void SetVolume(float level)
    {
        if (AudioListener.pause)
            return;

        level = Mathf.Clamp(level, MinLinearVolume, MaxLinearVolume);

        float volumeDb = Mathf.Log10(level) * DecibelMultiplier;

        _audioMixer.SetFloat(_parameterName, volumeDb);
    }
}