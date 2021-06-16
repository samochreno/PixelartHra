using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Febucci.UI;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private TextAnimator textAnimator;
    [SerializeField] private TextAnimatorPlayer textAnimatorPlayer;
    private bool isTyping;
    [SerializeField] private GameObject inputManager;
    

    private void Awake()
    {
        textAnimator.textSpacing = Global.defaultTextSpacing;
        textAnimator.gameObject.GetComponent<TMPro.TextMeshPro>().
        SetText("<color=yellow><font=hpyellow>Game Over</font></color>\nPress (" + InputManager.instance.keybindings.Interact.ToString() + ") to continue.");
        if(GameObject.FindObjectOfType<InputManager>() == null) Instantiate(inputManager, gameObject.transform);
    }

    private void Update()
    {
        if(InputManager.instance.GetKeyDown("Interact"))
        {
            if(isTyping == true) textAnimatorPlayer.SkipTypewriter();
            else SceneManager.LoadScene("Level");
        }

        if(InputManager.instance.GetKey("Cancel"))
        {
            if(isTyping == true) textAnimatorPlayer.SkipTypewriter();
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
