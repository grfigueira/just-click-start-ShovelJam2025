using System;
using UnityEngine;


[CreateAssetMenu(fileName = "CheckpointsEvents", menuName = "Game/Events/Checkpoint Events" , order = 1)]
public class CheckpointsEvents : ScriptableObject
{
   public Action<int> OnCheckpointReached;
   public Action<Transform> OnCheckpointSubscribe;
   public Action<Transform, int> OnCheckpointSet;
   
   
   public void RaiseCheckpointReached(int checkpointIndex)
   {
      OnCheckpointReached?.Invoke(checkpointIndex);
   }
   
   public void RaiseCheckpointSubscribe(Transform checkpointTransform)
   {
      OnCheckpointSubscribe?.Invoke(checkpointTransform);
   }
   
   public void RaiseCheckpointSet(Transform transform, int checkpointIndex)
   {
      OnCheckpointSet?.Invoke(transform,checkpointIndex);
   }
}
