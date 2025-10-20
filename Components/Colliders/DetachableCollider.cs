using System;
using System.Collections;
using System.Collections.Generic;
using Components;
using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DetachableCollider : MonoBehaviour
{
    [SerializeField] private GameObject wireframeGO;
    [SerializeField] [Range(0, 255)] private int noColliderOpacity = 177;
    [SerializeField] private bool startsAttached = true;

    public event Action OnAttach;
    public event Action OnDetach;

    public bool IsAttached => _collider != null &&
                              (!_collider.isTrigger ||
                               (GetComponent<Ladder>() != null && GetComponent<Ladder>().IsUsable));

    private Collider2D _collider;
    private MeshRenderer _wireframeMeshRenderer;
    private Vector3 _initialWireframePosition;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
        _wireframeMeshRenderer = wireframeGO.GetComponent<MeshRenderer>();
        _initialWireframePosition = wireframeGO.transform.position;
    }

    private void Start()
    {
        if (!startsAttached)
        {
            _collider.isTrigger = true;
            var ladder = GetComponent<Ladder>();
            if (ladder != null)
            {
                ladder.IsUsable = false;
            }

            SetShowWireframe(false);
            var spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
            foreach (var sr in spriteRenderers)
            {
                sr.DOFade(noColliderOpacity / 255f, 0.5f);
            }
        }
    }

    public void Detach(Transform posTarget)
    {
        if (_collider == null || !_collider.enabled) return;

        var ladder = GetComponent<Ladder>();
        var player = FindObjectOfType<PlayerController>();
        if (ladder != null && player.isOverLadder)
        {
            return;
        }

        wireframeGO.transform.DOKill();

        _collider.isTrigger = true;
        OnDetach?.Invoke();
        var spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        foreach (var sr in spriteRenderers)
        {
            sr.DOFade(noColliderOpacity / 255f, 0.5f);
        }

        wireframeGO.transform.DOJump(posTarget.position, 4f, 1, 1.2f)
            .OnComplete(() =>
            {
                SetShowWireframe(false);
                wireframeGO.transform.position = _initialWireframePosition;
            });
    }

    public void Attach(Transform fromSource)
    {
        if (IsAttached) return;

        wireframeGO.transform.DOKill();

        _collider.isTrigger = false;
        OnAttach?.Invoke();

        // fade sprites back up
        var spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        foreach (var sr in spriteRenderers)
            sr.DOFade(1f, 0.5f);

        wireframeGO.transform.position = fromSource.position;
        SetShowWireframe(true);

        wireframeGO.transform.DOJump(
            _initialWireframePosition,
            jumpPower: 4f,
            numJumps: 1,
            duration: 1.2f
        ).OnComplete(() =>
        {
            wireframeGO.transform.DORotate(new Vector3(0, 0, 360), 2.5f, RotateMode.FastBeyond360)
                .SetLoops(-1, LoopType.Incremental)
                .SetEase(Ease.Linear);
        });
    }

    public void SetShowWireframe(bool show)
    {
        if (wireframeGO == null || _wireframeMeshRenderer == null) return;
        _wireframeMeshRenderer.enabled = show;
        GetComponentInChildren<TrailRenderer>().enabled = show;
    }
}