using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Cinemachine;

public class MenuManager : MonoBehaviour
{
    [System.Serializable]
    public class Button
    {
        public string button;
        public string buttonLeft, buttonRight, buttonUp, buttonDown;
        public TMPro.TextMeshPro text;
    }

    [SerializeField] CinemachineVirtualCamera menuCam, resetConfirmCam;
    [SerializeField] SceneSwitcher sceneSwitcher;
    [SerializeField] Animator screenFade;
    [SerializeField] NewGameButton newGameButton;
    [SerializeField] AudioManager audioManager;
    [SerializeField] TMP_FontAsset HardpixelUnderlayWhite, HardpixelUnderlayYellow, Hardpixel;
    bool isAxisXInUse, isAxisYInUse, isAxisXInUseController, isAxisYInUseController, isAxisXInUseController2, isAxisYInUseController2;
    [HideInInspector] public Button currentButton;
    public Button[] buttons;
    [HideInInspector] public Button currentChoice;
    public Button[] choices;
    bool isInMenu = true, isInResetConfirm;

    void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        PlayerPrefs.SetInt("Reset", 0);
        currentButton = buttons[0];
        currentChoice = choices[1];
    }

    void Update()
    {
        RefreshInput();
        if(isInMenu) ColorButtons();
        if(isInResetConfirm) ColorChoices();
    }

    void SetReset()
    {
        PlayerPrefs.SetInt("Reset", 1);
    }

    void RefreshInput()
    {
        if(InputManager.instance.GetKeyDown("Left") == true) Left();
        if(InputManager.instance.GetKeyDown("Right") == true) Right();
        if(InputManager.instance.GetKeyDown("Up") == true) Up();
        if(InputManager.instance.GetKeyDown("Down") == true) Down();

        if(InputManager.instance.GetKeyDown("Interact"))
        {
            if(isInMenu == true)
            {
                if(currentButton.button == "Continue")
                {
                    Continue();
                }
                else if(currentButton.button == "New Game")
                {
                    ResetConfirm();
                }
            }
            else if(isInResetConfirm == true)
            {
                if(currentChoice.button == "Yes")
                {
                    NewGame();
                }
                else if(currentChoice.button == "No")
                {
                    Menu();
                }
            }
        }

        if(InputManager.instance.GetKeyDown("Cancel"))
        {
            if(isInResetConfirm == true)
            {
                Menu();
            }
        }
    }

    void ColorButtons()
    {
        foreach(Button s in buttons)
        {
            if(currentButton.button == s.button)
            {
                s.text.font = HardpixelUnderlayYellow;
                s.text.color = Color.yellow;
            }
            else if(s.button == "Continue")
            {
                if(PlayerPrefs.GetInt("NewGame") == 0)
                {
                    s.text.font = Hardpixel;
                    s.text.color = new Color32(168, 168, 168, 255);
                }
                else if(PlayerPrefs.GetInt("NewGame") == 1)
                {
                    s.text.font = HardpixelUnderlayWhite;
                    s.text.color = Color.white;
                }
            }
            else
            {
                s.text.font = HardpixelUnderlayWhite;
                s.text.color = Color.white;
            }
        }
    }

    void ColorChoices()
    {
        foreach(Button s in choices)
        {
            if(currentChoice.button == s.button)
            {
                s.text.font = HardpixelUnderlayYellow;
                s.text.color = Color.yellow;
            }
            else
            {
                s.text.font = HardpixelUnderlayWhite;
                s.text.color = Color.white;
            }
        }
    }

    void Up()
    {
        if(isInMenu == true)
        {
            audioManager.Play("switch");
            foreach(Button s in buttons)
            {
                if(s.button == currentButton.buttonUp)
                {
                    currentButton = s;
                    break;
                }
            }
        }
    }

    void Down()
    {
        if(isInMenu == true)
        {
            audioManager.Play("switch");
            foreach(Button s in buttons)
            {
                if(s.button == currentButton.buttonDown)
                {
                    currentButton = s;
                    break;
                }
            }
        }
    }

    void Right()
    {
        if(isInResetConfirm == true)
        {
            audioManager.Play("switch");
            foreach(Button s in choices)
            {
                if(s.button == currentChoice.buttonRight)
                {
                    currentChoice = s;
                    break;
                }
            }
        }
    }

    void Left()
    {
        if(isInResetConfirm == true)
        {
            audioManager.Play("switch");
            foreach(Button s in choices)
            {
                if(s.button == currentChoice.buttonLeft)
                {
                    currentChoice = s;
                    break;
                }
            }
        }
    }

    void Continue()
    {
        audioManager.Play("confirm");
        sceneSwitcher.LoadLevel();
        screenFade.SetTrigger("Blackscreen");
    }

    void NewGame()
    {
        audioManager.Play("confirm");
        SetReset();
        sceneSwitcher.LoadLevel();
        newGameButton.NewGame();
        screenFade.SetTrigger("Blackscreen");
    }

    void Menu()
    {
        audioManager.Play("confirm");
        isInMenu = true;
        isInResetConfirm = false;
        menuCam.enabled = true;
        resetConfirmCam.enabled = false;
    }

    void ResetConfirm()
    {
        audioManager.Play("confirm");
        isInMenu = false;
        isInResetConfirm = true;
        menuCam.enabled = false;
        resetConfirmCam.enabled = true;
        currentChoice = choices[1];
    }
}

