using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HazardGen : MonoBehaviour
{
    [SerializeField] private float time;

    [SerializeField] private GameObject prefab;

    [SerializeField] private AudioClip powSfx;

    private float last;
    private AudioSource _audioSrc;

    private void Awake()
    {
        _audioSrc = GetComponent<AudioSource>();
        _audioSrc.clip = powSfx;
    }

    private void Update() {
        if(time < last) {
            Instantiate(prefab, transform);
            last = 0f;
            _audioSrc.Play();
        }

        last += Time.deltaTime;
    }
}
