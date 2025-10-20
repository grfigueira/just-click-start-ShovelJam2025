using UnityEngine;

namespace Components
{
    public class SmoothCamera : MonoBehaviour
    {
        [SerializeField]
        private Transform player;

        [SerializeField]
        private float smoothTime = 0.2f;

        private Vector3 _velocity = Vector3.zero;

        /*
        void LateUpdate()
        {
            if (player == null) return;

            Vector3 targetPos = new Vector3(player.position.x, player.position.y, transform.position.z);
            transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref _velocity, smoothTime);
        }
        */
        void LateUpdate()
        {
            Vector3 target = new Vector3(player.position.x, player.position.y, transform.position.z);
            Vector3 smooth = Vector3.SmoothDamp(transform.position, target, ref _velocity, smoothTime);

            // Snap to pixels
            float ppu = 64f;  
            smooth.x = Mathf.Round(smooth.x * ppu) / ppu;
            smooth.y = Mathf.Round(smooth.y * ppu) / ppu;

            transform.position = smooth;
        }

    }
}