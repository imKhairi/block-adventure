using System;
using UnityEngine;

public static class GameEvents
{
    public static Action<int> AddScores;
    public static Action ShapeDragEnded;
    public static Action ShapeDragFailed;
    public static Action NewShapesRequested;
    public static Action SetShapeInactive;
}
