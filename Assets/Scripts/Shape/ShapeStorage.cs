using System.Collections.Generic;
using UnityEngine;

public class ShapeStorage : MonoBehaviour
{
    [SerializeField] private List<ShapeData> _shapesData;
    [SerializeField] private List<Shape> _shapeList;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var shape in _shapeList)
        {
            var shapeIndex = Random.Range(0, _shapesData.Count);
            shape.CreateShape(_shapesData[shapeIndex]);
        }
    }
}
