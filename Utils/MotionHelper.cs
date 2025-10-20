using System;
using DG.Tweening;
using UnityEngine;

namespace Utils
{
    public enum MotionType
    {
        None,
        Breathe,
        Spinning,
        GrowSingle
    }

    /// <summary>
    /// Helper to easily add little motion effects to things.
    /// </summary>
    public class MotionHelper : MonoBehaviour
    {
        [SerializeField] private MotionType motionType = MotionType.None;

        [Header("Motion Settings")] [SerializeField]
        private float motionScale = 1.1f;

        [SerializeField] private float motionDuration = 0.5f;

        private Vector3 _originalScale;

        void OnEnable()
        {
            _originalScale = transform.localScale;
            switch (motionType)
            {
                case MotionType.Spinning:
                    transform.DORotate(new Vector3(0, 0, 360), motionDuration, RotateMode.FastBeyond360)
                        .SetLoops(-1, LoopType.Incremental)
                        .SetEase(Ease.Linear);
                    break;
                case MotionType.Breathe:
                    transform.DOScale(_originalScale * motionScale, motionDuration)
                        .SetLoops(-1, LoopType.Yoyo)
                        .SetEase(Ease.InOutSine);
                    break;
                case MotionType.GrowSingle:
                    transform.DOScale(_originalScale * motionScale, motionDuration)
                        .OnComplete(() =>
                        {
                            transform.DOScale(_originalScale, motionDuration).SetEase(Ease.InOutSine);
                        });
                    break;
                case MotionType.None:
                default:
                    break;
            }
        }

        private void OnDisable()
        {
            transform.DOKill();
            transform.localScale = _originalScale;
        }
    }
}