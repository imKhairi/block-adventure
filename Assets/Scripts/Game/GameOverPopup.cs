using UnityEngine;
using EditorAttributes;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class GameOverPopup : MonoBehaviour
{
    [SerializeField, Required] private Scores _scores;
    [SerializeField, Required] private RectTransform _container;
    [SerializeField, Required] private CanvasGroup _containerGroup;
    [SerializeField, Required] private RectTransform _losePopup;
    [SerializeField, Required] private RectTransform _newBestScorePopup;
    [SerializeField, Required] private TMP_Text _scoreLabel;
    [SerializeField, Required] private AudioSource _sfxShow;

    private Sequence _openSequence;

    private void OnEnable()
    {
        GameEvents.GameOver += OnGameOver;
    }

    private void OnDisable()
    {
        GameEvents.GameOver -= OnGameOver;
    }

    private void Start()
    {
        _openSequence?.Kill();
        _openSequence = DOTween.Sequence()
            .AppendCallback(() => _container.gameObject.SetActive(false))
            .Append(_containerGroup.DOFade(0, 0))
            .Append(_container.DOScale(.8f, 0))
            .SetLink(_container.gameObject);
    }

    [Button("Show Lose Popup")]
    private void OnGameOver(bool isNewBestScore)
    {
        #if UNITY_EDITOR
        if (!Application.isPlaying)
            return;
        #endif

        _losePopup.gameObject.SetActive(isNewBestScore == false);
        _newBestScorePopup.gameObject.SetActive(isNewBestScore == true);
        _scoreLabel.text = _scores.CurrentScore.ToString();
        _sfxShow.Play();

        _openSequence?.Kill(true);
        _openSequence = DOTween.Sequence()
            .AppendCallback(() => _container.gameObject.SetActive(true))
            .Append(_containerGroup.DOFade(1, 0.3f))
            .Join(_container.DOScale(1f, 0.3f))
            .SetLink(_container.gameObject);
    }
}
