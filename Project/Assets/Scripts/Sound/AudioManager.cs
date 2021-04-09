using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using System;

public class AudioManager : MonoBehaviour
{
    public Sound[] sounds;
    [SerializeField] GameObject soundPlayer;

    void Awake()
    {
        foreach(Sound s in sounds)
        {
            s.source = soundPlayer.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
        }
    }
    
    public void Play(string soundName)
    {
        Sound s = Array.Find(sounds, sound => sound.soundName == soundName);
        if(s == null)
        {
            Debug.LogError("Sound: " + soundName + " not found!");
            return;
        }
        s.source.Play();
    }
}
