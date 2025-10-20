using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopUpgradeRun : MonoBehaviour
{
   [Header("UpgradeRun Script")]
   [SerializeField] 
   private UpgradeRun _upgradeRun;
   
   private DetachableCollider _detachableCollider;
   

   private void Awake()
   {
      if (_detachableCollider == null)
      {
         _detachableCollider = GetComponent<DetachableCollider>();
      }
      
   }

   private void LateUpdate()
   {
     
      if (_detachableCollider.IsAttached)
      {
         _upgradeRun.StopPatrol();
      }else
      {
         _upgradeRun.StartPatrol();
      }
   }
}
