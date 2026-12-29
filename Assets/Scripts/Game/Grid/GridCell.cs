using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using EditorAttributes;

public class GridCell : MonoBehaviour
{
    [SerializeField, Required] private RectTransform _rectTransform;
    [SerializeField, Required] private Image _normalImage;
    [SerializeField, Required] private Image _hoverImage;
    [SerializeField, Required] private Image _activeImage;
    [SerializeField] private List<Sprite> _normalSprites = new();

    public RectTransform RectTransform => _rectTransform;
    public bool Selected => _selected;
    public int CellIndex => _cellIndex;
    public bool CellOccupied => _cellOccupied;

    private bool _selected;
    private int _cellIndex;
    private bool _cellOccupied;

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
        _hoverImage.gameObject.SetActive(true);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        _hoverImage.gameObject.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        _hoverImage.gameObject.SetActive(false);
    }

    public void SetImage(bool setFirstImage)
    {
        _normalImage.sprite = setFirstImage
            ? _normalSprites[1]
            : _normalSprites[0];
    }
}
