using System;
using UnityEngine;
using Domain;

namespace Components
{
    public class MoveLeftUpgrade : MonoBehaviour, IUpgrade
    {
        private PlayerController _player;

        private void Awake()
        {
            _player = GetComponentInParent<PlayerController>();
        }

        public void Enable()
        {
            _player.canMoveLeft= true;
        }

    }
}