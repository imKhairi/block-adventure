using UnityEngine;
using TMPro;
using EditorAttributes;

public class Scores : MonoBehaviour
{
    [SerializeField, Required] private TMP_Text _scoreLabel;

    private int _currentScore;

    private void OnEnable()
    {
        GameEvents.AddScores += OnScoresAdded;
    }

    private void OnDisable()
    {
        GameEvents.AddScores -= OnScoresAdded;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _currentScore = 0;
        UpdateScoreLabel();
    }

    private void AddScore(int score)
    {
        _currentScore += score;
        UpdateScoreLabel();
    }

    private void UpdateScoreLabel()
    {
        _scoreLabel.text = _currentScore.ToString();
    }

    private void OnScoresAdded(int score)
    {
        AddScore(score);
    }
}
