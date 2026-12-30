using UnityEngine;
using UnityEngine.UI;
using TMPro;
using EditorAttributes;
using DG.Tweening;

public class BestScoreBar : MonoBehaviour
{
    [SerializeField, Required] private Image _fillImage;
    [SerializeField, Required] private TMP_Text _bestScoreLabel;

    private void OnEnable()
    {
        GameEvents.UpdateBestScoreBar += OnUpdateBestScoreBar;
    }

    private void OnDisable()
    {
        GameEvents.UpdateBestScoreBar -= OnUpdateBestScoreBar;
    }

    private void OnUpdateBestScoreBar(int currentScore, int bestScore)
    {
        // Debug.Log($"Updating best score bar: currentScore={currentScore}, bestScore={bestScore}");
        
        float percentage = (float)currentScore / bestScore;
        _fillImage.DOFillAmount(Mathf.Clamp01(percentage), 0.2f).SetLink(_fillImage.gameObject);
        _bestScoreLabel.text = bestScore.ToString();
    }
}
