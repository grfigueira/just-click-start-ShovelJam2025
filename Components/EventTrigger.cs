using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Components
{
    public class EventTrigger : MonoBehaviour
    {
        [SerializeField] private UnityEvent onTriggerEnter;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<PlayerController>(out _))
            {
                onTriggerEnter?.Invoke();
                Debug.Log("Event Triggered: " + gameObject.name);
                Destroy(gameObject);
            }
        }
    }
}