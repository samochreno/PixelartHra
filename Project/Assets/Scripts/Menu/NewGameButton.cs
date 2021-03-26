using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewGameButton : MonoBehaviour
{
    [SerializeField] GameObject continueButton;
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
            continueButton.SetActive(true);
        }
        else
        {
            continueButton.SetActive(false);
        }
    }
}
