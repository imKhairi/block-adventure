using PixeLadder.EasyTransition;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    [SerializeField] private TransitionEffect _transitionEffect;
    private void Awake()
    {
        if (!Application.isEditor)
            Debug.unityLogger.logEnabled = false;
    }
    
    public void LoadScene(string name)
    {
        if (SceneTransitioner.Instance)
        {
            SceneTransitioner.Instance.LoadScene(name, _transitionEffect);
        }
        else
        {
            Debug.LogWarning("SceneTransitioner instance not found. Loading scene without transition.");
            SceneManager.LoadScene(name);
        }
    }
}
