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

    private Vector2 _offset;
    private List<GridCell> _gridCells = new();

    private void OnEnable()
    {
        GameEvents.ShapeDragEnded += OnShapeDragEnded;
    }

    private void OnDisable()
    {
        GameEvents.ShapeDragEnded -= OnShapeDragEnded;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateGrid();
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

    private void CheckIfAnyLineIsCompleted()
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

        var completedLines = CheckIfSquaresAreCompleted(lines);

        if (completedLines > 2)
        {
            // TODO: Play bonus animation.
        }

        var totalScores = 10 * completedLines;
        GameEvents.AddScores?.Invoke(totalScores);
    }
    
    private int CheckIfSquaresAreCompleted(List<int[]> data)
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

            foreach (var cellIndex in line)
            {
                var comp = _gridCells[cellIndex];
                comp.ClearOccupied();
            }

            if (completed)
            {
                linesCompleted++;
            }
        }

        return linesCompleted;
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
                _gridCells[squareindex].PlaceSquare();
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
                GameEvents.NewShapesRequested?.Invoke();
            }
            else
            {
                GameEvents.SetShapeInactive?.Invoke();
            }

            CheckIfAnyLineIsCompleted();
        }
        else
        {
            GameEvents.ShapeDragFailed?.Invoke();
        }
    }
}
