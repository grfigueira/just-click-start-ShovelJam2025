using System;
using Components;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Ladder : MonoBehaviour
{
    private BoxCollider2D _collider;
    private bool _usable = true;
    
    public bool IsUsable
    {
        get => _usable;
        set => _usable = value;
    }

    private void Update()
    {
        Debug.Log($"Ladder {gameObject.name} Usable: {_usable}");
    }

    private void Awake()
    {
        _collider = GetComponent<BoxCollider2D>();
        _collider.isTrigger = true;

        var dc = GetComponent<DetachableCollider>();
        if (dc)
        {
            dc.OnAttach += () =>
            {
                _collider.isTrigger = true;
                _usable = true;
            };
            
            dc.OnDetach += () =>
            {
                _usable = false;
            };
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!_usable) return;
        Debug.Log("Ladder Enter");
        if (!other.CompareTag("Player")) return;
        var player = other.GetComponent<PlayerController>();
        if (player == null) return;
        player.GetComponent<Rigidbody2D>().gravityScale = 0f;
        player.hasUseLadderSince = false;
        player.isOverLadder = true;

    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!_usable) return;
        Debug.Log("Ladder Exit");
        if (!other.CompareTag("Player")) return;
        var player = other.GetComponent<PlayerController>();
        if (player == null) return;
        player.GetComponent<Rigidbody2D>().gravityScale = 30f;
        player.isOverLadder = false;
    }
}