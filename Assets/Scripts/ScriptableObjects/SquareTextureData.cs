using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
[Serializable]
public class SquareTextureData : ScriptableObject
{
    private static readonly Dictionary<Config.SquareColor, Color> _particleColorBySquareColor = new();

    [Serializable]
    public class TextureData
    {
        public Sprite Texture;
        public Config.SquareColor SquareColor;
        public Color ParticleColor = Color.white;
    }

    [SerializeField] private int _currentThresholdVal = 10;
    [SerializeField] private List<TextureData> _activeSquareTextures;
    [SerializeField] private Config.SquareColor _currentColor;

    public int ThresholdVal => _currentThresholdVal;
    public List<TextureData> ActiveSquareTextures => _activeSquareTextures;
    public Config.SquareColor CurrentColor => _currentColor;
    public static IReadOnlyDictionary<Config.SquareColor, Color> ParticleColorBySquareColor => _particleColorBySquareColor;

    private const int StartThresholdVal = 50;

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
        
        _currentThresholdVal = StartThresholdVal + currentScore;
    }

    public void SetStartColor()
    {
        _currentThresholdVal = StartThresholdVal;
        _currentColor = _activeSquareTextures[0].SquareColor;
        _nextColor = _activeSquareTextures[1].SquareColor;

        // update particle color dictionary cache
        _particleColorBySquareColor.Clear();
        foreach (var textureData in _activeSquareTextures)
            _particleColorBySquareColor[textureData.SquareColor] = textureData.ParticleColor;
    }
}
