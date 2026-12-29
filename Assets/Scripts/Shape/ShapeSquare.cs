using UnityEngine;
using UnityEngine.UI;
using EditorAttributes;

public class ShapeSquare : MonoBehaviour
{
    [SerializeField, Required] private RectTransform _rectTransform;
    [SerializeField, Required] private Collider2D _collider;
    [SerializeField, Required] private Image _occupiedImage;

    public RectTransform RectTransform => _rectTransform;

    private void Reset()
    {
        _collider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        _occupiedImage.gameObject.SetActive(false);
    }

    public void ActivateSquare()
    {
        _collider.enabled = true;
        gameObject.SetActive(true);
    }

    public void DeactivateSquare()
    {
        _collider.enabled = false;
        gameObject.SetActive(false);
    }

    public void SetOccupied(bool occupied)
    {
        _occupiedImage.gameObject.SetActive(occupied);
    }
}
