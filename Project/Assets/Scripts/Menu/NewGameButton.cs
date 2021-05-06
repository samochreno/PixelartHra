using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NewGameButton : MonoBehaviour
{
    [SerializeField] MenuManager menuManager;

    public void NewGame()
    {
        PlayerPrefs.SetInt("NewGame", 1);

    }

    void Start()
    {
        RefreshButtons();
    }

    void RefreshButtons()
    {
        if(PlayerPrefs.GetInt("NewGame") == 1)
        {
            
        }
        else
        {
            menuManager.currentButton = menuManager.buttons[1];
            menuManager.buttons[1].buttonUp = "Controls";
            menuManager.buttons[2].buttonDown = "New Game";
        }
    }
}
