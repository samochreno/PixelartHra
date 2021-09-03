using UnityEngine;
using UnityEngine.Audio;
using System;
using System.Collections;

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

        s.source.Play();
    }

    public void Stop(string soundName)
    {
        Sound s = Array.Find(sounds, sound => sound.soundName == soundName);

        if(s == null)
        {
            Debug.LogError("Sound: " + soundName + " not found!");
            return;
        }

        s.source.Stop();
    }

    public IEnumerator FadeIn(string soundName)
    {
        Sound s = Array.Find(sounds, sound => sound.soundName == soundName);

        if(s == null) Debug.LogError("Sound: " + soundName + " not found!");

        s.source.Play();
        s.source.volume = 0f;

        var timeElapsed = 0f;
        var fadeTime = 0.25f;

        while(timeElapsed < fadeTime)
        {
            s.source.volume = Mathf.Lerp(0f, s.volume, timeElapsed / fadeTime);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
    }

    public IEnumerator FadeOut(string soundName)
    {
        Sound s = Array.Find(sounds, sound => sound.soundName == soundName);

        if(s == null) Debug.LogError("Sound: " + soundName + " not found!");

        var timeElapsed = 0f;
        var fadeTime = 0.25f;

        while(timeElapsed < fadeTime)
        {
            s.source.volume = Mathf.Lerp(s.volume, 0f, timeElapsed / fadeTime);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        s.source.Stop();
        s.source.volume = s.volume;
    }


    public void StopOtherLetterSounds(string soundName)
    {
        foreach(Sound s in sounds)
        {
            if(s.isLetterSound == true)
            {
                if(s.soundName != soundName) s.source.Stop();
            }
        }
    }
}
