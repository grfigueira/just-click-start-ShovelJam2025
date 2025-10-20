using System;
using UnityEngine;
using Domain;

namespace Components
{
    public class MoveRightUpgrade : MonoBehaviour, IUpgrade
    {
        private PlayerController _player;

        private void Awake()
        {
            _player = GetComponentInParent<PlayerController>();
        }

        public void Enable()
        {
            _player.canMoveRight = true;
        }

    }
}