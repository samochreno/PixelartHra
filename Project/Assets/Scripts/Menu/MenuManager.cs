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

    [SerializeField] private CinemachineVirtualCamera menuCam, resetConfirmCam;
    [SerializeField] private SceneSwitcher sceneSwitcher;
    [SerializeField] private Animator screenFade;
    [SerializeField] private NewGameButton newGameButton;
    [SerializeField] private AudioManager audioManager;
    private bool isAxisXInUse, isAxisYInUse, isAxisXInUseController, isAxisYInUseController, isAxisXInUseController2, isAxisYInUseController2;
    [HideInInspector] public Button currentButton;
    public Button[] buttons;
    [HideInInspector] public Button currentChoice;
    public Button[] choices;
    private bool isInMenu = true, isInResetConfirm;
    [SerializeField] private GameObject inputManager;
    [SerializeField] private TMP_FontAsset hpWhite, hpYellow, hp;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        PlayerPrefs.SetInt("Reset", 0);
        currentButton = buttons[0];
        currentChoice = choices[1];
        if(GameObject.FindObjectOfType<InputManager>() == null) Instantiate(inputManager, gameObject.transform);
    }

    private void Update()
    {
        RefreshInput();
        if(isInMenu) ColorButtons();
        if(isInResetConfirm) ColorChoices();
    }

    private void SetReset()
    {
        PlayerPrefs.SetInt("Reset", 1);
    }

    private void RefreshInput()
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

    private void ColorButtons()
    {
        foreach(Button s in buttons)
        {
            if(currentButton.button == s.button)
            {
                s.text.font = hpYellow;
                s.text.color = Color.yellow;
            }
            else if(s.button == "Continue")
            {
                if(PlayerPrefs.GetInt("NewGame") == 0)
                {
                    s.text.font = hp;
                    s.text.color = new Color32(168, 168, 168, 255);
                }
                else if(PlayerPrefs.GetInt("NewGame") == 1)
                {
                    s.text.font = hpWhite;
                    s.text.color = Color.white;
                }
            }
            else
            {
                s.text.font = hpWhite;
                s.text.color = Color.white;
            }
        }
    }

    private void ColorChoices()
    {
        foreach(Button s in choices)
        {
            if(currentChoice.button == s.button)
            {
                s.text.font = hpYellow;
                s.text.color = Color.yellow;
            }
            else
            {
                s.text.font = hpWhite;
                s.text.color = Color.white;
            }
        }
    }

    private void Up()
    {
        if(PlayerPrefs.GetInt("NewGame") != 1) return;
        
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

    private void Down()
    {
        if(PlayerPrefs.GetInt("NewGame") != 1) return;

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

    private void Right()
    {
        if(PlayerPrefs.GetInt("NewGame") != 1) return;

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

    private void Left()
    {
        if(PlayerPrefs.GetInt("NewGame") != 1) return;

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

    private void Continue()
    {
        audioManager.Play("confirm");
        sceneSwitcher.LoadLevel();
        screenFade.SetTrigger("Blackscreen");
    }

    private void NewGame()
    {
        audioManager.Play("confirm");
        SetReset();
        sceneSwitcher.LoadLevel();
        newGameButton.NewGame();
        screenFade.SetTrigger("Blackscreen");
    }

    private void Menu()
    {
        audioManager.Play("confirm");
        isInMenu = true;
        isInResetConfirm = false;
        menuCam.enabled = true;
        resetConfirmCam.enabled = false;
    }

    private void ResetConfirm()
    {
        if(PlayerPrefs.GetInt("NewGame") == 1)
        {
            audioManager.Play("confirm");
            isInMenu = false;
            isInResetConfirm = true;
            menuCam.enabled = false;
            resetConfirmCam.enabled = true;
            currentChoice = choices[1];
        }
        else if(PlayerPrefs.GetInt("NewGame") != 1)
        {
            NewGame();
        }
    }
}

