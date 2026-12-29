using System;
using UnityEngine;

[CreateAssetMenu]
[Serializable]
public class ShapeData : ScriptableObject
{
    [Serializable]
    public class Row
    {
        public bool[] Column;

        private int _size;

        public Row() {}

        public Row(int size)
        {
            CreateRow(size);
        }

        public void CreateRow(int size)
        {
            _size = size;
            Column = new bool[_size];
            ClearRow();
        }

        public void ClearRow()
        {
            for (int i = 0; i < _size; i++)
            {
                Column[i] = false;
            }
        }
    }

    [SerializeField] private int _columns = 0;
    [SerializeField] private int _rows = 0;
    [SerializeField] private Row[] _board;

    public int Columns { get => _columns; set => _columns = value; }
    public int Rows { get => _rows; set => _rows = value; }
    public Row[] Board { get => _board; set => _board = value; }

    public void Clear()
    {
        for (int i = 0; i < _rows; i++)
        {
            _board[i].ClearRow();
        }
    }

    public void CreateNewBoard()
    {
        _board = new Row[_rows];

        for (int i = 0; i < _rows; i++)
        {
            _board[i] = new Row(_columns);
        }
    }
}
