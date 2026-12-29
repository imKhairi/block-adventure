using UnityEngine;
using UnityEngine.UI;
using EditorAttributes;
using UnityEngine.EventSystems;

public class PlaySFXOnClick : MonoBehaviour, IPointerClickHandler
{
    [SerializeField, Required] private Button _button;
    [SerializeField, Required] private AudioSource _audioSource;
    [SerializeField] private bool _requiresButtonInteractable = true;

    private void Reset()
    {
        _button = GetComponent<Button>();
        _audioSource = GetComponentInChildren<AudioSource>();
    }

    // private void OnEnable()
    // {
    //     _button.onClick.AddListener(OnButtonClicked);
    // }

    // private void OnDisable()
    // {
    //     _button.onClick.RemoveListener(OnButtonClicked);
    // }

    private void PlaySFX()
    {
        if (_requiresButtonInteractable && !_button.interactable)
            return;

        _audioSource.Play();
    }

    // private void OnButtonClicked()
    // {
    //     PlaySFX();
    // }

    public void OnPointerClick(PointerEventData eventData)
    {
        PlaySFX();
    }
}
