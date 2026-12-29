using System.Collections.Generic;
using UnityEngine;

public class ShapeStorage : MonoBehaviour
{
    [SerializeField] private List<ShapeData> _shapesData;
    [SerializeField] private List<Shape> _shapeList; // current available shape (3)

    public List<Shape> ShapeList => _shapeList;

    private void OnEnable()
    {
        GameEvents.NewShapesRequested += NewShapesRequested;
    }

    private void OnDisable()
    {
        GameEvents.NewShapesRequested -= NewShapesRequested;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var shape in _shapeList)
        {
            var shapeIndex = Random.Range(0, _shapesData.Count);
            shape.CreateShape(_shapesData[shapeIndex]);
        }
    }

    public Shape GetCurrentSelectedShape()
    {
        foreach (var shape in _shapeList)
        {
            if (!shape.IsOnStartPosition() && shape.IsAnyOfSquareActive())
            {
                return shape;
            }
        }

        Debug.LogError("No shape is selected.");
        return null;
    }

    private void NewShapesRequested()
    {
        foreach (var shape in _shapeList)
        {
            var shapeIndex = Random.Range(0, _shapesData.Count);
            shape.RequestNewShape(_shapesData[shapeIndex]);
        }
    }
}
