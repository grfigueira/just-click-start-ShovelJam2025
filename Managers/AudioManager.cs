using System;
using System.Collections.Generic;
using UnityEngine;

namespace Managers
{
    public class AudioManager : MonoBehaviour
    {
        public enum MusicState
        {
            MainMenu,
            Level1,
            Level2,
            Level3,
            ChaseSeq0,
            ChaseSeq1,
            ChaseSeq2,
            ChaseSeq3,
            ChaseSeq4,
            FinalBoss
        }

        public static AudioManager Instance;

        private MusicState musicState = MusicState.MainMenu;
        
        [SerializeField] private List<AudioClip> musicClips;
        [SerializeField] private AudioSource musicSource;
        
        private void Awake()
        {
            Instance = this;
            musicState = MusicState.MainMenu;
            PlayCurrentMusicState();
        }

        private void PlayCurrentMusicState(bool sameTime = false)
        {
            AudioClip music = musicClips[(int)musicState];
            float currTime = musicSource.time;
            musicSource.clip = music;
            musicSource.Play();
            if(sameTime)
                musicSource.time = Mathf.Min(currTime + Time.deltaTime, musicSource.clip.length);
        }

        public void ChangeMusicState(MusicState newState, bool sameTime = false)
        {
            if (musicState == newState) return;
            
            musicState = newState;
            PlayCurrentMusicState(sameTime);

        }




    }
}
