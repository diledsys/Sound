using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class SoundToggle : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _audioClip;
    [SerializeField] private bool _loop = true;

    private Toggle _toggle;

    private void Awake()
    {
        _toggle = GetComponent<Toggle>();

        _audioSource.clip = _audioClip;
        _audioSource.loop = _loop;
        _audioSource.playOnAwake = false;
        _audioSource.mute = false;
    }

    private void OnEnable()
    {
        _toggle.onValueChanged.AddListener(HandleToggleValueChanged);
        UpdatePlayback(_toggle.isOn);
    }

    private void OnDisable()
    {
        _toggle.onValueChanged.RemoveListener(HandleToggleValueChanged);
    }

    private void HandleToggleValueChanged(bool isEnabled)
    {
        UpdatePlayback(isEnabled);
    }

    private void UpdatePlayback(bool shouldPlay)
    {
        if (shouldPlay)
            StartPlayback();
        else
            StopPlayback();
    }

    private void StartPlayback()
    {
        if (_audioSource.isPlaying)
            return;

        _audioSource.Play();
    }

    private void StopPlayback()
    {
        _audioSource.Stop();
    }
}