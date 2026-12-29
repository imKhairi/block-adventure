using UnityEngine;
using EditorAttributes;

public class GameOverPopup : MonoBehaviour
{
    [SerializeField, Required] private GameObject _container;
    [SerializeField, Required] private GameObject _losePopup;
    [SerializeField, Required] private GameObject _newBestScorePopup;

    private void OnEnable()
    {
        GameEvents.GameOver += OnGameOver;
    }

    private void OnDisable()
    {
        GameEvents.GameOver -= OnGameOver;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _container.SetActive(false);
    }

    private void OnGameOver(bool isNewBestScore)
    {
        _container.SetActive(true);
        _losePopup.SetActive(true);
        _newBestScorePopup.SetActive(false);
    }
}
