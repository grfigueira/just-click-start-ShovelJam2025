using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeRun : MonoBehaviour
{
    [Header("Movement Settings")] [SerializeField]
    private List<Transform> _patrolPoints;
    [SerializeField]private Transform _targetStopTransform;
    [Header("Stats")] [SerializeField] private float moveSpeed = 2f;
    private int _currentPatrolIndex;
    
    private bool stopPatrol = false;
    private bool stopMovement = true;
    
    // Update is called once per frame
    void Update()
    {
        if(stopMovement) return;
        if (_patrolPoints.Count == 0 ) return;

        Vector2 targetPosition = _patrolPoints[_currentPatrolIndex].position;
        var distanceToTarget = Vector2.Distance(transform.position, targetPosition);

        if (distanceToTarget > 0.1f)
        {
            MoveEnemy(targetPosition);
        }
        else
        {
            //if stop patrol, stop the movement only when the enemy reaches the target _targetStopTransform
            if (stopPatrol && _targetStopTransform != null && Vector2.Distance(transform.position, _targetStopTransform.position) < 0.1f)
            {
                stopMovement = true;
                return; // Stop moving if we are supposed to stop patrol
            }
            
            
            _currentPatrolIndex = (_currentPatrolIndex + 1) % _patrolPoints.Count; // Move to the next patrol point
        }
    }

    private void MoveEnemy(Vector2 targetPosition)
    {
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

    }
    
    public void StopPatrol()
    {
        if (stopPatrol) return;
        stopPatrol = true;
    }
    
    public void StartPatrol()
    {
        if (!stopPatrol) return;
        stopPatrol = false;
        stopMovement = false;
    }
    
    public void StartMovement()
    {
        stopMovement = false;
    }

    public bool GetMovement()
    {
        return stopMovement;
    }
}
