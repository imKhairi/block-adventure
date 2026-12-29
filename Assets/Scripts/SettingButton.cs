using UnityEngine;
using UnityEngine.UI;
using EditorAttributes;
using DG.Tweening;

public class SettingButton : MonoBehaviour
{
    [SerializeField, Required] private Button _toggleSettingButton;
    [SerializeField, Required] private RectTransform _settingsPanel;

    private bool _isOpen;
    private float _settingsPanelDefaultWidth;
    private Sequence _openSequence;

    private void Awake()
    {
        _settingsPanelDefaultWidth = _settingsPanel.sizeDelta.x;
        _settingsPanel.sizeDelta = new Vector2(0, _settingsPanel.sizeDelta.y);
    }

    private void OnEnable()
    {
        _toggleSettingButton.onClick.AddListener(OnSettingButtonClicked);
    }

    private void OnDisable()
    {
        _toggleSettingButton.onClick.RemoveListener(OnSettingButtonClicked);
    }

    private void SetOpen(bool isOpen)
    {
        if (_isOpen == isOpen)
            return;
        
        var targetWidth = isOpen ? _settingsPanelDefaultWidth : 0;
        var targetButtonRot = isOpen ? 360 : 0;

        _openSequence?.Kill();
        _openSequence = DOTween.Sequence()
            .Append(_settingsPanel.DOSizeDelta(new Vector2(targetWidth, _settingsPanel.sizeDelta.y), 0.3f))
            .Join(_toggleSettingButton.transform.DOLocalRotate(new(0, 0, targetButtonRot), 0.3f, RotateMode.FastBeyond360))
            .SetLink(_settingsPanel.gameObject);

        _isOpen = isOpen;
    }

    private void OnSettingButtonClicked()
    {
        SetOpen(!_isOpen);
    }
}
