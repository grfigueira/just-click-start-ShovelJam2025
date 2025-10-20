using System;
using Data;
using UnityEngine;

namespace Events
{
    [CreateAssetMenu(fileName = "UpgradeCollectedEvent", menuName = "Game/Events/Upgrade Collected Event", order = 1)]
    public class UpgradeCollectedEvent : ScriptableObject
    {
        // subscribers should register this
        public event Action<UpgradeData> OnCollected;
        
        // publishers call this to fire event
        public void Raise(UpgradeData data)
        {
            OnCollected?.Invoke(data);
        }

    }
}