using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Events;

namespace Components.Colliders
{
    public class ColliderCollector : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private PlayerController player;
        [SerializeField] private FingerPointer fingerPointer;
        [SerializeField] private AudioClip sfxPlace;
        [SerializeField] private AudioClip sfxPickUp;

        [SerializeField] private ColliderEvents colliderEvents;
        [SerializeField] private GameObject placerPromptAndPointer;

        [Header("Settings")] [SerializeField] private float detachableColliderRange = 5f;
        [SerializeField] private int holderCapacity = 3;
        [SerializeField] private LayerMask detachableLayer;


        // FIFO list of colliders currently in range
        private LinkedList<DetachableCollider> _inRange;

        private int _currentHeldColliders = 0;

        private bool _hadAnyInRange;
        private bool _hasAttached;

        private DetachableCollider _closestDetachedCollider;

        private void Awake()
        {
            _inRange = new LinkedList<DetachableCollider>();
        }

        private void Update()
        {
            // ===== Place Collider =====
            
            bool canPlaceCollider = _currentHeldColliders > 0 && _closestDetachedCollider != null;
            
            if (Input.GetButtonDown("InteractSecondary") && canPlaceCollider )
            {
                PlaceCollider();    
            }
            // ===== Take Collider =====
            else if (Input.GetButtonDown("Interact") && _inRange.Count > 0)
            {
                TakeCollider();
            }


        }
        
        public void ClearHeldColliders()
        {
            _currentHeldColliders = 0;
            colliderEvents.RaiseColliderPickedUp(_currentHeldColliders);
            _closestDetachedCollider = null;
            placerPromptAndPointer.SetActive(false);
            _inRange.Clear();
            _hadAnyInRange = false;
        }
        
        private void TakeCollider()
        {
            // dequeue the oldest collider
            DetachableCollider dc = _inRange.FirstOrDefault(x => x.IsAttached);
            if (dc == null)
            {
                return;
            }
            
            Ladder ladder = dc.GetComponent<Ladder>();
            if (ladder != null)
            {
                PlayerController pc = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
                if (pc != null && pc.isOverLadder)
                {
                    Debug.LogWarning("CAN'T PICK UP LADDER WHILE ON IT");
                Debug.LogWarning($"pc is null {pc == null} ladder IsUsable: {ladder.IsUsable}, isOverLadder: {pc.isOverLadder}");
                    return;
                }
                Debug.LogWarning($"pc is null {pc == null} ladder IsUsable: {ladder.IsUsable}, isOverLadder: {pc.isOverLadder}");
            }
            
            _inRange.Remove(dc);
            dc.Detach(player.transform);

            // store it in holder 
            if (_currentHeldColliders >= holderCapacity)
            {
                Debug.LogWarning("Holder is full, cannot pick up more colliders.");
                return;
            }

            _currentHeldColliders++;
            colliderEvents.RaiseColliderPickedUp(_currentHeldColliders);

            GameObject tempAudio = new GameObject("TempAudio");
            AudioSource tempSource = tempAudio.AddComponent<AudioSource>();
            tempSource.clip = sfxPickUp;
            tempSource.Play();
            Destroy(tempAudio, sfxPickUp.length);

            // if that removal emptied the list, fire the “no more” event immediately
            if (_inRange.Count == 0 && _hadAnyInRange)
            {
                colliderEvents.RaiseNoCollidersInRange();
                _hadAnyInRange = false;
            }

            //Play pickup animation
            player.PlayPickUpItemAnimation();
        }

        private void PlaceCollider()
        {
            placerPromptAndPointer.SetActive(false);
            
            _currentHeldColliders--;
            colliderEvents.RaisePlacingCollider();
            
            _closestDetachedCollider.Attach(player.transform);
            _closestDetachedCollider = null;
            
            GameObject tempAudio = new GameObject("TempAudio");
            AudioSource tempSource = tempAudio.AddComponent<AudioSource>();
            tempSource.clip = sfxPlace;
            tempSource.Play();
            Destroy(tempAudio, sfxPlace.length);
            
        }

        private void FixedUpdate()
        {
            // find all detachable colliders in range
            var hits = Physics2D.OverlapCircleAll(
                player.transform.position,
                detachableColliderRange,
                detachableLayer
            );

            // Build a set of the ones we actually hit:
            var hitSet = new HashSet<DetachableCollider>();
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<DetachableCollider>(out var dc))
                {
                    if (!dc.IsAttached && (_closestDetachedCollider == null ||
                                           Vector2.Distance(player.transform.position, dc.transform.position) <
                                           Vector2.Distance(player.transform.position,
                                               _closestDetachedCollider.transform.position)))
                    {
                        _closestDetachedCollider = dc;
                        if (_currentHeldColliders > 0)
                        {
                            placerPromptAndPointer.SetActive(true);
                            fingerPointer.UpdateTarget(dc.transform);
                            
                        }
                    }

                    hitSet.Add(dc);
                    // If newly in range, enqueue it
                    if (!_inRange.Contains(dc))
                    {
                        _inRange.AddLast(dc);
                    }
                }
            }

            _hasAttached = false;
            for (var node = _inRange.First; node != null;)
            {
                var next = node.Next;
                if (!hitSet.Contains(node.Value))
                {
                    _inRange.Remove(node);
                    if (_closestDetachedCollider == node.Value)
                    {
                        _closestDetachedCollider = null;
                        placerPromptAndPointer.SetActive(false);
                    }
                }
                if(node.Value.IsAttached)
                {
                    _hasAttached = true;
                }

                node = next;
            }

            // 3) Fire the Has/No events only on actual 0 1 transitions
            bool nowAny = _inRange.Count > 0;
            if (nowAny && !_hadAnyInRange)
            {
                colliderEvents.RaiseHasCollidersInRange();
            }
            else if ((!nowAny && _hadAnyInRange) || !_hasAttached)
            {
                colliderEvents.RaiseNoCollidersInRange();
            }

            _hadAnyInRange = nowAny;
        }

        private void OnDrawGizmos()
        {
            if (player != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(player.transform.position, detachableColliderRange);
            }
        }
    }
}