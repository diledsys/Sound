using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class AudioVolumeSlider : MonoBehaviour
{
    private const float MinLinearVolume = 0.0001f;
    private const float MaxLinearVolume = 1f;
    private const float LinearToDecibelMultiplier = 20f;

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

    private void Start()
    {
        ApplyCurrentSliderValue();
    }

    private void OnEnable()
    {
        _slider.onValueChanged.AddListener(HandleSliderValueChanged);
    }

    private void OnDisable()
    {
        _slider.onValueChanged.RemoveListener(HandleSliderValueChanged);
    }

    private void HandleSliderValueChanged(float level)
    {
        if (AudioListener.pause)
            return;

        ApplyVolume(level);
    }

    private void ApplyCurrentSliderValue()
    {
        ApplyVolume(_slider.value);
    }

    private void ApplyVolume(float level)
    {
        float clampedLevel = Mathf.Clamp(level, MinLinearVolume, MaxLinearVolume);
        float volumeInDecibels = Mathf.Log10(clampedLevel) * LinearToDecibelMultiplier;

        bool isApplied = _audioMixer.SetFloat(_parameterName, volumeInDecibels);

        if (isApplied == false)
            Debug.LogError($"Audio mixer parameter not found: {_parameterName}", this);
    }
}