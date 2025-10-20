using System;
using Components;
using Managers;
using System.Collections;
using System.Collections.Generic;
using Components.Colliders;
using UnityEngine;

public class ChaseManager : MonoBehaviour
{

    public static ChaseManager Instance;
    
    private Queue<AudioManager.MusicState> states = new Queue<AudioManager.MusicState>();

    [SerializeField] private GameObject invisibleWall;

    [SerializeField] private List<ChaseGenerator> generators;
    
    [SerializeField] private Transform bossArenaSpawnPoint;

    private void Awake()
    {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }

    }

    public void StartGeneration() {
        
        invisibleWall.SetActive(false);
        ClearGenerators();

        states.Enqueue(AudioManager.MusicState.ChaseSeq0);
        states.Enqueue(AudioManager.MusicState.ChaseSeq1);
        states.Enqueue(AudioManager.MusicState.ChaseSeq2);
        states.Enqueue(AudioManager.MusicState.ChaseSeq3);
        states.Enqueue(AudioManager.MusicState.ChaseSeq4);

        NextSong();

        foreach (ChaseGenerator gen in generators) {
            gen.StartGeneration();
        }
    }



    public void NextSong() {
        if(states.Count > 0) {
            AudioManager.MusicState state = states.Dequeue();
            AudioManager.Instance.ChangeMusicState(state, true);

        } else {
            foreach(ChaseGenerator generator in generators) {
                generator.StopGeneration();
            }

            //I FINISH HERE!!!
            ColliderCollector cc = FindAnyObjectByType<ColliderCollector>();
            PlayerController pc = FindAnyObjectByType<PlayerController>();
            pc.ToggleHasControl();
            cc.ClearHeldColliders();
            pc.transform.position = bossArenaSpawnPoint.position;
            

            invisibleWall.SetActive(true);
        }
    }

    public void ClearGenerators() {
        states.Clear();
        if(generators[0].IsGenerating())
            AudioManager.Instance.ChangeMusicState(AudioManager.MusicState.Level3);
        foreach(ChaseGenerator generator in generators) {
            generator.Clear();
        }
    }

}
