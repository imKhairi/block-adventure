using System.Collections.Generic;
using UnityEngine;
using EditorAttributes;

public class BonusManager : MonoBehaviour
{
    [SerializeField] private List<Bonus> _bonuses;

    private void OnEnable()
    {
        GameEvents.ShowBonusScreen += ShowBonusScreen;
    }

    private void OnDisable()
    {
        GameEvents.ShowBonusScreen -= ShowBonusScreen;
    }

    [Button("Show Bonus Screen")]
    private void ShowBonusScreen(Config.SquareColor color)
    {
        if (Application.isPlaying == false)
            return;

        Bonus selectedBonus = null;

        foreach (var bonus in _bonuses)
        {
            if (bonus.Color == color)
            {
                selectedBonus = bonus;
            }
        }

        if (selectedBonus == null)
        {
            Debug.LogWarning($"No bonus found for color '{color}'");
            return;
        }

        selectedBonus.ShowTemporary();
    }
}
