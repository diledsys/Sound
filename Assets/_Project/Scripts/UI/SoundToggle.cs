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
        _toggle.onValueChanged.AddListener(SetSound);
        SetSound(_toggle.isOn);
    }

    private void OnDisable()
    {
        _toggle.onValueChanged.RemoveListener(SetSound);
    }

    private void SetSound(bool isOn)
    {
        if (isOn)
        {
            if (_audioSource.isPlaying == false)
                _audioSource.Play();
        }
        else
        {
            _audioSource.Stop();
        }
    }
}