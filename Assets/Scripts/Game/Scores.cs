using System;
using UnityEngine;
using TMPro;
using EditorAttributes;
using System.Collections;

[Serializable]
public class BestScoreData
{
    public int Score;
}

public class Scores : MonoBehaviour
{
    [SerializeField, Required] private TMP_Text _scoreLabel;
    [SerializeField, Required] private SquareTextureData _squareTextureData;

    private int _currentScore;
    private bool _newBestScore; // TODO: Use this for gameover
    private BestScoreData _bestScore = new();

    private string _bestScoreFileName = "best_score";

    private void Awake()
    {
        if (BinaryDataStream.Exist(_bestScoreFileName))
        {
            StartCoroutine(LoadDataFile());
        }
    }

    private void OnEnable()
    {
        GameEvents.AddScores += OnScoresAdded;
        GameEvents.GameOver += OnGameOver;
    }

    private void OnDisable()
    {
        GameEvents.AddScores -= OnScoresAdded;
        GameEvents.GameOver -= OnGameOver;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _currentScore = 0;
        _newBestScore = false;
        _squareTextureData.SetStartColor();
        UpdateScoreLabel();
    }

    private IEnumerator LoadDataFile()
    {
        _bestScore = BinaryDataStream.Read<BestScoreData>(_bestScoreFileName);
        yield return new WaitForEndOfFrame();

        GameEvents.UpdateBestScoreBar?.Invoke(_currentScore, _bestScore.Score);
        Debug.Log($"Best score loaded: {_bestScore.Score}");
    }

    private void AddScore(int score)
    {
        _currentScore += score;
        if (_currentScore > _bestScore.Score)
        {
            _newBestScore = true;
            _bestScore.Score = _currentScore;
            SaveBestScore(true);
        }

        UpdateSquareColor();
        GameEvents.UpdateBestScoreBar?.Invoke(_currentScore, _bestScore.Score);
        UpdateScoreLabel();
    }

    private void SaveBestScore(bool isNewBestScore = false)
    {
        BinaryDataStream.Save(_bestScore, _bestScoreFileName);
    }

    private void UpdateScoreLabel()
    {
        _scoreLabel.text = _currentScore.ToString();
    }

    private void UpdateSquareColor()
    {
        if (GameEvents.UpdateSquareColor != null && _currentScore >= _squareTextureData.ThresholdVal)
        {
            _squareTextureData.UpdateColors(_currentScore);
            GameEvents.UpdateSquareColor.Invoke(_squareTextureData.CurrentColor);
        }
    }

    private void OnScoresAdded(int score)
    {
        AddScore(score);
    }

    private void OnGameOver(bool isNewBestScore)
    {
        SaveBestScore();
    }
}
