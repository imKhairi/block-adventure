using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using EditorAttributes;

public class GridCell : MonoBehaviour
{
    [SerializeField, Required] private RectTransform _rectTransform;
    [SerializeField, Required] private Image _normalImage;
    [SerializeField] private List<Sprite> _normalSprites = new();

    public RectTransform RectTransform => _rectTransform;

    private void Reset()
    {
        _rectTransform = GetComponent<RectTransform>();
        _normalImage = GetComponentInChildren<Image>();
    }

    public void SetImage(bool setFirstImage)
    {
        _normalImage.sprite = setFirstImage
            ? _normalSprites[1]
            : _normalSprites[0];
    }
}
