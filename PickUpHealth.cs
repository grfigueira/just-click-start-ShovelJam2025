using System.Collections;
using System.Collections.Generic;
using Components;
using UnityEngine;

public class PickUpHealth : MonoBehaviour
{
    public AudioClip pickupSound; // Sound to play when health is picked up
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("skibidi toilet");
            var playerHealth = other.GetComponent<PlayerController>();
            if (playerHealth != null)
            {
                playerHealth.RestoreHealth();
                if (pickupSound != null)
                {
                    audioSource = other.GetComponent<AudioSource>();
                    if (audioSource != null)
                    {
                        audioSource.PlayOneShot(pickupSound);
                    }
                }

                Destroy(gameObject); // Destroy the health pickup object
            }
        }
    }
}