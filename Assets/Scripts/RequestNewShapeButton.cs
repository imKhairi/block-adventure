using UnityEngine;
using UnityEngine.UI;
using TMPro;
using EditorAttributes;

public class RequestNewShapeButton : MonoBehaviour
{
    [SerializeField, Required] private Button _button;
    [SerializeField, Required] private TMP_Text _numberLabel;
    [SerializeField] private int _numberOfRequests = 3;

    public int CurrentNumberOfRequests => _currentNumberOfRequests;

    private int _currentNumberOfRequests;
    private bool _isLocked;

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
        _currentNumberOfRequests = _numberOfRequests;
        UpdateNumberLabel();
        Unlock();
    }

    private void Lock()
    {
        _isLocked = true;
        _button.interactable = false;
    }

    private void Unlock()
    {
        _isLocked = false;
        _button.interactable = true;
    }

    private void UpdateNumberLabel()
    {
        _numberLabel.text = _currentNumberOfRequests.ToString();
    }

    private void OnButtonClicked()
    {
        if (!_isLocked)
        {
            _currentNumberOfRequests--;
            GameEvents.RequestNewShapes?.Invoke();
            GameEvents.CheckIfPlayerLost?.Invoke();

            if (_currentNumberOfRequests <= 0)
            {
                Lock();
            }

            UpdateNumberLabel();
        }
    }
}
