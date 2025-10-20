using System;
using System.Collections;
using System.Collections.Generic;
using Components;
using DG.Tweening;
using UnityEngine;

public class BossController : MonoBehaviour
{
    [Header("Movement Settings")] [SerializeField]
    private Transform _leftPatrolPoint;
    [SerializeField] private Transform _rightPatrolPoint;

    [Header("Stats")] [SerializeField] private float moveSpeed = 30f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private int maxHealth = 5;
    
    [Header("Projectiles")]
    [SerializeField] private GameObject lightProjectilePrefab;
    [SerializeField] private GameObject settingsProjectilePrefab;

    [Header("Audio")] 
    [SerializeField] private AudioClip hurtSfx;
    [SerializeField] private AudioClip attack1Sfx;
    [SerializeField] private AudioClip attack2Sfx;
    
    private bool _currentOnRight;
    private SpriteRenderer _spriteRenderer;

    private EnemyState _currentState;
    private Animator _animator;
    private int _currentHealth;
    
    private static readonly int Running = Animator.StringToHash("Running");
    private static readonly int Attack = Animator.StringToHash("Attack");
    private static readonly int Attack2 = Animator.StringToHash("Attack2");
    private static readonly int Hurt = Animator.StringToHash("Hurt");
    private static readonly int Death = Animator.StringToHash("Death");
    
    private AudioSource _audioSrc;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _audioSrc = GetComponent<AudioSource>();
        
        _currentOnRight = true; // Start on the right side
        _currentHealth = maxHealth;
        CalculateNewState();
    }


    private void SwitchState()
    {
       
        //_currentState = newState;

        switch (_currentState)
        {
            case EnemyState.Idle:
                Debug.Log("Switching to Idle State");
                CalculateNewState();
                break;
            case EnemyState.Patrol:
                
                // Get a new patrol point and DOmove to it
                if (_leftPatrolPoint == null || _rightPatrolPoint == null)
                {
                    Debug.LogError("Patrol points are not set.");
                    return;
                }
                Vector2 targetPosition = _currentOnRight 
                    ? _leftPatrolPoint.position 
                    : _rightPatrolPoint.position;
                
                // Set running animation
                _animator.SetBool(Running, true);
                
                transform.DOMove( targetPosition, 2)
                    .SetEase(Ease.Linear)
                    .OnComplete(() =>
                    {
                        // Switch patrol point
                        _currentOnRight = !_currentOnRight;
                        // Flip sprite based on direction
                        _spriteRenderer.flipX = _currentOnRight;
                        // Stop running animation
                        _animator.SetBool(Running, false);
                        CalculateNewState();
                    });
                
                break;
            case EnemyState.Attack:
                
                // Play attack animation
                _animator.SetBool(Attack, true);
                
               Invoke(nameof(CreateLightProjectile), 1f);
                
                
                break;
            case EnemyState.Attack2:
                
                _animator.SetBool(Attack2, true);
                
                //Invoke(nameof(CreateSkipProjectile), 1f);
                StartCoroutine( CreateSkipProjectile());
                break;
            case EnemyState.Dead:
                
                break;
        }
    }

    private void CalculateNewState()
    {
        //Generate Random number between 1 and 3
        // If the number is 1, switch to attack state
        int randomNumber = UnityEngine.Random.Range(1, 4);
        
        //Generate random time between 0.25 and 2
        float randomTime = UnityEngine.Random.Range(0.25f, 2f);

        switch (randomNumber)
        {
            case 1:
                _currentState = EnemyState.Attack;
                InvokeState(randomTime);
                break;
            case 2:
                _currentState = EnemyState.Attack2;
                InvokeState(randomTime);
                break;
            case 3:
                _currentState = EnemyState.Patrol;
                InvokeState(randomTime);
                break;
            default:
                Debug.LogWarning("Unexpected random number: " + randomNumber);
                break;
        }
    }
    
    public void TakeDamage()
    {
        
        _currentHealth--;
        
        if (_currentHealth <= 0)
        {
            _currentState = EnemyState.Dead;
            _animator.SetBool(Running, false);
            _animator.SetTrigger(Death);
            // Optionally, you can destroy the enemy after a delay
            Invoke(nameof(Die), 2f); // Delay death for 2 seconds
        }else
        {
            _animator.SetTrigger(Hurt);
            _audioSrc.clip = hurtSfx;
            _audioSrc.Play();
            // Change color to red for a brief moment then revert back
            StartCoroutine(LerpColorToRed(0.5f));
            
        }
        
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
        
        StartCoroutine( LerpColorToWhite(0.5f)); // Revert back to white after a short delay
        
    }
    
    private IEnumerator LerpColorToWhite(float duration)
    {
        Color initialColor = _spriteRenderer.color;
        Color targetColor = Color.white;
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
        Destroy(gameObject);
        Gamemanager.Instance.ShowWinPanel();
    }
    
    private void InvokeState(float duration)
    {
        // Wait a bit before switching to patrol
       Invoke(nameof(SwitchState), duration);
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
       
        if (!other.CompareTag("Player")) return;
        // Assuming the player has a method to take damage
        var player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage();
        }
    }

    private IEnumerator CreateSkipProjectile()
    {
        yield return new WaitForSeconds(1f);
        
        //create a random number between 3 and 7
        var randomNumber = UnityEngine.Random.Range(3, 8);
        
        _audioSrc.clip = attack1Sfx;
        _audioSrc.Play();
        
        while (randomNumber  > 0)
        {
            // Create a settings projectile
            var projectilePosition = transform.position ;
            var settingsProjectile = Instantiate(settingsProjectilePrefab, projectilePosition, Quaternion.identity);
            
            //Rotate skip projectile sprite based on direction
            settingsProjectile.GetComponent<SpriteRenderer>().flipX = _currentOnRight;
            
            // Set the direction of the projectile based on the current facing direction
            var hitbox = settingsProjectile.GetComponentInChildren<AttackHitbox>();
            
            hitbox.EnableHitbox();
            
            // Set the projectile's rotation to face the direction
            //settingsProjectile.transform.rotation = Quaternion.Euler(0, 0, _currentOnRight ? 180 : 0);
            
           var projectileEndPos = _currentOnRight? _leftPatrolPoint.position : _rightPatrolPoint.position;
           
           //generate random number between -10 and 10 to add to the position y
              float randomY = UnityEngine.Random.Range(-10f, 10f);
              projectileEndPos.y += randomY;
           
           //create a random between 1 and 4 
           int rng = UnityEngine.Random.Range(1, 5);
            
            settingsProjectile.transform.DOMove( projectileEndPos, rng)
                .SetEase(Ease.Linear);
            
            //Get animator and set running to true
            settingsProjectile.GetComponent<Animator>().SetBool(Running, true);
            
            // Destroy the projectile after 3 seconds
            Destroy(settingsProjectile, rng + 0.5f);
            
            randomNumber--;
            
            yield return new WaitForSeconds(0.5f); // Wait before creating the next projectile
        }
        
        // Stop attack animation
        _animator.SetBool(Attack2, false);
        
        CalculateNewState();
    }
    
    private void CreateLightProjectile()
    {
        var projectilePosition = transform.position + new Vector3(0, 10f, 0) ;
        
        // Create a light projectile
        var lightProjectile = Instantiate(lightProjectilePrefab, projectilePosition, Quaternion.identity);

        _audioSrc.clip = attack2Sfx;
        _audioSrc.Play();
        
        // Set the direction of the projectile based on the current facing direction
        var hitbox = lightProjectile.GetComponentInChildren<AttackHitbox>();
        
        hitbox.EnableHitbox();
        
        
        // Set the projectile's rotation to face the direction
        lightProjectile.transform.rotation = Quaternion.Euler(0, 0, _currentOnRight ? 180 : 0);
        
        // Set the speed of the projectile
        //lightProjectile.GetComponent<Rigidbody2D>().velocity = direction * 10f;
        
        //create a random between 1 and 4 
        int randomNumber = UnityEngine.Random.Range(1, 5);
        
        // Destroy the projectile after 3 seconds
        Destroy(lightProjectile, randomNumber);
        Invoke( nameof(ResetAttackAnimation), randomNumber);
        
        // Stop attack animation
        //_animator.SetBool(Attack, false);
    }

    private void ResetAttackAnimation()
    {
        _animator.SetBool(Attack, false);
        CalculateNewState();
    }
    
    
}

public enum EnemyState
{
    Idle,
    Patrol,
    Attack,
    Attack2,
    Dead
}
