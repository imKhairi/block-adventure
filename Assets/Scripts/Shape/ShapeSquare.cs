using UnityEngine;
using UnityEngine.UI;

public class ShapeSquare : MonoBehaviour
{
    [SerializeField] private Image _occupiedImage;

    private void Start()
    {
        _occupiedImage.gameObject.SetActive(false);
    }
}
