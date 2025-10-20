using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartUpgradeRun : MonoBehaviour
{
    [Header("UpgradeRun Script")]
    [SerializeField] 
    private UpgradeRun _upgradeRun;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if( !_upgradeRun.GetMovement()) return;
        //if is the player, start upgrade movement
        if (other.CompareTag("Player"))
        {
            _upgradeRun.StartMovement();
        }
    }
}
