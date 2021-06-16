using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationSound : MonoBehaviour
{
    private void PlaySound(string soundName)
    {
        Global.audioManager.Play(soundName);
    }
}