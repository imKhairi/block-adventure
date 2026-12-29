using UnityEngine;
using UnityEngine.Audio;
using EditorAttributes;
using UnityEngine.UI;
using System.Collections.Generic;

public class AudioToggle : MonoBehaviour
{
    [SerializeField, Required] private AudioMixer _audioMixer;
    [SerializeField, Required] private Button _button;
    [SerializeField, Required] private Image _buttonImage;
    [SerializeField] private string _audioPropertyName = "MusicVolume";

    private const float UnmutedVolume = 0f;
    private const float MutedVolume = -80f;

    private static Dictionary<string, bool> AudioMuteStates = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void OnLoad()
    {
        AudioMuteStates.Clear();
    }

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

    private void Start()
    {
        LoadFromDict();
    }

    private void LoadFromDict()
    {
        if (AudioMuteStates.TryGetValue(_audioPropertyName, out bool isMuted))
        {
            SetMuted(isMuted);
        }
        else
        {
            SetMuted(false);
        }
    }

    private void SetMuted(bool isMuted)
    {
        // _isMuted = isMuted;
        AudioMuteStates[_audioPropertyName] = isMuted;
        float volume = isMuted ? MutedVolume : UnmutedVolume;
        _audioMixer.SetFloat(_audioPropertyName, volume);

        var color = _buttonImage.color;
        color.a = isMuted ? 0.5f : 1f;
        _buttonImage.color = color;
    }

    private void OnButtonClicked()
    {
        SetMuted(!AudioMuteStates.GetValueOrDefault(_audioPropertyName, false));
    }
}
