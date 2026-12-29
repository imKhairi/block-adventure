using UnityEngine;
using UnityEngine.UI;
using EditorAttributes;

public class ActiveSquareImageSelector : MonoBehaviour
{
    [SerializeField, Required] private Image _image;
    [SerializeField, Required] private SquareTextureData _squareTextureData;
    [SerializeField] private bool _updateImageOnReachedThreshold;

    private void Reset()
    {
        _image = GetComponent<Image>();
    }

    private void OnEnable()
    {
        UpdateSquareColorBasedOnCurrentPoints();

        if (_updateImageOnReachedThreshold)
            GameEvents.UpdateSquareColor += UpdateSquaresColor;
    }

    private void OnDisable()
    {
        if (_updateImageOnReachedThreshold)
            GameEvents.UpdateSquareColor -= UpdateSquaresColor;
    }

    private void UpdateSquareColorBasedOnCurrentPoints()
    {
        foreach (var squareTexture in _squareTextureData.ActiveSquareTextures)
        {
            if (_squareTextureData.CurrentColor == squareTexture.SquareColor)
            {
                _image.sprite = squareTexture.Texture;
            }
        }
    }

    private void UpdateSquaresColor(Config.SquareColor color)
    {
        foreach (var squareTexture in _squareTextureData.ActiveSquareTextures)
        {
            if (color == squareTexture.SquareColor)
            {
                _image.sprite = squareTexture.Texture;
            }
        }
    }
}
