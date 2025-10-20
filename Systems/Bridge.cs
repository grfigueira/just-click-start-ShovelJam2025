using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class Bridge : MonoBehaviour
{
    public void BridgeUp()
    {
        transform.DORotate(new Vector3(0, 0, 0), 1f)
            .SetEase(Ease.OutSine)
            .OnComplete(() =>
            {
                Debug.Log("Bridge is up");
            });
    }
}
