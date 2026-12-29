using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Bonus : MonoBehaviour
{
    [SerializeField] private Config.SquareColor _color;
    [SerializeField] private Image[] _staggeredImages;

    public Config.SquareColor Color => _color;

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
                foreach (var image in _staggeredImages)
                    image.gameObject.SetActive(false);
            })
            .SetLink(gameObject);
        
        foreach (var image in _staggeredImages)
        {
            _showSequence.AppendCallback(() => image.gameObject.SetActive(true));
            _showSequence.Append(image.transform.DOPunchScale(Vector3.one * .25f, .15f));
        }

        _showSequence.AppendInterval(.5f)
            .Append(transform.DOScale(_originalScale * .5f, .15f).SetEase(Ease.InBack))
            .OnComplete(() => gameObject.SetActive(false));
    }
}
