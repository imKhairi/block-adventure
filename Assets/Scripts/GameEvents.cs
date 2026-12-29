using System;
using UnityEngine;

public static class GameEvents
{
    public static Action<int> AddScores;
    /// <summary>
    /// Invoked when the game is over.
    /// The bool parameter indicates whether the player reached the best score or not.
    /// </summary>
    public static Action<bool> GameOver;

    public static Action ShapeDragEnded;
    public static Action ShapeDragFailed;
    public static Action RequestNewShapes;
    public static Action CheckIfPlayerLost;
    public static Action SetShapeInactive;

    /// <summary>
    /// Invoked when the best score bar needs to be updated.
    /// The first int parameter is the current score, and the second int parameter is the best score.
    /// </summary>
    public static Action<int, int> UpdateBestScoreBar;
    public static Action<Config.SquareColor> UpdateSquareColor;
    public static Action ShowCongratsWritings;
    public static Action<Config.SquareColor> ShowBonusScreen;
}
