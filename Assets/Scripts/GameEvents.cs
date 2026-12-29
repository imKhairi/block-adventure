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
    public static Action NewShapesRequested;
    public static Action SetShapeInactive;
}
