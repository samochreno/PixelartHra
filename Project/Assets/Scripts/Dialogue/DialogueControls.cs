using UnityEngine;
using TMPro;
using System;

public class DialogueControls : MonoBehaviour
{
    [SerializeField] private TMP_Text choiceText1;
    [SerializeField] private TMP_Text choiceText2;
    [SerializeField] private TMP_Text option1;
    [SerializeField] private TMP_Text option2;
    private int optionSize;
    private int currentOption;
    private bool isOptionDisplayed;

    private void Awake()
    {
        Global.choiceText1 = choiceText1;
        Global.choiceText2 = choiceText2;
    }

    private void Start()
    {
        isOptionDisplayed = false;
        optionSize = Global.dialogueUI.optionButtons.Count;
        currentOption = 0;
    }

    private void OnEnable()
    {
        InputManager.OnControllerLeft += ControllerLeft;
        InputManager.OnControllerRight += ControllerRight;
    }

    private void OnDisable()
    {
        InputManager.OnControllerLeft -= ControllerLeft;
        InputManager.OnControllerRight -= ControllerRight;
    }

    private void ControllerLeft(object sender, EventArgs e)
    {
        ChangeOption();
    }

    private void ControllerRight(object sender, EventArgs e)
    {
        ChangeOption();
    }

    private void Update()
    {
        ChangeOptions();

        if(Global.inputManager.GetKeyDown("Interact") || Global.inputManager.GetKey("Cancel") || Input.GetButtonDown("Interact") || Input.GetButton("Cancel"))
        {
            if(isOptionDisplayed == true)
            {
                if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact")) SelectCurrentOption();
            }
            else
            {
                if(Global.dialogueIsTyping == true)
                {
                    SkipDialogueTypewriter();
                }
                else
                {
                    if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact")) Global.dialogueUI.MarkLineComplete();
                }
            }
        }
    }

    private void ChangeOptions()
    {
        if(Global.inputManager.GetKeyDown("Left")) ChangeOption();
        
        if(Global.inputManager.GetKeyDown("Right")) ChangeOption();
    }

    private void ChangeOption()
    {
        if(isOptionDisplayed == false) return;
        
        Global.audioManager.Play("switch");

        if(currentOption == 0) currentOption = 1;
        else if(currentOption == 1) currentOption = 0;

        if(currentOption == 0)
        {
            Choice1();
        }

        if(currentOption == 1)
        {
            Choice2();
        }
    }


    private void SelectCurrentOption()
    {
        Global.audioManager.Play("confirm");
        Global.dialogueUI.SelectOption(currentOption);
        ResetCurrentOption();
    }

    private void ResetCurrentOption()
    {
        Choice1();
        currentOption = 0;
        ClearChoices();
    }

    public void SetStartingOption()
    {
        Global.dialogueText.SetText(string.Empty);
        Choice1();
        choiceText1.SetText(Global.GetSpacing() + option1.text);
        choiceText2.SetText(Global.GetSpacing() + option2.text);
        Global.audioManager.Play("switch");
    }

    public void SetOptionDisplayed(bool flag)
    {
        isOptionDisplayed = flag;
    }

    private void Choice1()
    {
        choiceText1.font = Global.hpYellow;
        choiceText1.color = Color.yellow;
        choiceText2.font = Global.hpWhite;
        choiceText2.color = Color.white;
    }

    private void Choice2()
    {
        choiceText1.font = Global.hpWhite;
        choiceText1.color = Color.white;
        choiceText2.font = Global.hpYellow;
        choiceText2.color = Color.yellow;
    }

    private void ClearChoices()
    {
        choiceText1.SetText(string.Empty);
        choiceText2.SetText(string.Empty);
    }

    public static void SkipDialogueTypewriter()
    {
        Global.dialogueAnimatorPlayer.SkipTypewriter();
    }
}