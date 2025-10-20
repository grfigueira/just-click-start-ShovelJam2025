using Components;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Diagnostics;

public class ChaseStarter : MonoBehaviour
{

    [SerializeField] private ChaseManager chaseManager;
    [SerializeField] private GameObject endPosition;

    [SerializeField] private float movingTime;


    private PlayerController player;
    private bool going;
    private float currTime;
    private Vector2 initPos;

 

    private void OnCollisionEnter2D(Collision2D collision) {
        if(collision.collider.TryGetComponent<PlayerController>(out PlayerController playerC) && !going) {
            chaseManager.StartGeneration();
            going = true;
            player = playerC;
            initPos = collision.collider.transform.position;
            currTime = 0f;
            player.ToggleHasControl();
            //Destroy(gameObject.GetComponent<BoxCollider2D>());
        }
    }

    private void Update() {
        if(going) {
            currTime += Time.deltaTime;
            Vector2 lerped = Vector2.Lerp(initPos, endPosition.transform.position, currTime / movingTime);
            player.transform.position = new Vector2(lerped.x, player.transform.position.y);

            if(currTime > movingTime)
            //    Destroy(gameObject);
                going = false;
        }
    }


}
