using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class credits : MonoBehaviour
{
    public float spinDuration = 2f;
    [Tooltip("Max scale multiplier for breathing effect")]
    public float maxScale = 1.2f;
    [Tooltip("Duration of one breath (grow or shrink) in seconds")]
    public float breathDuration = 1f;
    
    void Start()
    {
        transform.DOScale(maxScale, breathDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
        
    }

}
