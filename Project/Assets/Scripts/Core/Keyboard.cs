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

    [System.Serializable]
    public class Hovno
    {
        public string menoHovna;
        public int smradlavostHovna;
    }

    public Hovno[] hovna;

    void Start()
    {
        foreach(Hovno h in hovna)
        {
            if(h.smradlavostHovna > 5)
            {
                Debug.Log(h.menoHovna + " je veľmi smradlavé hovno");
            }
        }
    }

    [SerializeField] CustomVariableStorage variableStorage;
    [SerializeField] TMPro.TextMeshPro visibleText;
    [SerializeField] string textBeforeName;
    [SerializeField] AudioManager audioManager;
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
        #region PC Input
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
        #endregion

        #region Controller Input 1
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
        #endregion

        #region Controller Input 2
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
        #endregion

        if(Input.GetButtonDown("Interact"))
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
        audioManager.Play("switch");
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
        audioManager.Play("switch");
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
        audioManager.Play("switch");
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
        audioManager.Play("switch");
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
            audioManager.Play("confirm");
            text = text.Substring(0, text.Length - 1);
        }
    }

    void Done()
    {
        if(text.Length > 0)
        {
            audioManager.Play("confirm");
            variableStorage.TempSave("playerName_" + text);
            onKeyboardRoom.Exit();
        }
    }

    void SelectLetter()
    {
        if(text.Length < maxLenght)
        {
            text = text + currentLetter.letter;
            audioManager.Play("confirm");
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
