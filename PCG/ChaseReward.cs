using Components;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseReward : MonoBehaviour
{
    private void OnCollisionEnter2D(UnityEngine.Collision2D collision) {
        Debug.Log(collision);
        if(collision.collider.GetComponent<PlayerController>() != null) {
            ChaseManager.Instance.NextSong();
            Destroy(gameObject);
        }
    }
}
