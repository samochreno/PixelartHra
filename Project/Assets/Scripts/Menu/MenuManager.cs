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

    [SerializeField] CinemachineVirtualCamera menuCam, controlsCam, resetConfirmCam;
    [SerializeField] SceneSwitcher sceneSwitcher;
    [SerializeField] Animator screenFade;
    [SerializeField] NewGameButton newGameButton;
    [SerializeField] AudioManager audioManager;
    [SerializeField] TMP_FontAsset HardpixelUnderlayWhite, HardpixelUnderlayYellow, Hardpixel;
    bool isAxisXInUse, isAxisYInUse, isAxisXInUseController, isAxisYInUseController, isAxisXInUseController2, isAxisYInUseController2;
    /*[HideInInspector]*/ public Button currentButton;
    public Button[] buttons;
    /*[HideInInspector]*/ public Button currentChoice;
    public Button[] choices;
    bool isInMenu = true, isInControls, isInResetConfirm;

    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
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
        #region PC Input
        if(Input.GetAxisRaw("Vertical") > 0)
        {
            if(isAxisYInUse == false)
            {
                Up();
                isAxisYInUse = true;
            }
        }
        if(Input.GetAxisRaw("Vertical") < 0)
        {
            if(isAxisYInUse == false)
            {
                Down();
                isAxisYInUse = true;
            }
        }
        if(Input.GetAxisRaw("Vertical") == 0)
        {
            isAxisYInUse = false;
        }

        if(Input.GetAxisRaw("Horizontal") > 0)
        {
            if(isAxisXInUse == false)
            {
                Right();
                isAxisXInUse = true;
            }
        }
        if(Input.GetAxisRaw("Horizontal") < 0)
        {
            if(isAxisXInUse == false)
            {
                Left();
                isAxisXInUse = true;
            }
        }
        if(Input.GetAxisRaw("Horizontal") == 0)
        {
            isAxisXInUse = false;
        }
        #endregion

        #region Controller Input 1
        if(Input.GetAxisRaw("ControllerVertical") > 0)
        {
            if(isAxisYInUseController == false)
            {
                Up();
                isAxisYInUseController = true;
            }
        }
        if(Input.GetAxisRaw("ControllerVertical") < 0)
        {
            if(isAxisYInUseController == false)
            {
                Down();
                isAxisYInUseController = true;
            }
        }
        if(Input.GetAxisRaw("ControllerVertical") == 0)
        {
            isAxisYInUseController = false;
        }

        if(Input.GetAxisRaw("ControllerHorizontal") > 0)
        {
            if(isAxisXInUseController == false)
            {
                Right();
                isAxisXInUseController = true;
            }
        }
        if(Input.GetAxisRaw("ControllerHorizontal") < 0)
        {
            if(isAxisXInUseController == false)
            {
                Left();
                isAxisXInUseController = true;
            }
        }
        if(Input.GetAxisRaw("ControllerHorizontal") == 0)
        {
            isAxisXInUseController = false;
        }
        #endregion

        #region Controller Input 2
        if(Input.GetAxisRaw("DpadY") > 0)
        {
            if(isAxisYInUseController2 == false)
            {
                Up();
                isAxisYInUseController2 = true;
            }
        }
        if(Input.GetAxisRaw("DpadY") < 0)
        {
            if(isAxisYInUseController2 == false)
            {
                Down();
                isAxisYInUseController2 = true;
            }
        }
        if(Input.GetAxisRaw("DpadY") == 0)
        {
            isAxisYInUseController2 = false;
        }

        if(Input.GetAxisRaw("DpadX") > 0)
        {
            if(isAxisXInUseController2 == false)
            {
                Right();
                isAxisXInUseController2 = true;
            }
        }
        if(Input.GetAxisRaw("DpadX") < 0)
        {
            if(isAxisXInUseController2 == false)
            {
                Left();
                isAxisXInUseController2 = true;
            }
        }
        if(Input.GetAxisRaw("DpadX") == 0)
        {
            isAxisXInUseController2 = false;
        }
        #endregion

        if(Input.GetButtonDown("Interact"))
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
                else if(currentButton.button == "Controls")
                {
                    Controls();
                }
            }
            else if(isInControls == true)
            {
                Menu();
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

    void Controls()
    {
        audioManager.Play("confirm");
        isInMenu = false;
        isInControls = true;
        menuCam.enabled = false;
        controlsCam.enabled = true;
    }

    void Menu()
    {
        audioManager.Play("confirm");
        isInMenu = true;
        isInControls = false;
        isInResetConfirm = false;
        menuCam.enabled = true;
        controlsCam.enabled = false;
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

