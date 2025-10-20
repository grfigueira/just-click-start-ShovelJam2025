using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private CheckpointsEvents checkpointsEvents;
    private int _checkpointIndex;

    private void Start()
    {
        checkpointsEvents.RaiseCheckpointSubscribe(transform);
    }

    private void OnEnable()
    {
        checkpointsEvents.OnCheckpointSet += SetCheckpoint;
    }
    
    private void OnDisable()
    {
        checkpointsEvents.OnCheckpointSet -= SetCheckpoint;
    }
    
    private void SetCheckpoint(Transform checkpointTransform, int checkpointIndex)
    {
        if (checkpointTransform == transform)
        {
            _checkpointIndex = checkpointIndex;
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        checkpointsEvents.RaiseCheckpointReached(_checkpointIndex);
    }
}
