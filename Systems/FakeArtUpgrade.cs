using System;
using System.Collections;
using System.Collections.Generic;
using Events;
using Managers;
using Unity.VisualScripting;
using UnityEngine;

namespace Systems
{
    public class FakeArtUpgrade : MonoBehaviour
    {
        [SerializeField] private Transform fakeArtVeil;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private AudioClip audioClip;
        
        private ParticleSystem _fakeArtParticles;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                FakeUpgrade();
            }
        }

        private void Awake()
        {
            _fakeArtParticles = fakeArtVeil.GetComponentInChildren<ParticleSystem>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if(other.CompareTag("Player"))
            {
                Debug.LogWarning("Fake Art Upgrade Triggered");
                FakeUpgrade();
                
            }
        }

        public void FakeUpgrade()
        {
            AudioSource tempSource = transform.AddComponent<AudioSource>();
            tempSource.clip = audioClip;
            tempSource.Play();
            Destroy(tempSource, audioClip.length + 3f);
            
            audioManager.ChangeMusicState(AudioManager.MusicState.Level2);
            
            StartCoroutine(FakeUpgradeCoroutine());
        }
        
        private IEnumerator FakeUpgradeCoroutine()
        {
            _fakeArtParticles.Play();
            var waitTime = _fakeArtParticles.main.duration;
            
            yield return new WaitForSeconds(waitTime / 2);
            
            fakeArtVeil.GetComponent<SpriteRenderer>().enabled = false;
            var sprites = fakeArtVeil.GetComponentsInChildren<SpriteRenderer>();
            foreach (var sprite in sprites)
            {
                sprite.enabled = false;
            }
            
            yield return new WaitForSeconds(waitTime / 2);
            
           fakeArtVeil.gameObject.SetActive(false);
           
           Destroy(gameObject);
            
           
        }
    }
}