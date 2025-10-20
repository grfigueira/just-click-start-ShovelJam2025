using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Events
{
    [CreateAssetMenu(fileName = "ArtUpgradeEvent", menuName = "Game/Events/Art Upgrade Event", order = 1)]
    public class ArtUpgradeEvent : ScriptableObject 
    {
        
        public event Action OnArtUpgrade;
        
        public void Raise()
        {
            OnArtUpgrade?.Invoke();
        }
    }
}