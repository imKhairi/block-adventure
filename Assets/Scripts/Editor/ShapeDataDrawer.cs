using System;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ShapeData), false)]
[CanEditMultipleObjects]
[Serializable]
public class ShapeDataDrawer : Editor
{
    private ShapeData Target => target as ShapeData;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        ClearBoardButton();
        EditorGUILayout.Space();

        DrawColumnsInputFields();
        EditorGUILayout.Space();

        if (Target.Board != null && Target.Columns > 0 && Target.Rows > 0)
        {
            DrawBoardTable();
        }

        serializedObject.ApplyModifiedProperties();

        if (GUI.changed)
        {
            EditorUtility.SetDirty(Target);
        }
    }

    private void ClearBoardButton()
    {
        if (GUILayout.Button("Clear Board"))
        {
            Target.Clear();
        }
    }

    private void DrawColumnsInputFields()
    {
        var columnsTemp = Target.Columns;
        var rowsTemp = Target.Rows;

        Target.Columns = EditorGUILayout.IntField("Columns", Target.Columns);
        Target.Rows = EditorGUILayout.IntField("Rows", Target.Rows);

        if ((Target.Columns != columnsTemp || Target.Rows != rowsTemp) &&
            Target.Columns > 0 && Target.Rows > 0)
        {
            Target.CreateNewBoard();
        }
    }

    private void DrawBoardTable()
    {
        var tableStyle = new GUIStyle("box");
        tableStyle.padding = new RectOffset(10, 10, 10, 10);
        tableStyle.margin.left = 32;

        var headerColumnStyle = new GUIStyle();
        headerColumnStyle.fixedWidth = 65;
        headerColumnStyle.alignment = TextAnchor.MiddleCenter;

        var rowStyle = new GUIStyle();
        rowStyle.fixedHeight = 25;
        rowStyle.alignment = TextAnchor.MiddleCenter;

        var dataFieldStyle = new GUIStyle(EditorStyles.miniButtonMid);
        dataFieldStyle.normal.background = Texture2D.grayTexture;
        dataFieldStyle.onNormal.background = Texture2D.whiteTexture;

        for (int row = 0; row < Target.Rows; row++)
        {
            EditorGUILayout.BeginHorizontal(headerColumnStyle);

            for (int column = 0; column < Target.Columns; column++)
            {
                EditorGUILayout.BeginHorizontal(rowStyle);

                var data = EditorGUILayout.Toggle(Target.Board[row].Column[column], dataFieldStyle);
                Target.Board[row].Column[column] = data;

                EditorGUILayout.EndHorizontal();

            }

            EditorGUILayout.EndHorizontal();
        }
    }
}
