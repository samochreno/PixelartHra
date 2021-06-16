using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NewGameButton : MonoBehaviour
{
    [SerializeField] private MenuManager menuManager;
    [SerializeField] private TextMeshPro resetText;


    public void NewGame()
    {
        PlayerPrefs.SetInt("NewGame", 1);

    }

    private void Start()
    {
        RefreshButtons();
    }

    private void RefreshButtons()
    {
        if(PlayerPrefs.GetInt("NewGame") != 1)
        {
            menuManager.currentButton = menuManager.buttons[1];
            menuManager.buttons[1].buttonUp = "Reset";
            menuManager.buttons[1].buttonDown = "Reset";
            resetText.SetText("\n\n\n\n\n\n\n<cspace=0.25>New Game");
        }
    }
}
