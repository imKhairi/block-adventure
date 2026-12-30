using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using EditorAttributes;
using DG.Tweening;

public class GridCell : MonoBehaviour
{
    [SerializeField, Required] private RectTransform _rectTransform;
    [SerializeField, Required] private Image _normalImage;
    [SerializeField, Required] private Image _hoverImage;
    [SerializeField, Required] private Image _activeImage;
    [SerializeField] private ParticleSystem _fxClear;
    [SerializeField] private List<Sprite> _normalSprites = new();

    public RectTransform RectTransform => _rectTransform;
    public bool Selected { get => _selected; set => _selected = value; }
    public int CellIndex { get => _cellIndex; set => _cellIndex = value; }
    public bool CellOccupied => _cellOccupied;

    private bool _selected;
    private int _cellIndex;
    private bool _cellOccupied;
    private Config.SquareColor _currentSquareColor = Config.SquareColor.Unset;
    private Tween _scaleTween;

    private void Reset()
    {
        _rectTransform = GetComponent<RectTransform>();
        _normalImage = GetComponentInChildren<Image>();
    }

    private void Start()
    {
        _selected = false;
        _cellOccupied = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!_cellOccupied)
        {
            _selected = true;
            _hoverImage.gameObject.SetActive(true);
        }
        else if (collision.TryGetComponent(out ShapeSquare shapeSquare))
        {
            shapeSquare.SetOccupied(true);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        _selected = true;

        if (!_cellOccupied)
        {
            _hoverImage.gameObject.SetActive(true);
        }
        else if (other.TryGetComponent(out ShapeSquare shapeSquare))
        {
            shapeSquare.SetOccupied(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!_cellOccupied)
        {
            _selected = false;
            _hoverImage.gameObject.SetActive(false);
        }
        else if (collision.TryGetComponent(out ShapeSquare shapeSquare))
        {
            shapeSquare.SetOccupied(false);
        }
    }

    public Config.SquareColor GetCurrentColor()
    {
        return _currentSquareColor;
    }

    public void PlaceSquare(Config.SquareColor color)
    {
        _currentSquareColor = color;
        ActivateSquare();
    }

    public void ActivateSquare()
    {
        _hoverImage.gameObject.SetActive(false);
        _activeImage.gameObject.SetActive(true);
        _selected = true;
        _cellOccupied = true;

        _scaleTween?.Kill(true);
        _scaleTween = _activeImage.transform.DOScale(Vector3.one, 0)
            .SetLink(_activeImage.gameObject);
    }

    public void DeactivateSquare()
    {
        if (_fxClear)
        {
            // change particle color to match square color
            Color targetColor = SquareTextureData.ParticleColorBySquareColor[_currentSquareColor];
            var main = _fxClear.main;
            main.startColor = targetColor;
            _fxClear.Play();
        }

        _currentSquareColor = Config.SquareColor.Unset;
        _selected = false;
        _cellOccupied = false;

        _scaleTween?.Kill(true);
        _scaleTween = _activeImage.transform.DOScale(Vector3.one * .1f, 0.25f)
            .SetEase(Ease.InOutBack)
            .From(Vector3.one)
            .OnComplete(() => _activeImage.gameObject.SetActive(false))
            .SetLink(_activeImage.gameObject);
    }

    public void SetImage(bool setFirstImage)
    {
        _normalImage.sprite = setFirstImage
            ? _normalSprites[1]
            : _normalSprites[0];
    }
}
