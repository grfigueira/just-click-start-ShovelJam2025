using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Events
{
    [CreateAssetMenu(fileName = "ColliderEvents", menuName = "Game/Events/Collider Events", order = 1)]
    public class ColliderEvents : ScriptableObject
    {
        public event Action<int> OnColliderPickedUp;
        public event Action OnPlacingCollider;
        public event Action HasCollidersInRange;
        public event Action NoCollidersInRange;
        
        public void RaiseColliderPickedUp(int newCount)
        {
            OnColliderPickedUp?.Invoke(newCount);
        }
        
        public void RaisePlacingCollider()
        {
            OnPlacingCollider?.Invoke();
        }

        public void RaiseHasCollidersInRange()
        {
            HasCollidersInRange?.Invoke();
        }

        public void RaiseNoCollidersInRange()
        {
            NoCollidersInRange?.Invoke();
        }
    }
}