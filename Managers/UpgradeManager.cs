using System;
using Components;
using Data;
using Domain;
using Events;
using UnityEngine;

/// <summary>
/// Manages upgrades collected by the player.
/// </summary>
public class UpgradeManager : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    
    [Header("Event Channels")]
    [SerializeField] private UpgradeCollectedEvent onCollectedEvent;

    private void OnEnable()
    {
        onCollectedEvent.OnCollected += HandleUpgradeCollected;
    }
    
    private void OnDisable()
    {
        onCollectedEvent.OnCollected -= HandleUpgradeCollected;
    }
    
    private void HandleUpgradeCollected(UpgradeData upgradeData)
    {
        if (upgradeData == null) return;
        var upgradeGO = Instantiate(upgradeData.upgradePrefab, player.transform);
        var upgrade = upgradeGO.GetComponent<IUpgrade>();
        upgrade?.Enable();
        

    }
}
