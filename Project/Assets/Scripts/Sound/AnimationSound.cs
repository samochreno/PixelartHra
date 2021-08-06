using UnityEngine;

public class AnimationSound : MonoBehaviour
{
    private void PlaySound(string soundName)
    {
        Global.audioManager.Play(soundName);
    }
}