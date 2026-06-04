using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManaging : MonoBehaviour
{
    [SerializeField] AudioClip[] musicClips;
    AudioSource AudioSource;

    // Start is called before the first frame update
    void Start()
    {
        AudioSource = GetComponent<AudioSource>();
        AudioSource.clip = musicClips[(int)(Random.value * musicClips.Length)];
        AudioSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if(!AudioSource.isPlaying)
        {
            AudioSource.clip = musicClips[(int)(Random.value * musicClips.Length)];
            AudioSource.Play();
        }
    }
}
