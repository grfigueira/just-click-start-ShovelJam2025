using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIHealthManager : MonoBehaviour
{
   public static UIHealthManager Instance;
   public GameObject healthBarPrefab;
   public GameObject healthParent;
   
   private List<GameObject> healthBars = new List<GameObject>();

   private void Awake()
   {
      if (Instance == null)
      {
         Instance = this;
         DontDestroyOnLoad(gameObject);
      }
      else
      {
         Destroy(gameObject);
      }
   }

   public void SetHealth(int health)
   {
       //Instantiate a health bar

       for (int i = 0; i < health; i++)
       {
          var position = healthParent.transform.position + new Vector3(i * 50f, 0, 0); // Adjust spacing as needed
             GameObject healthBar = Instantiate(healthBarPrefab, position, Quaternion.identity, healthParent.transform);
             healthBars.Add(healthBar);
             
            healthBar.SetActive(true); // Ensure the health bar is active
       }
   }

   public void AddHealth()
   {
      //Instantiate a health bar
      var position = healthParent.transform.position + new Vector3(healthBars.Count * 50f, 0, 0); // Adjust spacing as needed
      GameObject healthBar = Instantiate(healthBarPrefab, position, Quaternion.identity, healthParent.transform);
      healthBars.Add(healthBar);
      
      healthBar.SetActive(true); // Ensure the health bar is active
   }

   public void TakeDamage()
   {
      
      //deactivate the last health bar
      if (healthBars.Count > 0)
      {
         GameObject lastHealthBar = healthBars[healthBars.Count - 1];
         lastHealthBar.SetActive(false);
         healthBars.RemoveAt(healthBars.Count - 1);
      }
   }
   
}
