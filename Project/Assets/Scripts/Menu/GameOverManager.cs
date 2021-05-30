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
    }

    void Update()
    {
        if(Input.GetButtonDown("Interact"))
        {
            if(isTyping) textAnimatorPlayer.SkipTypewriter();
            else SceneManager.LoadScene("Level");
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
