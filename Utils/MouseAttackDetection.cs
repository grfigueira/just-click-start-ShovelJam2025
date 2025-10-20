using System;
using System.Collections;
using System.Collections.Generic;
using Components;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

public class MouseAttackDetection : MonoBehaviour
{
    private static readonly int Attack = Animator.StringToHash("Attack");

    private bool _hasAttacked = false;
    [SerializeField] private Animator animator;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip bridgeSfx;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        // Play attack animation
        animator.SetTrigger(Attack);
        
        audioSource = GetComponent<AudioSource>();
    }


    private void OnTriggerEnter2D(Collider2D other)
    {

        if (_hasAttacked) return;

        //if is an enemy, kill it
        if (other.CompareTag("Enemy"))
        {
            // Assuming the enemy has a method to handle being attacked
            var enemy = other.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.TakeDamage();

                _hasAttacked = true;
                audioSource.clip = clickSound;
                audioSource.Play();

            }
        }
        else if (other.CompareTag("Obstacle"))
        {
            //Rotate the z axis of the obstacle -90 degrees
            var obstacle = other.GetComponent<Transform>();


            if (obstacle != null && !obstacle.rotation.Equals(Quaternion.Euler(0, 0, -90)))
            {
                DOTween.To(() => 0f, t =>
                    {
                        // 1) Gravity‑style ease‑in
                        float easedIn = EaseInQuad(t);
                        // 2) Bounce‑out on that eased value
                        float bounced = EaseOutBounce(easedIn);
                        // 3) Map to rotation (0 → maxRotation)
                        float angle = Mathf.Lerp(0f, -90, bounced);
                        obstacle.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
                    }, 1f, 2f)
                    .SetEase(Ease.Linear); // drive custom easing manually

                _hasAttacked = true;
                
            }
            
        }else if (other.CompareTag("Boss"))
        {
            // Assuming the boss has a method to handle being attacked
            var boss = other.GetComponent<BossController>();
            if (boss != null)
            {
                boss.TakeDamage();

                _hasAttacked = true;
                audioSource.Play();
            }
        }
    }
    
    // Helpers
    
    static float EaseInQuad(float t)
    {
        return t * t;
    }

    static float EaseOutBounce(float t)
    {
        if (t < 1f / 2.75f)
        {
            return 7.5625f * t * t;
        }
        else if (t < 2f / 2.75f)
        {
            t -= 1.5f / 2.75f;
            return 7.5625f * t * t + 0.75f;
        }
        else if (t < 2.5f / 2.75f)
        {
            t -= 2.25f / 2.75f;
            return 7.5625f * t * t + 0.9375f;
        }
        else
        {
            t -= 2.625f / 2.75f;
            return 7.5625f * t * t + 0.984375f;
        }
    }
}