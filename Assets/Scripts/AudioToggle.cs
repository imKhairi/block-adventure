using UnityEngine;
using UnityEngine.Audio;
using EditorAttributes;
using UnityEngine.UI;

public class AudioToggle : MonoBehaviour
{
    [SerializeField, Required] private AudioMixer _audioMixer;
    [SerializeField, Required] private Button _button;
    [SerializeField, Required] private Image _buttonImage;
    [SerializeField] private string _audioPropertyName = "MusicVolume";

    private const float UnmutedVolume = 0f;
    private const float MutedVolume = -80f;

    private bool _isMuted;

    private void Reset()
    {
        _button = GetComponent<Button>();
        _buttonImage = GetComponent<Image>();
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnButtonClicked);
    }

    private void SetMuted(bool isMuted)
    {
        _isMuted = isMuted;
        float volume = isMuted ? MutedVolume : UnmutedVolume;
        _audioMixer.SetFloat(_audioPropertyName, volume);

        var color = _buttonImage.color;
        color.a = isMuted ? 0.5f : 1f;
        _buttonImage.color = color;
    }

    private void OnButtonClicked()
    {
        SetMuted(!_isMuted);
    }
}
