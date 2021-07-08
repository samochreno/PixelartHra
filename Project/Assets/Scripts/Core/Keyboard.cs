using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Keyboard : MonoBehaviour
{
    private enum KeyboardState
    {
        Keyboard,
        Confirm,
    }

    [System.Serializable]
    public class Letter
    {
        public string letter;
        public string letterLeft, letterRight, letterUp, letterDown;
        public TMPro.TextMeshPro text;
    }

    [SerializeField] private TMPro.TextMeshPro visibleText;
    [SerializeField] private string textBeforeName;
    [SerializeField] private int maxLength;
    [SerializeField] private string text;
    [SerializeField] private OnKeyboardRoom onKeyboardRoom;
    private bool isAxisXInUse, isAxisYInUse, isAxisXInUseController, isAxisYInUseController, isAxisXInUseController2, isAxisYInUseController2;
    private Letter currentLetter;
    public Letter[] letters;
    [SerializeField] private GameObject confirmObj, blackscreen;
    private KeyboardState state;
    private int choiceInt;
    [SerializeField] private TextMeshPro choiceText1, choiceText2, confirmText;
    [SerializeField] private Sprite introImage;

    private void Awake()
    {
        ResetText();
        confirmObj.SetActive(false);
        blackscreen.SetActive(false);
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
        ColorLetters();
        RefreshText();
    }

    private void RefreshInput()
    {
        if(Global.inputManager.GetKeyDown("Left") == true) Left();
        if(Global.inputManager.GetKeyDown("Right") == true) Right();
        if(Global.inputManager.GetKeyDown("Up") == true) Up();
        if(Global.inputManager.GetKeyDown("Down") == true) Down();

        if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact"))
        {
            if(state == KeyboardState.Keyboard)
            {
                if(currentLetter.letter != "Done" && currentLetter.letter != "Backspace")
                {
                    SelectLetter();
                }
                else if(currentLetter.letter == "Done")
                {
                    Confirm();
                }
                else if(currentLetter.letter == "Backspace")
                {
                    Backspace();
                }
            }
            else if(state == KeyboardState.Confirm)
            {
                if(choiceInt == 0)
                {
                    Global.audioManager.Play("confirm");
                    confirmObj.SetActive(false);
                    state = KeyboardState.Keyboard;
                }
                else if(choiceInt == 1)
                {
                    StartCoroutine(CoDone());
                }
            }
        }
    }

    private void ColorLetters()
    {
        if(state == KeyboardState.Keyboard)
        {
            foreach(Letter s in letters)
            {
                if(currentLetter.letter == s.text.text)
                {
                    s.text.color = Color.yellow;
                }
                else
                {
                    s.text.color = Color.white;
                }
            }
        }
        else if(state == KeyboardState.Confirm)
        {
            if(choiceInt == 0)
            {
                choiceText1.color = Color.yellow;
                choiceText2.color = Color.white;
            }
            else if(choiceInt == 1)
            {
                choiceText1.color = Color.white;
                choiceText2.color = Color.yellow;
            }
        }
    }

    private void Left()
    {
        if(Global.gameState != GameState.KeyboardRoom) return;

        Global.audioManager.Play("switch");

        if(state == KeyboardState.Keyboard)
        {
            foreach(Letter s in letters)
            {
                if(s.letter == currentLetter.letterLeft)
                {
                    currentLetter = s;
                    break;
                }
            }
        }
        else if(state == KeyboardState.Confirm)
        {
            if(choiceInt == 0) choiceInt = 1;
            else if(choiceInt == 1) choiceInt = 0;
        }
    }

    private void Right()
    {
        if(Global.gameState != GameState.KeyboardRoom) return;

        Global.audioManager.Play("switch");

        if(state == KeyboardState.Keyboard)
        {
            foreach(Letter s in letters)
            {
                if(s.letter == currentLetter.letterRight)
                {
                    currentLetter = s;
                    break;
                }
            }
        }
        else if(state == KeyboardState.Confirm)
        {
            if(choiceInt == 0) choiceInt = 1;
            else if(choiceInt == 1) choiceInt = 0;
        }
    }

    private void Up()
    {
        if(Global.gameState != GameState.KeyboardRoom) return;
        if(state != KeyboardState.Keyboard) return;

        Global.audioManager.Play("switch");

        foreach(Letter s in letters)
        {
            if(s.letter == currentLetter.letterUp)
            {
                currentLetter = s;
                break;
            }
        }
    }

    private void Down()
    {
        if(Global.gameState != GameState.KeyboardRoom) return;
        if(state != KeyboardState.Keyboard) return;

        Global.audioManager.Play("switch");

        foreach(Letter s in letters)
        {
            if(s.letter == currentLetter.letterDown)
            {
                currentLetter = s;
                break;
            }
        }
    }

    private void Backspace()
    {
        if(text.Length > 0)
        {
            Global.audioManager.Play("confirm");
            text = text.Substring(0, text.Length - 1);
        }
    }

    private void Confirm()
    {
        if(text.Length > 0)
        {
            state = KeyboardState.Confirm;
            Global.audioManager.Play("confirm");
            confirmObj.SetActive(true);
            choiceInt = 0;
            confirmText.SetText($"<cspace={Global.defaultTextSpacing}>Is <color=yellow>{text}</color> correct?");
        }
    }

    private IEnumerator CoDone()
    {
        Global.gameState = GameState.Cutscene;
        Global.audioManager.Play("confirm");
        Global.gameManager.ShakeCamera(1f, 0.2f);
        yield return new WaitForSeconds(0.2f);
        Global.gameManager.ShakeCamera(5f, 0.2f);
        yield return new WaitForSeconds(0.2f);
        Global.gameManager.ShakeCamera(10f, 0.2f);
        yield return new WaitForSeconds(0.2f);
        Global.gameManager.ShakeCamera(20f, 0.2f);
        yield return new WaitForSeconds(0.2f);
        Global.gameManager.ShakeCamera(10f, 0.2f);
        yield return new WaitForSeconds(0.2f);
        Global.gameManager.ShakeCamera(5f, 0.2f);
        yield return new WaitForSeconds(0.2f);
        Global.audioManager.Play("hit");
        blackscreen.SetActive(true);
        yield return new WaitForSeconds(2.5f);
        Global.audioManager.Play("hit");
        blackscreen.GetComponent<SpriteRenderer>().sprite = introImage;
        yield return new WaitForSeconds(2.5f);
        Done();
        Global.audioManager.Play("hit");
        yield return new WaitForSeconds(0.05f);
        blackscreen.SetActive(false);
        Global.gameState = GameState.Overworld;
    }

    private void Done()
    {
        confirmObj.SetActive(false);
        Global.variableStorage.TempSave("playerName_" + text);
        onKeyboardRoom.Exit();
    }

    private void SelectLetter()
    {
        if(text.Length < maxLength)
        {
            text = text + currentLetter.letter;
            Global.audioManager.Play("confirm");
        }
    }

    private void RefreshText()
    {
        visibleText.text = textBeforeName + text;
    }

    public void ResetText()
    {
        text = "";
        currentLetter = letters[0];
        state = KeyboardState.Keyboard;
    }
}
