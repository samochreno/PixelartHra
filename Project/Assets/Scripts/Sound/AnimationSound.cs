using UnityEngine;
using Yarn.Unity;

public class AnimationSound : MonoBehaviour
{
    [YarnCommand("playsound")]
    public void PlaySound(string soundName)
    {
        Global.audioManager.Play(soundName);
    }

    [YarnCommand("stopsound")]
    public void StopSound(string soundName)
    {
        Global.audioManager.Stop(soundName);
    }

    [YarnCommand("fadein")]
    public void FadeIn(string soundName)
    {
        StartCoroutine(Global.audioManager.FadeIn(soundName));
    }

    [YarnCommand("fadeout")]
    public void FadeOut(string soundName)
    {
        StartCoroutine(Global.audioManager.FadeOut(soundName));
    }
}