using System.Collections;
using System.Collections.Generic;
using Components;
using Domain;
using UnityEngine;

public class AttackUpgrade : MonoBehaviour, IUpgrade
{
    private PlayerController _player;

    private void Awake()
    {
        _player = GetComponentInParent<PlayerController>();
    }

    public void Enable()
    {
        _player.canAttack = true;
    }
}
