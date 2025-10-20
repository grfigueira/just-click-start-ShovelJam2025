using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDetectPlayer : MonoBehaviour
{
    private EnemyController _enemyController;
    private bool _isCooldownActive = false;
    
    private void Awake()
    {
        _enemyController = GetComponentInParent<EnemyController>();
        if (_enemyController == null)
        {
            Debug.LogError("EnemyDetectPlayer requires an EnemyController component.");
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !_isCooldownActive)
        {
            // Player has entered the detection area

            // Trigger the enemy attack
            _enemyController.Attack();
        
            // Start cooldown
            StartCoroutine(StartCooldown());
        }
    }

    private IEnumerator StartCooldown()
    {
        _isCooldownActive = true;
        yield return new WaitForSeconds(_enemyController.GetCooldown());
        _isCooldownActive = false;
    }
}
