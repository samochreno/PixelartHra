using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class LetterSound : MonoBehaviour
{
    AudioManager audioManager;
    [HideInInspector] public string letterSoundName;

    void Awake()
    {
        audioManager = GetComponent<AudioManager>();
    }

    public void PlayLetterSound()
    {
        audioManager.Play(letterSoundName);
    }

    [YarnCommand("setsound")]
    public void MenoFunkcie(string letterSound) 
    {
        letterSoundName = letterSound;
    }
}
