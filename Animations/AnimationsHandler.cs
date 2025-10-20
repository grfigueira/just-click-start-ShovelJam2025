using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationsHandler : MonoBehaviour, IAnimator
{
    private static readonly int Running = Animator.StringToHash("Running");
    private static readonly int Jump = Animator.StringToHash("Jump");
    private static readonly int Falling = Animator.StringToHash("Falling");
    private static readonly int Attack = Animator.StringToHash("Attack");
    private static readonly int Attack2 = Animator.StringToHash("Attack2");
    private static readonly int Death = Animator.StringToHash("Death");
    private static readonly int Revive = Animator.StringToHash("Revive");
    private static readonly int Item = Animator.StringToHash("PlaceItem");
    private static readonly int PickUp = Animator.StringToHash("PickUp");

    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        if (_animator == null)
        {
            Debug.LogError("Animator component not found on the GameObject.");
        }
    }

    public void PlayRunAnimation(bool isRunning)
    {
        _animator.SetBool(Running, isRunning);
    }

    public void PlayJumpAnimation()
    {
        
        // Reset the falling state to ensure that the jump animation plays correctly
        _animator.SetBool(Falling, false);
        
        _animator.SetTrigger(Jump);
    }

    public void PlayFallAnimation(bool isFalling)
    {
        
        // If the player is falling, we want to ensure that the jump animation is not playing
        if (isFalling)
        {
            _animator.ResetTrigger(Jump);
        }
        
        _animator.SetBool(Falling, isFalling);
    }

    public void PlayAttackAnimation()
    {
        _animator.SetTrigger(Attack);
    }

    public void PlayAttack2Animation()
    {
        _animator.SetTrigger(Attack2);
    }

    public void PlayDeathAnimation()
    {
        
        // Resets to idle state before playing death animation
        ResetAnimations();
        // Play the death animation
        _animator.SetTrigger(Death);
    }

    public void PlayReviveAnimation()
    {
        _animator.SetTrigger(Revive);
    }

    public void PickUpItem()
    {
        _animator.SetTrigger(PickUp);
    }

    public void PlaceItem()
    {
        _animator.SetTrigger(Item);
    }

    public void ResetAnimations()
    {
        // Reset all animation states to their defaults
        _animator.SetBool(Running, false);
        _animator.SetBool(Falling, false);
        _animator.ResetTrigger(Jump);
        _animator.ResetTrigger(Attack);
        _animator.ResetTrigger(Death);
        _animator.ResetTrigger(Revive);
        _animator.ResetTrigger(Item);
        _animator.ResetTrigger(PickUp);

    }
}
