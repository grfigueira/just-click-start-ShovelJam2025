using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CookieSpinner : MonoBehaviour
{
    [Tooltip("Duration of one full 360° spin in seconds")]
    public float spinDuration = 2f;

    [Tooltip("Max scale multiplier for breathing effect")]
    public float maxScale = 1.2f;
    [Tooltip("Duration of one breath (grow or shrink) in seconds")]
    public float breathDuration = 1f;

    void Start()
    {
        Cursor.visible = true;
        Spin();
        // Start the breathing loop: scale up to maxScale and back to original over breathDuration, looping infinitely
        transform.DOScale(maxScale, breathDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }

    /// <summary>
    /// Call this from a UI Button OnClick event to start an infinite spin around local Z axis.
    /// </summary>
    public void Spin()
    {
        // Rotate around local Z axis by 360° repeatedly
        GetComponent<RectTransform>().DORotate(new Vector3(0, 0, 360), spinDuration, RotateMode.LocalAxisAdd)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart);
    }
}