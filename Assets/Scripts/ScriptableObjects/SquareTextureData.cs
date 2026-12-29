using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
[Serializable]
public class SquareTextureData : ScriptableObject
{
    [Serializable]
    public class TextureData
    {
        public Sprite Texture;
        public Config.SquareColor SquareColor;
    }

    [SerializeField] private int _thresholdVal = 10;
    [SerializeField] private List<TextureData> _activeSquareTextures;
    [SerializeField] private Config.SquareColor _currentColor;

    public int ThresholdVal => _thresholdVal;

    private const int StartThresholdVal = 100;

    private Config.SquareColor _nextColor;

    private void Awake()
    {
        SetStartColor();
    }

    private void OnEnable()
    {
        SetStartColor();
    }

    public int GetCurrentColorIndex()
    {
        var colorIndex = 0;

        for (int i = 0; i < _activeSquareTextures.Count; i++)
        {
            if (_activeSquareTextures[i].SquareColor == _currentColor)
            {
                colorIndex = i;
            }
        }

        return colorIndex;
    }

    public void UpdateColors(int currentScore)
    {
        _currentColor = _nextColor;
        var currentColorIndex = GetCurrentColorIndex();

        if (currentColorIndex == _activeSquareTextures.Count - 1)
            _nextColor = _activeSquareTextures[0].SquareColor;
        else
            _nextColor = _activeSquareTextures[currentColorIndex + 1].SquareColor;
        
        _thresholdVal = StartThresholdVal + currentScore;
    }

    public void SetStartColor()
    {
        _thresholdVal = StartThresholdVal;
        _currentColor = _activeSquareTextures[0].SquareColor;
        _nextColor = _activeSquareTextures[1].SquareColor;
    }
}
