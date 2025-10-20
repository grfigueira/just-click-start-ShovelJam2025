using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
  
    [Header("Checkpoint Settings")]
    [SerializeField] private CheckpointsEvents checkpointsEvents;
    
    private List<Transform> checkpoints;

    private int _currentCheckpointIndex ;
    
    private void Awake()
    {
        checkpoints = new List<Transform>();
        _currentCheckpointIndex = 0; // Set initial checkpoint to the first one
    }

    private void OnEnable()
    {
        checkpointsEvents.OnCheckpointReached += HandleCheckpointReached;
        checkpointsEvents.OnCheckpointSubscribe += HandleCheckpointSubscribe;
    }
    
    private void OnDisable()
    {
        checkpointsEvents.OnCheckpointReached -= HandleCheckpointReached;
        checkpointsEvents.OnCheckpointSubscribe -= HandleCheckpointSubscribe;
    }
    
    private void HandleCheckpointReached(int checkpointIndex)
    {
        if (checkpointIndex < 0 || checkpointIndex >= checkpoints.Count)
        {
            return;
        }

        _currentCheckpointIndex = checkpointIndex;
        
    }
    
    private void HandleCheckpointSubscribe(Transform checkpointTransform)
    {
        
        if (!checkpoints.Contains(checkpointTransform))
        {
            checkpoints.Add(checkpointTransform);
            //invoke checkpoint set event
            checkpointsEvents.RaiseCheckpointSet(checkpointTransform, checkpoints.Count - 1);
        }
    }

    public Transform GetCurrentCheckpoint()
    {
        return checkpoints[_currentCheckpointIndex];
    }
}
