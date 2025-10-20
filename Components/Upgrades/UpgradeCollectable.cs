using System;
using Data;
using Events;
using TMPro;
using UnityEngine;

namespace Components
{
    public class UpgradeCollectable : MonoBehaviour
    {
        [SerializeField] private UpgradeData upgradeData;
        [SerializeField] private UpgradeCollectedEvent onCollect;
        
        [SerializeField] private AudioClip audioClip;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if(!other.TryGetComponent<PlayerController>(out _))
                return;
            
            GameObject tempAudio = new GameObject("TempAudio");
            AudioSource tempSource = tempAudio.AddComponent<AudioSource>();
            tempSource.clip = audioClip;
            tempSource.Play();
            Destroy(tempAudio, audioClip.length);
            
            onCollect.Raise(upgradeData);
            
            Destroy(gameObject);
        }
    }
}