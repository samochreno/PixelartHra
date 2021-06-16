using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class LetterSound : MonoBehaviour
{
    public void PlayLetterSound()
    {
        Global.audioManager.Play(Global.currentLetterSound);
    }

    [YarnCommand("setsound")]
    public void SetSound(string letterSoundInput) 
    {
        StartCoroutine(CoSetSound(letterSoundInput));
    }

    private IEnumerator CoSetSound(string letterSoundInput)
    {
        yield return null;
        Global.currentLetterSound = letterSoundInput;
        Global.audioManager.StopOtherLetterSounds(letterSoundInput);
    }

    public void ResetSound() 
    {
        Global.currentLetterSound = Global.defaultLetterSound;
    }

    public void PlayDefaultLetterSound()
    {
        Global.audioManager.Play(Global.defaultLetterSound);
    }
}
