using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class LetterSound : MonoBehaviour
{
    AudioManager audioManager;
    [HideInInspector] public string letterSoundName;
    [SerializeField] string defaultLetterSound;

    void Awake()
    {
        audioManager = GetComponent<AudioManager>();
    }

    public void PlayLetterSound()
    {
        audioManager.Play(letterSoundName);
    }

    [YarnCommand("setsound")]
    public void SetSound(string letterSound) 
    {
        letterSoundName = letterSound;
    }

    public void ResetSound() 
    {
        letterSoundName = defaultLetterSound;
    }
}
