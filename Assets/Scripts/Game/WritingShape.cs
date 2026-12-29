using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using EditorAttributes;

public class WritingShape : MonoBehaviour
{
    [SerializeField, Required] private Image _image;
    [SerializeField] private float _rotShakeDuration = .8f;
    [SerializeField] private float _rotShakeStrength = 90f;
    [SerializeField] private int _rotShakeVibrato = 10;

    private Sequence _showSequence;
    private Vector3 _originalScale;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    public void ShowTemporary()
    {
        _showSequence?.Kill(true);
        _showSequence = DOTween.Sequence()
            .AppendCallback(() =>
            {
                gameObject.SetActive(true);
                transform.localScale = _originalScale;
            })
            .Append(transform.DOPunchScale(Vector2.one * .2f, .2f))
            .Join(transform.DOShakeRotation(_rotShakeDuration, _rotShakeStrength, _rotShakeVibrato))
            .Append(transform.DOScale(_originalScale * .5f, .15f).SetEase(Ease.InBack))
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
            })
            .SetLink(gameObject);
    }
}
