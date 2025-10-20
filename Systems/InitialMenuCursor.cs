using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using Components;
using DG.Tweening;
using Events;
using UnityEngine;

namespace Systems
{
    public class InitialMenuCursor : MonoBehaviour
    {
        [Header("Event Channels")] [SerializeField]
        private GameStartedEvent gameStartedEvent;

        [Header("References")] 
        [SerializeField] private Transform actualPlayer;

        [SerializeField] private Transform firstUpgrade;

        [SerializeField] private Transform nakedCursor;
        [SerializeField] private Transform playerCameraPivot;
        [SerializeField] private CinemachineVirtualCamera virtualCamera;

        private void OnEnable()
        {
            gameStartedEvent.OnGameStarted += StartGame;
        }

        private void OnDisable()
        {
            gameStartedEvent.OnGameStarted -= StartGame;
        }

        private void Start()
        {
            Cursor.visible = false;
        }

        void Update()
        {
            Vector2 mousePosition = Input.mousePosition;
            Vector2 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
            transform.position = new Vector2(worldPosition.x, worldPosition.y);
        }

        private void StartGame()
        {
            if (Camera.main != null)
            {
                Vector3 viewportPos = Camera.main.WorldToViewportPoint(transform.position);
                // Check if outside of [0,1] range on X or Y
                if (viewportPos.x < 0f || viewportPos.x > 1f || viewportPos.y < 0f || viewportPos.y > 1f)
                {
                    // Move cursor to center of view
                    // Preserve the original world Z depth
                    Vector3 centerWorld = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, viewportPos.z));
                    actualPlayer.position = new Vector2(centerWorld.x, centerWorld.y);
                }
            }
            
            
            actualPlayer.parent = null;
            actualPlayer.transform.localScale = Vector3.one * 31f;
            virtualCamera.transform.DOMove(playerCameraPivot.transform.position, 0.5f)
                .OnComplete(() =>
                {
                    virtualCamera.Follow = playerCameraPivot.transform;
                    virtualCamera.PreviousStateIsValid = false;
                    
                    Vector3 upgradePosition = firstUpgrade.transform.position;
                    upgradePosition.x = actualPlayer.transform.position.x;
                    firstUpgrade.transform.position = upgradePosition;
                    
                    actualPlayer.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
                    Destroy(gameObject);
                });
        }
    }
}