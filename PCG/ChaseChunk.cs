using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseChunk : MonoBehaviour
{
    private const float SCALE_FACTOR = 10f;

    [SerializeField] private float moveDistance;

    [SerializeField] private float chunkSize;

    public float distanceMoved;
    private bool isMoving;
    private float moveSpeed;

    private void Awake() {
        isMoving = true;
    }

    private void Update() {
        if(isMoving) {
            Vector2 toMove = Vector2.left * moveSpeed * Time.deltaTime;
            distanceMoved += toMove.magnitude;
            transform.Translate(toMove);
        }

        if(distanceMoved >= moveDistance) {
            Destroy(gameObject);
        }
    }

    public void ToggleMovement() {
        isMoving = !isMoving;
    }

    public float GetSize() {
        return chunkSize * SCALE_FACTOR * 0.99f;
    }

    public float GetDistanceMoved() { 
        return distanceMoved;
    }

    public void SetSpeed(float speed) { 
        moveSpeed = speed;
    }
}
