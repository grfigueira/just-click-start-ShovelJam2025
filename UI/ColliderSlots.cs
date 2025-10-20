using System;
using System.Collections;
using System.Collections.Generic;
using Events;
using UnityEngine;

namespace UI 
{
    public class ColliderSlots : MonoBehaviour
    {
        [Header("Event Channels")]
        [SerializeField] private ColliderEvents colliderEvents;
        
        [SerializeField] private GameObject[] wireframeSlots;
        
        int _currentColliderCount = 0;

        private void OnEnable()
        {
            colliderEvents.OnColliderPickedUp += UpdateWireframeSlots;
            colliderEvents.OnPlacingCollider += RemoveOneCollider;
        }
        
        private void OnDisable()
        {
            colliderEvents.OnColliderPickedUp -= UpdateWireframeSlots;
            colliderEvents.OnPlacingCollider -= RemoveOneCollider;
        }
        
        private void RemoveOneCollider()
        {
            
            _currentColliderCount = Mathf.Max(0, _currentColliderCount - 1);
            UpdateWireframeSlots(_currentColliderCount);
        }
        
        private void UpdateWireframeSlots(int newCount)
        {
            _currentColliderCount = newCount;
            for (int i = 0; i < wireframeSlots.Length; i++)
            {
                wireframeSlots[i].SetActive(i < newCount);
            }
        }
    }
}