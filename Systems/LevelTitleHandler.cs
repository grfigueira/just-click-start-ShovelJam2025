using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Systems
{
    public class LevelTitleHandler : MonoBehaviour
    {
        [Header("Settings")] 
        [SerializeField] private float fadeDuration = 1f;
        [SerializeField] private float barGrowDuration = 1f;
        [SerializeField] private float barFinalLength = 1f;


        [Header("References")] [SerializeField]
        private TextMeshProUGUI levelTitleText;

        [SerializeField] private Transform leftBar;
        [SerializeField] private Transform rightBar;

        public void StartTitleAnimation(string title)
        {
            // setup 
            levelTitleText.text = title;
            levelTitleText.alpha = 0f;

            // animations
            levelTitleText.DOFade(1f, fadeDuration)
                .SetEase(Ease.OutSine);
            leftBar.GetComponentInChildren<RawImage>().DOFade(1f, fadeDuration)
                .SetEase(Ease.OutSine);
            rightBar.GetComponentInChildren<RawImage>().DOFade(1f, fadeDuration)
                .SetEase(Ease.OutSine);

            leftBar.DOScaleX(barFinalLength, barGrowDuration)
                .SetEase(Ease.OutSine);
            rightBar.DOScaleX(barFinalLength, barGrowDuration).SetEase(Ease.OutSine)
                .OnComplete(() =>
                {
                    Invoke(nameof(FadeEverythingOur), fadeDuration);
                    Debug.Log("Ended Title Animation");
                });
        }

        private void FadeEverythingOur()
        {
            levelTitleText.DOFade(0f, fadeDuration);
            leftBar.GetComponentInChildren<RawImage>().DOFade(0f, fadeDuration);
            rightBar.GetComponentInChildren<RawImage>().DOFade(0f, fadeDuration);
        }
    }
}