using System;
using UnityEngine;
using TMPro;
using Cinemachine;

public class MenuManager : MonoBehaviour
{
    [System.Serializable]
    public class Button
    {
        public string button;
        public TMPro.TextMeshPro text;
        public string buttonLeft;
        public string buttonRight;
        public string buttonUp;
        public string buttonDown;
    }

    [SerializeField] private CinemachineVirtualCamera menuCam;
    [SerializeField] private CinemachineVirtualCamera resetConfirmCam;
    [SerializeField] private SceneSwitcher sceneSwitcher;
    [SerializeField] private Animator screenFade;
    [HideInInspector] public Button currentButton;
    public Button[] buttons;
    [HideInInspector] public Button currentChoice;
    public Button[] choices;
    private bool refreshButtons = true;

    private enum MenuState
    {
        Menu,
        ConfirmReset,
        Keybindings
    }

    private MenuState menuState;
    [SerializeField] private GameObject inputManager;
    [SerializeField] private TMP_FontAsset hpWhite;
    [SerializeField] private TMP_FontAsset hpYellow;
    [SerializeField] private TMP_FontAsset hp;
    [SerializeField] GameObject keybindingsObj;
    [SerializeField] private TextMeshPro resetText;

    private void Start()
    {
        PlayerPrefs.SetInt("FirstSession", 0);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        PlayerPrefs.SetInt("Reset", 0);
        currentButton = buttons[0];
        currentChoice = choices[0];

        if(PlayerPrefs.GetInt("NewGame") == 0)
        {
            menuState = MenuState.Keybindings;
            keybindingsObj.SetActive(true);

            currentButton = buttons[1];
            buttons[1].buttonUp = "Reset";
            buttons[1].buttonDown = "Reset";
            resetText.SetText(Global.GetSpacing() + "\n\n\n\n\n\n\nNew Game");

            refreshButtons = false;
        }
        else if(PlayerPrefs.GetInt("NewGame") == 1)
        {
            menuState = MenuState.Menu;
            Menu();
        }

        ColorButtons();
    }

    private void OnEnable()
    {
        InputManager.OnControllerLeft += ControllerLeft;
        InputManager.OnControllerRight += ControllerRight;
        InputManager.OnControllerUp += ControllerUp;
        InputManager.OnControllerDown += ControllerDown;
    }

    private void OnDisable()
    {
        InputManager.OnControllerLeft -= ControllerLeft;
        InputManager.OnControllerRight -= ControllerRight;
        InputManager.OnControllerUp -= ControllerUp;
        InputManager.OnControllerDown -= ControllerDown;
    }

    private void ControllerLeft(object sender, EventArgs e)
    {
        Left();
    }

    private void ControllerRight(object sender, EventArgs e)
    {
        Right();
    }

    private void ControllerUp(object sender, EventArgs e)
    {
        Up();
    }

    private void ControllerDown(object sender, EventArgs e)
    {
        Down();
    }

    private void Update()
    {
        RefreshInput();
        if(menuState == MenuState.Menu && refreshButtons == true) ColorButtons();
        if(menuState == MenuState.ConfirmReset) ColorChoices();
    }

    private void RefreshInput()
    {
        if(Global.inputManager.GetKeyDown("Left") == true) Left();
        if(Global.inputManager.GetKeyDown("Right") == true) Right();
        if(Global.inputManager.GetKeyDown("Up") == true) Up();
        if(Global.inputManager.GetKeyDown("Down") == true) Down(); 

        if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact"))
        {
            if(menuState == MenuState.Menu)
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
            else if(menuState == MenuState.ConfirmReset)
            {
                if(currentChoice.button == "Yes")
                {
                    NewGame();
                }
                else if(currentChoice.button == "No")
                {
                    Menu();
                    Global.audioManager.Play("confirm");
                }
            }
            else if(menuState == MenuState.Keybindings)
            {
                Menu();
                Global.audioManager.Play("confirm");
            }
        }

        if(Global.inputManager.GetKeyDown("Cancel") || Input.GetButtonDown("Cancel"))
        {
            if(menuState == MenuState.ConfirmReset)
            {
                Menu();
                Global.audioManager.Play("confirm");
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
        
        if(menuState == MenuState.Menu)
        {
            try
            {
               Global.audioManager.Play("switch"); 
            }
            catch {}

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

        if(menuState == MenuState.Menu)
        {
            try
            {
               Global.audioManager.Play("switch"); 
            }
            catch {}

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

        if(menuState == MenuState.ConfirmReset)
        {
            try
            {
               Global.audioManager.Play("switch"); 
            }
            catch {}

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

        if(menuState == MenuState.ConfirmReset)
        {
            try
            {
               Global.audioManager.Play("switch"); 
            }
            catch {}
            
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
        Global.audioManager.Play("confirm");
        sceneSwitcher.LoadLevel();
        screenFade.SetTrigger("Blackscreen");
    }

    private void NewGame()
    {
        if(PlayerPrefs.GetInt("NewGame") == 0) PlayerPrefs.SetInt("FirstSession", 1);
        Global.audioManager.Play("confirm");
        screenFade.SetTrigger("Blackscreen");
        PlayerPrefs.SetInt("Reset", 1);
        PlayerPrefs.SetInt("NewGame", 1);
        sceneSwitcher.LoadLevel();
    }

    private void Menu()
    {
        menuState = MenuState.Menu;
        menuCam.enabled = true;
        resetConfirmCam.enabled = false;
        keybindingsObj.SetActive(false);
    }

    private void ResetConfirm()
    {
        if(PlayerPrefs.GetInt("NewGame") == 1)
        {
            Global.audioManager.Play("confirm");
            menuState = MenuState.ConfirmReset;
            menuCam.enabled = false;
            resetConfirmCam.enabled = true;
            currentChoice = choices[0];
        }
        else if(PlayerPrefs.GetInt("NewGame") != 1)
        {
            NewGame();
        }
    }
}

