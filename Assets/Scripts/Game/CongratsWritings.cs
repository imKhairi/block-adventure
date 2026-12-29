using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using EditorAttributes;

public class CongratsWritings : MonoBehaviour
{
    [SerializeField] private List<WritingShape> _writings;
    
    private void OnEnable()
    {
        GameEvents.ShowCongratsWritings += ShowCongratsWritings;
    }

    private void OnDisable()
    {
        GameEvents.ShowCongratsWritings -= ShowCongratsWritings;
    }

    [Button("Show Now")]
    private void ShowCongratsWritings()
    {
        if (Application.isPlaying == false)
            return;
            
        var index = Random.Range(0, _writings.Count);
        _writings[index].ShowTemporary();
    }
}
