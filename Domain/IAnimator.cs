using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IAnimator
{

    public void PlayRunAnimation(bool isRunning);
    
    public void PlayJumpAnimation();
    
    public void PlayFallAnimation(bool isFalling);
    
    public void PlayAttackAnimation();
    
    public void PlayAttack2Animation();

    public void PlayDeathAnimation();
    
    public void PlayReviveAnimation();

    public void PickUpItem();
    
    public void PlaceItem();
}
