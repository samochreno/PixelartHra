using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Febucci.UI;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] TextAnimator textAnimator;
    [SerializeField] TextAnimatorPlayer textAnimatorPlayer;
    bool isTyping;

    void Awake()
    {
        textAnimator.textSpacing = Global.defaultTextSpacing;
        textAnimator.gameObject.GetComponent<TMPro.TextMeshPro>()
        .SetText("<color=yellow><font=hpyellow>Game Over</font></color>\nPress [" + InputManager.instance.keybindings.Interact.ToString() + "] to continue.");
    }

    void Update()
    {
        if(InputManager.instance.GetKeyDown("Interact"))
        {
            if(isTyping) textAnimatorPlayer.SkipTypewriter();
            else SceneManager.LoadScene("Level");
        }

        if(InputManager.instance.GetKeyDown("Cancel"))
        {
            if(isTyping) textAnimatorPlayer.SkipTypewriter();
        }
    }

    public void IsTypingTrue()
    {
        isTyping = true;
    }

    public void IsTypingFalse()
    {
        isTyping = false;
    }
}
