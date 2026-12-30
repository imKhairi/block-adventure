using System;
using System.Collections.Generic;
using UnityEngine;
using EditorAttributes;

public class Grid : MonoBehaviour
{
    [SerializeField, Required] private ShapeStorage _shapeStorage;
    [SerializeField, Required] private LineIndicator _lineIndicator;
    [SerializeField] private int _columns = 9;
    [SerializeField] private int _rows = 9;
    [SerializeField] private float _squaresGap = 3f;
    [SerializeField, Required] private GridCell _gridCellPrefab;
    [SerializeField] private Vector2 _startPosition = new(-435f, 442f);
    [SerializeField] private float _squareScale = .9f;
    [SerializeField] private float _everySquareOffset = .5f;
    [SerializeField, Required] private SquareTextureData _squareTextureData;
    [SerializeField, Required] private RequestNewShapeButton _requestNewShapeButton;
    [SerializeField, Required] private AudioSource _sfxLineCompleted;

    private Vector2 _offset;
    private List<GridCell> _gridCells = new();
    private Config.SquareColor _currentActiveSquareColor = Config.SquareColor.Unset;
    private List<Config.SquareColor> _colorsInTheGrid = new();

    private void OnEnable()
    {
        GameEvents.ShapeDragEnded += OnShapeDragEnded;
        GameEvents.UpdateSquareColor += OnUpdateSquareColor;
        GameEvents.CheckIfPlayerLost += CheckIfPlayerLost;
    }

    private void OnDisable()
    {
        GameEvents.ShapeDragEnded -= OnShapeDragEnded;
        GameEvents.UpdateSquareColor -= OnUpdateSquareColor;
        GameEvents.CheckIfPlayerLost -= CheckIfPlayerLost;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        CreateGrid();
        _currentActiveSquareColor = _squareTextureData.ActiveSquareTextures[0].SquareColor;
    }

    private void CreateGrid()
    {
        SpawnGridSquares();
        SetGridSquaresPositions();
    }

    private void SpawnGridSquares()
    {
        // 0, 1, 2, 3, 4
        // 5, 6, 7, 8, 9

        int cellIndex = 0;
        for (int row = 0; row < _rows; ++row)
        {
            for (int column = 0; column < _columns; ++column)
            {
                var cell = Instantiate(_gridCellPrefab, transform);
                cell.name = $"Cell [{cellIndex}] ({column}, {row})";
                cell.CellIndex = cellIndex;
                cell.transform.localScale = new Vector3(_squareScale, _squareScale, _squareScale);
                cell.SetImage(_lineIndicator.GetGridSquareIndex(cellIndex) % 2 == 0);
                _gridCells.Add(cell);
                cellIndex++;
            }
        }
    }

    private void SetGridSquaresPositions()
    {
        int columnNumber = 0;
        int rowNumber = 0;
        var squareGapNumber = Vector2.zero;
        bool rowMoved = false;

        var squareRect = _gridCells[0].GetComponent<RectTransform>();
        _offset.x = squareRect.rect.width * squareRect.transform.localScale.x + _everySquareOffset;
        _offset.y = squareRect.rect.height * squareRect.transform.localScale.y + _everySquareOffset;

        foreach (var cell in _gridCells)
        {
            if (columnNumber + 1 > _columns)
            {
                squareGapNumber.x = 0;
                // Go to the next column
                columnNumber = 0;
                rowNumber++;
                rowMoved = false;
            }

            var posXOffset = _offset.x * columnNumber + (squareGapNumber.x * _squaresGap);
            var posYOffset = _offset.y * rowNumber + (squareGapNumber.y * _squaresGap);

            if (columnNumber > 0 && columnNumber % 3 == 0)
            {
                squareGapNumber.x++;
                posXOffset += _squaresGap;
            }

            if (rowNumber > 0 && rowNumber % 3 == 0 && !rowMoved)
            {
                rowMoved = true;
                squareGapNumber.y++;
                posYOffset += _squaresGap;
            }

            cell.RectTransform.anchoredPosition = new(_startPosition.x + posXOffset, _startPosition.y - posYOffset);
            cell.RectTransform.localPosition = new(_startPosition.x + posXOffset, _startPosition.y - posYOffset, 0);
        
            columnNumber++;
        }
    }

    private void ResolveCompletedAreas()
    {
        List<int[]> lines = new();

        // Columns
        foreach (var column in _lineIndicator.ColumnIndexes)
        {
            lines.Add(_lineIndicator.GetVerticalLineIndexes(column));
        }

        // Rows
        for (int row = 0; row < 9; row++)
        {
            List<int> data = new(9);
            for (int i = 0; i < 9; i++)
            {
                data.Add(_lineIndicator.LineData[row, i]);
            }

            lines.Add(data.ToArray());
        }

        // Big squares
        for (int square = 0; square < 9; square++)
        {
            List<int> data = new(9);
            for (int i = 0; i < 9; i++)
            {
                data.Add(_lineIndicator.SquareData[square, i]);
            }

            lines.Add(data.ToArray());
        }

        // This function needs to be called before CheckIfSquaresAreCompleted
        _colorsInTheGrid = GetAllColorsInTheGrid();

        var completedLines = ClearCompletedAreas(lines);
        if (completedLines > 0)
        {
            _sfxLineCompleted.Play();
            
            var totalScores = 10 * completedLines;
            var bonusScores = ShouldPlayColorBonusAnimation();
            GameEvents.AddScores?.Invoke(totalScores + bonusScores);
        }

        if (completedLines >= 2)
            GameEvents.ShowCongratsWritings?.Invoke();

        GameEvents.CheckIfPlayerLost?.Invoke();
    }


    /// <summary>
    /// Returns the points scored from the bonus animation.
    /// 0 = no bonus points, 50 = 50 bonus points.
    /// </summary>
    private int ShouldPlayColorBonusAnimation()
    {
        var colorsInTheGridAfterLineRemoved = GetAllColorsInTheGrid();
        var colorToPlayBonusFor = Config.SquareColor.Unset;

        foreach (var squareColor in _colorsInTheGrid)
        {
            if (!colorsInTheGridAfterLineRemoved.Contains(squareColor))
            {
                colorToPlayBonusFor = squareColor;
            }
        }

        if (colorToPlayBonusFor == Config.SquareColor.Unset)
        {
            return 0;
        }

        // Should never play bonus for the current color.
        if (colorToPlayBonusFor == _currentActiveSquareColor)
        {
            return 0;
        }

        GameEvents.ShowBonusScreen?.Invoke(colorToPlayBonusFor);
        return 50;
    }
    
    /// <summary>
    /// Clears the completed areas and returns the number of lines completed.
    /// </summary>
    private int ClearCompletedAreas(List<int[]> data)
    {
        List<int[]> completedLines = new();

        var linesCompleted = 0;

        foreach (var line in data)
        {
            var lineCompleted = true;
            foreach (var squareIndex in line)
            {
                var comp = _gridCells[squareIndex];
                if (!comp.CellOccupied)
                {
                    lineCompleted = false;
                }
            }

            if (lineCompleted)
            {
                completedLines.Add(line);
            }
        }

        foreach (var line in completedLines)
        {
            var completed = false;

            foreach (var cellIndex in line)
            {
                var comp = _gridCells[cellIndex];
                comp.DeactivateSquare();
                completed = true;
            }

            if (completed)
                linesCompleted++;
        }

        return linesCompleted;
    }

    // BUG: Sometimes the game over is triggered even when there are valid shapes?
    private void CheckIfPlayerLost()
    {
        // If the player has any requests left, they can request new shapes, so we don't check for game over yet.
        if (_requestNewShapeButton.CurrentNumberOfRequests > 0)
            return;

        var validShapes = 0;
        for (int i = 0; i < _shapeStorage.ShapeList.Count; i++)
        {
            var isShapeActive = _shapeStorage.ShapeList[i].IsAnyOfSquareActive();
            if (CheckIfShapeCanBePlacedOnGrid(_shapeStorage.ShapeList[i]) && isShapeActive)
            {
                if (_shapeStorage.ShapeList[i])
                    _shapeStorage.ShapeList[i].ActivateShape();
                validShapes++;
            }
        }

        if (validShapes == 0)
        {
            // GAME OVER
            GameEvents.GameOver?.Invoke(false);
            Debug.Log("Game Over! No valid shapes can be placed on the grid.");
        }
    }

    private bool CheckIfShapeCanBePlacedOnGrid(Shape currentShape)
    {
        var curerntShapeData = currentShape.CurrentShapeData;
        var shapeColumns = curerntShapeData.Columns;
        var shapeRows = curerntShapeData.Rows;

        // All indexes of filled up squares. e.g.
        // X 0
        // X 0  => [0,2,4,5]
        // X X
        List<int> originalShapeFilledUpSquares = new();
        var squareIndex = 0;

        for (int rowIndex = 0; rowIndex < shapeRows; rowIndex++)
        {
            for (int columnIndex = 0; columnIndex < shapeColumns; columnIndex++)
            {
                if (curerntShapeData.Board[rowIndex].Column[columnIndex])
                {
                    originalShapeFilledUpSquares.Add(squareIndex);
                }

                squareIndex++;
            }
        }

        if (currentShape.TotalActiveSquares != originalShapeFilledUpSquares.Count)
        {
            Debug.LogError($"Number of filled up squares in the shape data ({originalShapeFilledUpSquares.Count}) does not match the number of active squares in the shape ({currentShape.TotalActiveSquares}).");
        }

        var squareList = GetAllSquaresCombination(shapeColumns, shapeRows);
        bool canBePlaced = false;

        foreach (var number in squareList)
        {
            bool shapeCanBePlacedOnBoard = true;
            foreach (var squareIndexToCheck in originalShapeFilledUpSquares)
            {
                var comp = _gridCells[number[squareIndexToCheck]];
                if (comp.CellOccupied)
                {
                    shapeCanBePlacedOnBoard = false;
                }
            }

            if (shapeCanBePlacedOnBoard)
            {
                canBePlaced = true;
            }
        }

        return canBePlaced;
    }

    private List<int[]> GetAllSquaresCombination(int columns, int rows)
    {
        var squareList = new List<int[]>();
        var lastColumnIndex = 0;
        var lastRowIndex = 0;

        int safeIndex = 0;

        while (lastRowIndex + (rows - 1) < 9)
        {
            var rowData = new List<int>();

            for (int row = lastRowIndex; row < lastRowIndex + rows; row++)
            {
                for (int column = lastColumnIndex; column < lastColumnIndex + columns; column++)
                {
                    rowData.Add(_lineIndicator.LineData[row, column]);
                }
            }

            squareList.Add(rowData.ToArray());
            lastRowIndex++;

            if (lastColumnIndex + (columns - 1) >= 9)
            {
                lastRowIndex++;
                lastColumnIndex = 0;
            }

            safeIndex++;
            if (safeIndex > 100)
            {
                Debug.LogError("Safe index exceeded 100 iterations. Breaking the loop to prevent infinite loop.");
                break;
            }
        }

        return squareList;
    }

    private List<Config.SquareColor> GetAllColorsInTheGrid()
    {
        var colors = new List<Config.SquareColor>();

        foreach (var cell in _gridCells)
        {
            if (cell.CellOccupied)
            {
                var color = cell.GetCurrentColor();
                if (!colors.Contains(color))
                {
                    colors.Add(color);
                }
            }
        }

        return colors;
    }

    private void OnShapeDragEnded()
    {
        var squareIndexes = new List<int>();

        foreach (var cell in _gridCells)
        {
            if (cell.Selected && !cell.CellOccupied)
            {
                squareIndexes.Add(cell.CellIndex);
                cell.Selected = false;
                // cell.ActivateSquare();
            }
        }

        var currentSelectedShape = _shapeStorage.GetCurrentSelectedShape();
        if (!currentSelectedShape)
            return; // there is no selected shape
        
        if (currentSelectedShape.TotalActiveSquares == squareIndexes.Count)
        {
            foreach (var squareindex in squareIndexes)
            {
                _gridCells[squareindex].PlaceSquare(_currentActiveSquareColor);
            }

            var shapeLeft = 0;
            foreach (var shape in _shapeStorage.ShapeList)
            {
                if (shape.IsOnStartPosition() && shape.IsAnyOfSquareActive())
                {
                    shapeLeft++;
                }
            }

            if (shapeLeft == 0)
            {
                GameEvents.RequestNewShapes?.Invoke();
            }
            else
            {
                GameEvents.SetShapeInactive?.Invoke();
            }

            ResolveCompletedAreas();
        }
        else
        {
            GameEvents.ShapeDragFailed?.Invoke();
        }
    }

    private void OnUpdateSquareColor(Config.SquareColor color)
    {
        _currentActiveSquareColor = color;
    }
}
