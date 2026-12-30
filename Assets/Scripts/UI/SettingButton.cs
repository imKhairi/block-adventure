using UnityEngine;
using UnityEngine.UI;
using EditorAttributes;
using DG.Tweening;

public class SettingButton : MonoBehaviour
{
    [SerializeField, Required] private Button _toggleSettingButton;
    [SerializeField, Required] private RectTransform _settingsPanel;

    private bool _isOpen;
    private float _settingsPanelDefaultScaleX;
    private Sequence _openSequence;

    private void Awake()
    {
        _settingsPanelDefaultScaleX = _settingsPanel.localScale.x;
        _settingsPanel.localScale = new Vector3(0f, _settingsPanel.localScale.y, _settingsPanel.localScale.z);

        if (Application.platform == RuntimePlatform.Android)
        {
            Application.targetFrameRate = 60;
        }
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
        
        var targetScaleX = isOpen ? _settingsPanelDefaultScaleX : 0f;
        var targetButtonRot = isOpen ? 360 : 0;

        _openSequence?.Kill();
        _openSequence = DOTween.Sequence()
            .Append(_settingsPanel.DOScaleX(targetScaleX, 0.3f))
            .Join(_toggleSettingButton.transform.DOLocalRotate(new(0, 0, targetButtonRot), 0.3f, RotateMode.FastBeyond360))
            .SetLink(_settingsPanel.gameObject);

        _isOpen = isOpen;
    }

    private void OnSettingButtonClicked()
    {
        SetOpen(!_isOpen);
    }
}
