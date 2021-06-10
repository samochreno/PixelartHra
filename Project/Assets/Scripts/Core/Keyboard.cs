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

    [SerializeField] CustomVariableStorage variableStorage;
    [SerializeField] TMPro.TextMeshPro visibleText;
    [SerializeField] string textBeforeName;
    [SerializeField] int maxLenght;
    public string text;
    [SerializeField] OnKeyboardRoom onKeyboardRoom;
    bool isAxisXInUse, isAxisYInUse, isAxisXInUseController, isAxisYInUseController, isAxisXInUseController2, isAxisYInUseController2;
    Letter currentLetter;
    public Letter[] letters;

    void Awake()
    {
        ResetText();
    }

    void Update()
    {
        RefreshInput();
        ColorLetters();
        RefreshText();
    }

    void RefreshInput()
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

    void ColorLetters()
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

    void Left()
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

    void Right()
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

    void Up()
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

    void Down()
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

    void Backspace()
    {
        if(text.Length > 0)
        {
            Global.audioManager.Play("confirm");
            text = text.Substring(0, text.Length - 1);
        }
    }

    void Done()
    {
        if(text.Length > 0)
        {
            Global.audioManager.Play("confirm");
            variableStorage.TempSave("playerName_" + text);
            onKeyboardRoom.Exit();
        }
    }

    void SelectLetter()
    {
        if(text.Length < maxLenght)
        {
            text = text + currentLetter.letter;
            Global.audioManager.Play("confirm");
        }
    }

    void RefreshText()
    {
        visibleText.text = textBeforeName + text;
    }

    public void ResetText()
    {
        text = "";
        currentLetter = letters[0];
    }
}
