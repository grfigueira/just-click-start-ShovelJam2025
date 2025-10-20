using System.Collections;
using System.Collections.Generic;
using Components;
using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    private BoxCollider2D _boxCollider;
    private bool _hasAttacked = false;

    private void Awake()
    {
        _boxCollider = GetComponent<BoxCollider2D>();
        if (_boxCollider == null)
        {
            Debug.LogError("AttackHitbox requires a BoxCollider2D component.");
        }

        //Disable the collider by default
        _boxCollider.enabled = false;
    }

    public void EnableHitbox()
    {
        if (_boxCollider != null)
        {
            _boxCollider.enabled = true;
            _hasAttacked = false;
        }
    }

    public void DisableHitbox()
    {
        if (_boxCollider != null)
        {
            _boxCollider.enabled = false;
            _hasAttacked = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_hasAttacked) return; // Prevent multiple hits in one attack
        
        if (!other.CompareTag("Player")) return;
        // Assuming the player has a method to take damage
        var player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(); // Adjust damage value as needed
            _hasAttacked = true;
        }
    }
}