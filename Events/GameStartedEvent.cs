using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Events
{
    [CreateAssetMenu(fileName = "GameStartedEvent", menuName = "Game/Events/Game Started Event", order = 1)]
    public class GameStartedEvent : ScriptableObject
    {
        public event Action OnGameStarted;

        public void RaiseGameStarted()
        {
            OnGameStarted?.Invoke();
        }
    }
}