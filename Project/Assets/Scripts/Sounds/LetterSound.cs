using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class LetterSound : MonoBehaviour
{
    AudioManager audioManager;

    void Awake()
    {
        audioManager = GetComponent<AudioManager>();
    }
    
    public void PlayLetterSound()
    {
        audioManager.Play(Global.currentLetterSound);
    }

    [YarnCommand("setsound")]
    public void SetSound(string letterSoundInput) 
    {
        StartCoroutine(CoSetSound(letterSoundInput));
    }

    IEnumerator CoSetSound(string letterSoundInput)
    {
        yield return null;
        Global.currentLetterSound = letterSoundInput;
        audioManager.StopOtherLetterSounds(letterSoundInput);
    }

    public void ResetSound() 
    {
        Global.currentLetterSound = Global.defaultLetterSound;
    }
}
