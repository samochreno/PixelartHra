using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Keyboard : MonoBehaviour
{
    [System.Serializable]
    public class Letter
    {
        public string letter;
        public string letterLeft, letterRight, letterUp, letterDown;
        public TMPro.TextMeshPro text;
    }

    [SerializeField] private CustomVariableStorage variableStorage;
    [SerializeField] private TMPro.TextMeshPro visibleText;
    [SerializeField] private string textBeforeName;
    [SerializeField] private int maxLenght;
    public string text;
    [SerializeField] private OnKeyboardRoom onKeyboardRoom;
    private bool isAxisXInUse, isAxisYInUse, isAxisXInUseController, isAxisYInUseController, isAxisXInUseController2, isAxisYInUseController2;
    private Letter currentLetter;
    public Letter[] letters;

    private void Awake()
    {
        ResetText();
    }

    private void Update()
    {
        RefreshInput();
        ColorLetters();
        RefreshText();
    }

    private void RefreshInput()
    {
        if(InputManager.instance.GetKeyDown("Left") == true) Left();
        if(InputManager.instance.GetKeyDown("Right") == true) Right();
        if(InputManager.instance.GetKeyDown("Up") == true) Up();
        if(InputManager.instance.GetKeyDown("Down") == true) Down();

        if(InputManager.instance.GetKeyDown("Interact"))
        {
            if(currentLetter.letter != "Done" && currentLetter.letter != "Backspace")
            {
                SelectLetter();
            }
            else if(currentLetter.letter == "Done")
            {
                Done();
            }
            else if(currentLetter.letter == "Backspace")
            {
                Backspace();
            }
        }
    }

    private void ColorLetters()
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

    private void Left()
    {
        Global.audioManager.Play("switch");
        foreach(Letter s in letters)
        {
            if(s.letter == currentLetter.letterLeft)
            {
                currentLetter = s;
                break;
            }
        }
    }

    private void Right()
    {
        Global.audioManager.Play("switch");
        foreach(Letter s in letters)
        {
            if(s.letter == currentLetter.letterRight)
            {
                currentLetter = s;
                break;
            }
        }
    }

    private void Up()
    {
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

    private void Done()
    {
        if(text.Length > 0)
        {
            Global.audioManager.Play("confirm");
            variableStorage.TempSave("playerName_" + text);
            onKeyboardRoom.Exit();
        }
    }

    private void SelectLetter()
    {
        if(text.Length < maxLenght)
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
    }
}
