using System.Collections;
using DG.Tweening;
using Events;
using TMPro;
using UnityEngine;

namespace Systems
{
    public class InitialStartButton : MonoBehaviour
    {
        [Header("Event Channels")]
        [SerializeField] private GameStartedEvent gameStartedEvent;
        
        [Header("Settings")]
        [SerializeField] private string[] dialogueLines;
        [SerializeField] private Transform[] slidePositions;

        [Header("References")] [SerializeField]
        private GameObject dialogue;
        [SerializeField] private TextMeshPro dialogueText;

        [SerializeField] private GameObject nakedStartButton;
        [SerializeField] private GameObject evilStartButton;
        [SerializeField] private GameObject nakedCursor;
        [SerializeField] private GameObject playerCursor;

        [SerializeField] private ParticleSystem evilTransformationParticles;

        [SerializeField] private AudioClip transformationSfx;
        [SerializeField] private AudioClip talkSfx;


        [Header("Shake Settings")] [SerializeField]
        int vibrato = 14;

        [SerializeField] int rotationStrength = 15;
        [SerializeField] float shakeDuration = 0.5f;

        private int _slideIndex = 0;
        private bool _canSlide = true;
        private Coroutine _fadeCoroutine;
        private AudioSource _audioSource;

        private void Awake()
        {
            dialogue.SetActive(false);
            _audioSource = GetComponent<AudioSource>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!_canSlide || _slideIndex >= slidePositions.Length) return;
            if (!other.CompareTag("Player")) return;

            if (_fadeCoroutine != null)
            {
                StopCoroutine(_fadeCoroutine);
                dialogue.SetActive(false);
            }

            // =========  Handle Slide  =========

            _canSlide = false;
            var newPos = slidePositions[_slideIndex].position;

            transform.DOMove(newPos, 0.5f)
                .SetEase(Ease.InOutSine)
                .OnComplete(() =>
                {
                    Quaternion originalRotation = transform.rotation;

                    _fadeCoroutine = StartCoroutine(FadeDialogueInOut());

                    _audioSource.clip = talkSfx;
                    _audioSource.Play();
                    transform.DOShakeRotation(shakeDuration, new Vector3(0, 0, rotationStrength), vibrato, 90f,
                            false,
                            ShakeRandomnessMode.Full)
                        .OnComplete(() =>
                        {
                            _slideIndex++;
                            transform.DORotateQuaternion(originalRotation, 0.2f).OnComplete(() =>
                            {
                                if (_slideIndex >= slidePositions.Length)
                                {
                                    _audioSource.clip = transformationSfx;
                                    _audioSource.Play();
                                    StartCoroutine(EvilTransformation());
                                }
                            });
                            _canSlide = true;
                        });
                });
        }

        private IEnumerator EvilTransformation()
        {
            float waitTime = evilTransformationParticles.main.duration;
            evilTransformationParticles.Play();

            yield return new WaitForSeconds(waitTime / 2);

            nakedStartButton.SetActive(false);
            evilStartButton.SetActive(true);

            yield return new WaitForSeconds(waitTime / 2);

            evilStartButton.transform.DORotate(new Vector3(0, 0, 0), 0.5f, RotateMode.FastBeyond360)
                .SetEase(Ease.InOutSine).OnComplete(() => StartCoroutine(GameBegins()));


            yield return null;
        }

        private IEnumerator GameBegins()
        {
            Debug.LogWarning($"dialogueLines length: {dialogueLines.Length}, _slideIndex: {_slideIndex}");
            
            dialogue.SetActive(true);
            dialogue.transform.GetChild(0).gameObject.SetActive(true);
            var dialogueText = dialogue.GetComponentInChildren<TextMeshPro>();
            dialogueText.SetText(dialogueLines[_slideIndex]);
            dialogueText.gameObject.SetActive(true);

            yield return new WaitForSeconds(1.5f);

            dialogue.SetActive(false);

            evilStartButton.transform.DOJump(new Vector3(0, 0, 0), jumpPower: 4f, numJumps: 1, duration: 1.2f)
                .SetEase(Ease.InOutSine).OnComplete(() => {evilStartButton.SetActive(false);});

            evilTransformationParticles.transform.position = nakedCursor.transform.position;
            evilTransformationParticles.Play();

            yield return new WaitForSeconds(evilTransformationParticles.main.duration / 2);

            nakedCursor.SetActive(false);
            playerCursor.SetActive(true);
            playerCursor.transform.DORotate(new Vector3(0, 0, 0), 0.2f, RotateMode.FastBeyond360)
                .SetEase(Ease.InOutSine);

            yield return new WaitForSeconds(evilTransformationParticles.main.duration / 2);
            
            gameStartedEvent.RaiseGameStarted();


            yield return null;
        }

        private IEnumerator FadeDialogueInOut()
        {
            if (dialogueLines[_slideIndex] != null && dialogueLines[_slideIndex].Length > 0)
            {
                dialogue.SetActive(true);

                dialogueText.SetText(dialogueLines[_slideIndex]);
                dialogueText.gameObject.SetActive(true);

                yield return new WaitForSeconds(2.0f);

                dialogue.SetActive(false);
                dialogue.transform.GetChild(0).gameObject.SetActive(false);
            }
            else
            {
                dialogue.SetActive(false);
            }
        }
    }
}