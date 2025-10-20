using System;
using System.Collections;
using System.Collections.Generic;
using Components;
using UnityEngine;

public class EnemyController : MonoBehaviour
{

    [Header("Movement Settings")] [SerializeField]
    private List<Transform> _patrolPoints;

    [Header("Stats")] [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float attackCooldown = 1f;
    
    [Header("SFX")]
    [SerializeField] private AudioClip attackClip;
    [SerializeField] private AudioClip deathClip;
    
    private SpriteRenderer _spriteRenderer;
    private AnimationsHandler _animationsHandler;

    private AudioSource _audioSource;

    
    private bool _isAttacking;
    private AttackHitbox _attackHitbox;
    private int _currentPatrolIndex;
    private bool _isDead;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animationsHandler = GetComponent<AnimationsHandler>();
        _attackHitbox = GetComponentInChildren<AttackHitbox>();
        _audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (_isAttacking || _patrolPoints.Count == 0 || _isDead) return;

        Vector2 targetPosition = _patrolPoints[_currentPatrolIndex].position;
        var distanceToTarget = Vector2.Distance(transform.position, targetPosition);

        if (distanceToTarget > 0.1f)
        {
            MoveEnemy(targetPosition);
            _animationsHandler.PlayRunAnimation(true);
        }
        else
        {
            _currentPatrolIndex = (_currentPatrolIndex + 1) % _patrolPoints.Count; // Move to the next patrol point
            _animationsHandler.PlayRunAnimation(false); // Stop running animation
        }
    }

    private void MoveEnemy(Vector2 targetPosition)
    {
        Vector2 direction = (targetPosition - (Vector2)transform.position).normalized;
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        _spriteRenderer.flipX = direction.x < 0;
    }

    private void OnDrawGizmos()
    {
        // draw circle around target position
        foreach (var patrolPoint in _patrolPoints)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(patrolPoint.position, 0.1f);
        }
    }
    
    public void TakeDamage()
    {
        _isDead = true;
        PlayDeathSound();
        StartCoroutine(LerpColorToRed(1));
        
        Invoke( nameof(Die), 2f); // Delay death for 1 seconds
        
    }
    
    private IEnumerator LerpColorToRed(float duration)
    {
        Color initialColor = _spriteRenderer.color;
        Color targetColor = Color.red;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            _spriteRenderer.color = Color.Lerp(initialColor, targetColor, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        _spriteRenderer.color = targetColor; // Ensure the final color is set
    }
    
    private void Die()
    {
        Destroy( gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isDead) return; // Ignore collisions if the enemy is dead
        if (!other.CompareTag("Player")) return;
        // Assuming the player has a method to take damage
        var player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage();
        }
    }

    public void EnableAttackHitbox()
    {
        _attackHitbox.EnableHitbox();
        
    }
    
    public void DisableAttackHitbox()
    {
        _attackHitbox.DisableHitbox();
    }
    
    public void Attack()
    {
        if(_isDead) return; // Prevent attacking if the enemy is dead
        _animationsHandler.PlayRunAnimation(false);
        _isAttacking = true;
        
        // Play attack animation
        _animationsHandler.PlayAttackAnimation();
        PlayAttackSound();
        
        //wait for the attack animation to finish before allowing another attack
        StartCoroutine(ResetAttackState());
    }

    private void PlayAttackSound()
    {
        if(_audioSource.isPlaying)
            _audioSource.Stop();
        
        _audioSource.clip = attackClip;
        _audioSource.Play();
    }

    private void PlayDeathSound()
    {
        if(_audioSource.isPlaying)
            _audioSource.Stop();
            
        if(_audioSource.loop)
            _audioSource.loop = false;
        
        _audioSource.clip = deathClip;
        _audioSource.Play();
    }

    private IEnumerator ResetAttackState()
    {
        yield return new WaitForSeconds(attackCooldown);
        _isAttacking = false;
        
    }
    
    public float GetCooldown()
    {
        return attackCooldown;
    }
}