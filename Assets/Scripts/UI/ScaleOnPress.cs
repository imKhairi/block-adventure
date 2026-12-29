using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using EditorAttributes;

public class ScaleOnPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField, Required] private RectTransform _target;
    [SerializeField] private float _scaleMultiplier = 0.9f;
    
    private Tween _scaleTween;
    private Vector3 _defaultScale;

    private void Reset()
    {
        _target = GetComponent<RectTransform>();
    }

    private void Awake()
    {
        if (_target)
            _defaultScale = _target.localScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_target == null)
            return;

        _scaleTween?.Kill();
        _scaleTween = _target.DOScale(_defaultScale * _scaleMultiplier, 0.2f)
            .SetEase(Ease.OutBack)
            .SetLink(_target.gameObject);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (_target == null)
            return;

        _scaleTween?.Kill();
        _scaleTween = _target.DOScale(_defaultScale, 0.2f)
            .SetEase(Ease.OutBack)
            .SetLink(_target.gameObject);
    }
}
