using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Febucci.UI;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private TextAnimator textAnimator;
    [SerializeField] private TextAnimatorPlayer textAnimatorPlayer;
    public bool isTyping { get; set; }
    [SerializeField] private GameObject inputManager;
    

    private void Awake()
    {
        textAnimator.textSpacing = Global.defaultTextSpacing;
        textAnimator.gameObject.GetComponent<TMPro.TextMeshPro>().
        SetText("<color=yellow><font=hpyellow>Game Over</font></color>\nPress (" + Global.inputManager.keybindings.Interact.ToString() + ") to continue.");
    }

    private void Update()
    {
        if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact"))
        {
            if(isTyping == true) textAnimatorPlayer.SkipTypewriter();
            else SceneManager.LoadScene("Level");
        }

        if(Global.inputManager.GetKey("Cancel") || Input.GetButton("Cancel"))
        {
            if(isTyping == true) textAnimatorPlayer.SkipTypewriter();
        }
    }

    public void PlayLetterSound()
    {
        Global.audioManager.Play("defaulttypewriter");
    }
}
