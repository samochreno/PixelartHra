using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using System;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioMixerGroup audioMixer;
    public Sound[] sounds;

    private void Awake()
    {
        Global.audioManager = this;

        foreach(Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
            s.source.outputAudioMixerGroup = audioMixer;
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

        try
        {
            s.source.Play();
        }
        catch {}
    }

    public void StopOtherLetterSounds(string soundName)
    {
        foreach(Sound s in sounds)
        {
            if(s.isLetterSound == true)
            {
                if(s.soundName != soundName)
                {
                    s.source.Stop();
                }
            }
        }
    }
}
