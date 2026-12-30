using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using EditorAttributes;
using DG.Tweening;

[RequireComponent(typeof(RectTransform))]
public class Shape : MonoBehaviour, IPointerClickHandler, IPointerUpHandler,
    IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler
{
    [SerializeField, Required] private ShapeSquare _squarePrefab;
    [SerializeField] private Vector3 _shapeSelectedScale = Vector3.one;
    [SerializeField] private Vector2 _dragOffset = new (0, 150f);

    [Header("FX")]
    [SerializeField, Required] private AudioSource _sfxPickup;
    [SerializeField, Required] private AudioSource _sfxDrop;

    [HideInInspector]
    public ShapeData CurrentShapeData;

    public int TotalActiveSquares => _totalActiveSquares;

    private List<ShapeSquare> _currentSquares = new();
    private RectTransform _rectTransform;
    private Vector3 _defaultLocalScale;
    private int _totalActiveSquares;
    private bool _isDragging;
    private Vector2 _targetDragLocalPos;
    private Canvas _canvas;
    private Vector3 _spawnLocalPosition;
    private bool _shapeActive;
    private Tween _scaleTween;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _defaultLocalScale = _rectTransform.localScale;
        _canvas = GetComponentInParent<Canvas>();
        _spawnLocalPosition = _rectTransform.localPosition;
        _shapeActive = true;
    }

    private void OnEnable()
    {
        GameEvents.ShapeDragFailed += OnShapeDragFailed;
        GameEvents.SetShapeInactive += SetShapeInactive;
    }

    private void OnDisable()
    {
        GameEvents.ShapeDragFailed -= OnShapeDragFailed;
        GameEvents.SetShapeInactive -= SetShapeInactive;
    }

    private void Update()
    {
        if (_isDragging)
        {
            _rectTransform.localPosition = Vector3.Lerp(_rectTransform.localPosition, _targetDragLocalPos, Time.deltaTime * 30f);
        }
    }

    public bool IsOnStartPosition()
        => (_spawnLocalPosition - _rectTransform.localPosition).sqrMagnitude < 0.01f;
    
    public bool IsAnyOfSquareActive()
    {
        foreach (var square in _currentSquares)
        {
            if (square.gameObject.activeSelf)
                return true;
        }

        return false;
    }

    public void ActivateShape()
    {
        if (!_shapeActive)
        {
            foreach (var square in _currentSquares)
            {
                square.ActivateSquare();
            }
        }

        _shapeActive = true;
    }

    public void DeactivateShape()
    {
        if (_shapeActive)
        {
            foreach (var square in _currentSquares)
            {
                square.DeactivateSquare();
            }
        }

        _shapeActive = false;
    }

    private void SetShapeInactive()
    {
        if (!IsOnStartPosition() && IsAnyOfSquareActive())
        {
            foreach (var square in _currentSquares)
            {
                square.gameObject.SetActive(false);
            }
        }
    }

    public void RequestNewShape(ShapeData shapeData)
    {
        CreateShape(shapeData);
        _rectTransform.localPosition = _spawnLocalPosition;

        _scaleTween?.Kill(true);
        _scaleTween = _rectTransform.DOPunchScale(Vector3.one * 0.2f, 0.2f, 1, 1)
            .SetLink(gameObject);
    }

    public void CreateShape(ShapeData shapeData)
    {
        CurrentShapeData = shapeData;
        _totalActiveSquares = GetNumberOfSquares(shapeData);

        while (_currentSquares.Count <= _totalActiveSquares)
        {
            var obj = Instantiate(_squarePrefab, transform);
            _currentSquares.Add(obj);
        }

        foreach (var square in _currentSquares)
        {
            square.transform.position = Vector3.zero;
            square.gameObject.SetActive(false);
        }

        var squareRect = _squarePrefab.RectTransform;
        var moveDistance = new Vector2(squareRect.rect.width * squareRect.localScale.x,
            squareRect.rect.height * squareRect.localScale.y);
        
        // Set positions to form final shape
        int currentIndex = 0;
        for (int row = 0; row < shapeData.Rows; row++)
        {
            for (int column = 0; column < shapeData.Columns; column++)
            {
                bool active = shapeData.Board[row].Column[column];
                if (active)
                {
                    _currentSquares[currentIndex].gameObject.SetActive(true);
                    _currentSquares[currentIndex].RectTransform.localPosition = new Vector2(
                        GetXPositionForShapeSquare(shapeData, column, moveDistance),
                        GetYPositionForShapeSquare(shapeData, row, moveDistance)
                    );

                    currentIndex++;
                }
            }
        }
    }

    private float GetYPositionForShapeSquare(ShapeData shapeData, int row, Vector2 moveDistance)
    {
        float shiftOnY = 0;

        if (shapeData.Rows > 1)
        {
            if (shapeData.Rows % 2 != 0)
            {
                var middleSquareIndex = (shapeData.Rows - 1) / 2;
                var multiplier = (shapeData.Rows - 1) / 2;

                if (row < middleSquareIndex) // Move it on negative
                {
                    shiftOnY = moveDistance.y * 1;
                    shiftOnY *= multiplier;
                }
                else if (row > middleSquareIndex) // Move it on positive
                {
                    shiftOnY = moveDistance.y * -1;
                    shiftOnY *= multiplier;
                }
            }
            else
            {
                var middleSquareIndex2 = (shapeData.Rows == 2) ? 1 : (shapeData.Rows / 2);
                var middleSquareIndex1 = (shapeData.Rows == 2) ? 0 : shapeData.Rows - 2;
                var multiplier = shapeData.Rows / 2;

                if (row == middleSquareIndex1 || row == middleSquareIndex2)
                {
                    if (row == middleSquareIndex2)
                        shiftOnY = moveDistance.y / 2 * -1;
                    if (row == middleSquareIndex1)
                        shiftOnY = moveDistance.y / 2;
                }

                if (row < middleSquareIndex1 && row < middleSquareIndex2) // Move it on negative
                {
                    shiftOnY = moveDistance.y * 1;
                    shiftOnY *= multiplier;
                }
                else if (row > middleSquareIndex1 && row > middleSquareIndex2) // Move it on positive
                {
                    shiftOnY = moveDistance.y * -1;
                    shiftOnY *= multiplier;
                }
            }
        }

        return shiftOnY;
    }

    private float GetXPositionForShapeSquare(ShapeData shapeData, int column, Vector2 moveDistance)
    {
        float shiftOnX = 0;

        if (shapeData.Columns > 1) // Vertical position calculations
        {
            if (shapeData.Columns % 2 != 0)
            {
                var middleSquareIndex = (shapeData.Columns - 1) / 2;
                var multiplier = (shapeData.Columns - 1) / 2;
                if (column < middleSquareIndex) // Move it on the negative
                {
                    shiftOnX = moveDistance.x * -1;
                    shiftOnX *= multiplier;
                }
                else if (column > middleSquareIndex) // Move it on the positive
                {
                    shiftOnX = moveDistance.x * 1;
                    shiftOnX *= multiplier;
                }
            }
            else
            {
                var middleSquareIndex2 = (shapeData.Columns == 2) ? 1 : (shapeData.Columns / 2);
                var middleSquareIndex1 = (shapeData.Columns == 2) ? 0 : shapeData.Columns - 1;
                var multiplier = shapeData.Columns / 2;

                if (column == middleSquareIndex1 || column == middleSquareIndex2)
                {
                    if (column == middleSquareIndex2)
                        shiftOnX = moveDistance.x / 2;
                    if (column == middleSquareIndex1)
                        shiftOnX = (moveDistance.x / 2) * -1;
                }

                if (column < middleSquareIndex1 && column < middleSquareIndex2) // Move it on negative
                {
                    shiftOnX = moveDistance.x * -1;
                    shiftOnX *= multiplier;
                }
                else if (column > middleSquareIndex1 && column > middleSquareIndex2) // Move it on positive
                {
                    shiftOnX = moveDistance.x * 1;
                    shiftOnX *= multiplier;
                }
            }
        }

        return shiftOnX;
    }

    /// <summary>
    /// Get amount of active/occupied squares in the shape data
    /// </summary>
    private int GetNumberOfSquares(ShapeData shapeData)
    {
        int count = 0;

        foreach (var rowData in shapeData.Board)
        {
            foreach (var active in rowData.Column)
            {
                if (active)
                    count++;
            }
        }

        return count;
    }

    public void OnPointerClick(PointerEventData eventData) {}

    public void OnPointerUp(PointerEventData eventData) {}

    public void OnBeginDrag(PointerEventData eventData)
    {
        _isDragging = true;
        _rectTransform.localScale = _shapeSelectedScale;
        _sfxPickup.Play();
    }

    public void OnDrag(PointerEventData eventData)
    {
        // _rectTransform.anchorMin = Vector2.zero;
        // _rectTransform.anchorMax = Vector2.zero;
        // _rectTransform.pivot = Vector2.zero;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvas.transform as RectTransform,
            eventData.position, Camera.main, out var pos);

        var targetPos = pos + _dragOffset;
        _targetDragLocalPos = targetPos;
        // _rectTransform.localPosition = pos + _dragOffset;
        

        // Make it centered on the horizontal axis
        // _rectTransform.localPosition -= Vector3.right * (_rectTransform.rect.width / 2);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _isDragging = false;
        _rectTransform.localScale = _defaultLocalScale;
        _sfxDrop.Play();

        GameEvents.ShapeDragEnded?.Invoke();
    }

    public void OnPointerDown(PointerEventData eventData) {}

    private void OnShapeDragFailed()
    {
        _rectTransform.localPosition = _spawnLocalPosition;

        _scaleTween?.Kill(true);
        _scaleTween = _rectTransform.DOPunchScale(Vector3.one * 0.2f, 0.2f, 1, 1)
            .SetLink(gameObject);
    }
}
