using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

// Used for main menu's "Tap to Play" text
public class SwayingEffect : MonoBehaviour
{
    void Start()
    {
        transform.localRotation = Quaternion.Euler(0, 0, -10);

        // Rotate loop
        transform.DOLocalRotate(new Vector3(0, 0, 10), 2f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .SetLink(gameObject);
        
        // Scale loop
        transform.DOScale(1.2f, 2f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .SetLink(gameObject);
    }
}
