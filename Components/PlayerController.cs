using System;
using System.Collections;
using DG.Tweening;
using System.Collections.Generic;
using Domain;
using Events;
using UnityEngine;
using UnityEngine.Serialization;

namespace Components
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private bool drawDebugGizmos = false;

        [Header("Event Channels")] [SerializeField]
        private ColliderEvents colliderEvents;

        [Header("Stats")]
        public float moveSpeed = 5f;
        public float climbSpeed = 50f;
        public float jumpForce = 7f;
        public int maxHealth = 5;

        [Header("Projectile Attack")] [SerializeField]
        private GameObject projectilePrefab;

        [SerializeField] private float attackRange = 1f;

        [Header("Collision Checkers")] [SerializeField]
        private Transform groundCheckPoint;
        
        [SerializeField] private float groundCheckRadius = 0.1f;
        
        [Header("Sound")] 
        [SerializeField] private AudioClip jumpSfx;
        [SerializeField] private AudioClip deathSfx;

        [HideInInspector] public bool isOverLadder = false;
        [HideInInspector] public bool hasUseLadderSince = false;

        [HideInInspector] public bool canMoveLeft = false;
        [HideInInspector] public bool canMoveRight = false;
        [HideInInspector] public bool canJump = false;
        [HideInInspector] public bool canAttack = false;

        [Header("Addon Sprites")] [SerializeField]
        private GameObject interactButtonPrompt;

        private AnimationsHandler _animationsHandler;

        [Header("Checkpoints")] [SerializeField]
        private CheckpointManager checkpointManager;

        Rigidbody2D _rb;

        private bool _isGrounded;

        private Action _enableInteractPrompt;
        private Action _disableInteractPrompt;

        private SpriteRenderer _spriteRenderer;
        private AudioSource _audioSource;

        private float _lastVerticalPosition;
        private bool _isDead;
        private bool _isAttacking;
        private bool _attackOnCooldown;
        private int _health;
        private bool _hasControl = true;

        
#if UNITY_EDITOR
        private bool _noclipEnabled;
        private float _originalGravityScale;
        private RigidbodyType2D _originalBodyType;
        private Collider2D[] _colliders;
        private bool[] _originalColliderStates;
        [SerializeField] private float noclipSpeed = 15f;
#endif

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();

            _enableInteractPrompt = () => SetInteractPrompt(true);
            _disableInteractPrompt = () => SetInteractPrompt(false);

            _spriteRenderer = GetComponent<SpriteRenderer>();
            _animationsHandler = GetComponent<AnimationsHandler>();
            
            _audioSource = GetComponent<AudioSource>();
            
            _health = maxHealth;
            UIHealthManager.Instance.SetHealth(_health);
        }

        void Start()
        {
            _disableInteractPrompt.Invoke();

            // Enable currently owned upgrades
            IUpgrade[] upgrades = GetComponentsInChildren<IUpgrade>();
            foreach (var upgrade in upgrades)
            {
                upgrade.Enable();
            }

            _lastVerticalPosition = _rb.velocity.y;
        }

        private void OnEnable()
        {
            colliderEvents.HasCollidersInRange += _enableInteractPrompt;
            colliderEvents.NoCollidersInRange += _disableInteractPrompt;
        }

        private void OnDisable()
        {
            colliderEvents.HasCollidersInRange -= _enableInteractPrompt;
            colliderEvents.NoCollidersInRange -= _disableInteractPrompt;
        }

        void Update()
        {
            if (_isDead || _isAttacking)
            {
                //stop player movement if player is dead
                _rb.velocity = Vector2.zero; // Stop player movement

                return; // Skip update if player is dead
            }
            
            if(_hasControl)
            {
                HandleMovement();
            }
            HandleJump();
            HandleAttack();
             HandleLadderClimb();
#if UNITY_EDITOR
            // Toggle noclip with 'N'
            if (Input.GetKeyDown(KeyCode.N))
            {
                ToggleNoclip();
            }

            // When noclip is enabled, allow free movement and skip other logic
            if (_noclipEnabled)
            {
                float h = Input.GetAxisRaw("Horizontal");
                float v = Input.GetAxisRaw("Vertical");
                _rb.velocity = new Vector2(h * noclipSpeed, v * noclipSpeed);
                return;
            }
#endif
        }

        public void SetHasControl(bool value)
        {
            _hasControl = value;
        }
        
        public void ToggleHasControl()
        {
            _hasControl = !_hasControl;
        }

        private void HandleLadderClimb()
        {
            if (!isOverLadder)
            {
                return;
            }

            var v = Input.GetAxisRaw("Vertical");

            if (v != 0)
            {
                hasUseLadderSince = true;
                _rb.velocity = new Vector2(_rb.velocity.x, v * climbSpeed);
            }
            else if(hasUseLadderSince)
            {
                _rb.velocity = new Vector2(_rb.velocity.x, 0f);
            }
        }

        private void FixedUpdate()
        {
         
            var collider = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius,
                LayerMask.GetMask("Ground", "Detachable"));
            
            _isGrounded = collider != null;
            
            //if collider layer is detachable, check if it is attached
            if (collider != null && collider.gameObject.layer == LayerMask.NameToLayer("Detachable"))
            {
                // Check if the detachable object is attached
                var detachable = collider.GetComponent<DetachableCollider>();
                if (detachable != null && !detachable.IsAttached)
                {
                    _isGrounded = false; // Not grounded if the detachable object is not attached
                    //return;
                }
            } 
            
            
            

            if (_isDead) return; // Skip update if player is dead 

            //Check if player is falling
            _animationsHandler.PlayFallAnimation(_rb.velocity.y < _lastVerticalPosition);
            _lastVerticalPosition = _rb.velocity.y;
        }

        private void HandleMovement()
        {
            float h = Input.GetAxisRaw("Horizontal");

            if (h < 0 && !canMoveLeft) h = 0;
            if (h > 0 && !canMoveRight) h = 0;

            // Move the player
            _rb.velocity = new Vector2(h * moveSpeed, _rb.velocity.y);

            _animationsHandler.PlayRunAnimation(h != 0);

            // Flip the sprite based on direction
            if (h != 0)
            {
                _spriteRenderer.flipX = h < 0;
            }
        }

        private void HandleJump()
        {
            if (!canJump || !_isGrounded || _isAttacking) return;
            if (Input.GetButtonDown("Jump"))
            {
                _rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                _animationsHandler.PlayJumpAnimation();
                PlaySound(jumpSfx);
            }
        }

        private void HandleAttack()
        {
            if (!canAttack || !_isGrounded || _attackOnCooldown) return;

            //_isAttacking = true;

            if (Input.GetButtonDown("Fire3"))
            {
                _animationsHandler.PlayAttackAnimation();
                _attackOnCooldown = true;

                 // Depending on the sprite direction, spawn the projectile prefab in front
                Vector2 spawnPosition = (Vector2)transform.position; // +
                //(_spriteRenderer.flipX ? Vector2.left : Vector2.right) * attackRange;
                if (projectilePrefab != null)
                {
                    GameObject projectile =
                        Instantiate(projectilePrefab, spawnPosition, Quaternion.identity, transform);

                    projectile.transform.DOPunchPosition(
                            _spriteRenderer.flipX ? Vector2.left * attackRange : Vector2.right * attackRange, 0.5f, 3,
                            .4f)
                        .SetEase(Ease.OutQuad);

                    //destroy the projectile after 2 seconds
                    Destroy(projectile, .7f);
                    Invoke(nameof(StopAttacking), 1f); // Stop attacking after 0.5 seconds
                    StartCoroutine(AttackCooldown()); // Start cooldown coroutine
                }else
                {
                    Debug.LogWarning("Projectile prefab is not assigned in PlayerController.");
                }
            }
        }

        private IEnumerator AttackCooldown()
        {
            yield return new WaitForSeconds(2f); // Cooldown duration
            _attackOnCooldown = false;
        }

        private void StopAttacking()
        {
            _isAttacking = false;
        }

        private void SetInteractPrompt(bool bIsActive)
        {
            if (interactButtonPrompt != null)
            {
                interactButtonPrompt.SetActive(bIsActive);
            }
            else
            {
                Debug.LogWarning("InteractButtonPrompt is not assigned in PlayerController.");
            }
        }

        public void PlayPickUpItemAnimation()
        {
            _animationsHandler.PickUpItem();
        }

        public void PlayPlaceItemAnimation()
        {
            _animationsHandler.PlaceItem();
        }

        private void OnDrawGizmos()
        {
            if (!drawDebugGizmos) return;

            // Ground check
            if (Application.isPlaying)
                Gizmos.color = _isGrounded ? Color.green : Color.red;
            else
                Gizmos.color = Color.yellow; // Default color in edit mode

            Gizmos.DrawWireSphere(groundCheckPoint.position, groundCheckRadius);
        }

        public void TakeDamage()
        {
            if(_isDead) return; // Prevent taking damage if already dead
            _isDead = true;

            // Play death animation
            _animationsHandler.PlayDeathAnimation();
            PlaySound(deathSfx);

            //Respawn player in the checkpoint
            Invoke(nameof(RevivePlayer), 1f); // Delay revival for 1 seconds
        }
        
        public void RestoreHealth()
        {
            if (_health < maxHealth)
            {
                _health++;
                UIHealthManager.Instance.AddHealth();
            }
        }

        #if UNITY_EDITOR
        /// <summary>
        /// Toggles noclip mode: disables collisions and gravity, enables free movement.
        /// </summary>
        private void ToggleNoclip()
        {
            _noclipEnabled = !_noclipEnabled;

            if (_noclipEnabled)
            {
                // Store original physics settings
                _originalGravityScale = _rb.gravityScale;
                _originalBodyType = _rb.bodyType;

                // Disable all colliders
                _colliders = GetComponentsInChildren<Collider2D>();
                _originalColliderStates = new bool[_colliders.Length];
                for (int i = 0; i < _colliders.Length; i++)
                {
                    _originalColliderStates[i] = _colliders[i].enabled;
                    _colliders[i].enabled = false;
                }

                // Disable gravity and set kinematic
                _rb.gravityScale = 0f;
                _rb.bodyType = RigidbodyType2D.Kinematic;

                Debug.Log("Noclip enabled");
            }
            else
            {
                // Restore colliders
                for (int i = 0; i < _colliders.Length; i++)
                {
                    _colliders[i].enabled = _originalColliderStates[i];
                }

                // Restore physics settings
                _rb.gravityScale = _originalGravityScale;
                _rb.bodyType = _originalBodyType;

                Debug.Log("Noclip disabled");
            }
        }
#endif


        private void RevivePlayer()
        {
            _health--;
            UIHealthManager.Instance.TakeDamage();
            if (_health <= 0)
            {
                _animationsHandler.PlayDeathAnimation();
                Invoke(nameof(GameOver), 1f); 
                return;
            }
            
            _animationsHandler.ResetAnimations();

            // Reset animations
            _animationsHandler.PlayRunAnimation(false);

            // Reset player position to the last checkpoint
            var checkpoint = checkpointManager.GetCurrentCheckpoint();

            transform.position = checkpoint.position;
            _rb.velocity = Vector2.zero; // Reset velocity


            // Enable sprite renderer to simulate revival
            _spriteRenderer.enabled = true;

            // Play revive animation
            _animationsHandler.PlayReviveAnimation();

            _isDead = false;

            ChaseManager.Instance.ClearGenerators();
            _hasControl = true;
        }
        
        private void GameOver()
        {
            _isDead = true;
            
           Gamemanager.Instance.ShowGameOverPanel();
        }
        
        private void PlaySound(AudioClip clip)
        {
            _audioSource.PlayOneShot(clip);
        }
    } 
    
}