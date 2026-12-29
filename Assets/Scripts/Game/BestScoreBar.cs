using UnityEngine;
using UnityEngine.UI;
using TMPro;
using EditorAttributes;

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
        float percentage = (float)currentScore / bestScore;
        _fillImage.fillAmount = Mathf.Clamp01(percentage);
        _bestScoreLabel.text = bestScore.ToString();
    }
}
