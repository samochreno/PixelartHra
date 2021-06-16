using Yarn.Unity;
using UnityEngine;
using Febucci.UI;
using TMPro;

public class DialogueControls : MonoBehaviour
{
    [SerializeField] private TMPro.TMP_Text dialogue, choiceText1, choiceText2;
    [SerializeField] private TMPro.TMP_Text option1, option2;
    private int optionSize;
    private int currentOption;
    private bool isOptionDisplayed;
    private bool isAxisInUseController, isAxisInUse, isAxisInUseController2;

    private void Start()
    {
        isOptionDisplayed = false;
        optionSize = Global.dialogueUI.optionButtons.Count;
        currentOption = 0;
    }

    private void Update()
    {
        if(isOptionDisplayed)
        {
            ChangeOptions();
        }

        if(InputManager.instance.GetKeyDown("Interact") || InputManager.instance.GetKey("Cancel"))
        {
            if(isOptionDisplayed)
            {
                if(InputManager.instance.GetKeyDown("Interact")) SelectCurrentOption();
            }
            else
            {
                if(Global.dialogueIsTyping == true)
                {
                    SkipDialogueTypewriter();
                }
                else
                {
                    if(InputManager.instance.GetKeyDown("Interact")) Global.dialogueUI.MarkLineComplete();
                }
            }
        }
    }

    private void ChangeOptions()
    {
        if(InputManager.instance.GetKeyDown("Left")) ChangeOption();
        if(InputManager.instance.GetKeyDown("Right")) ChangeOption();
    }

    private void ChangeOption()
    {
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
        Global.dialogueUI.SelectOption(currentOption);
        ResetCurrentOption();
        Global.audioManager.Play("confirm");
    }

    private void ResetCurrentOption()
    {
        Choice1();
        currentOption = 0;
        ClearChoices();
    }

    public void SetStartingOption()
    {
        dialogue.text = "";
        Choice1();
        choiceText1.SetText("<cspace=" + Global.defaultTextSpacing + ">" + option1.text);
        choiceText2.SetText("<cspace=" + Global.defaultTextSpacing + ">" + option2.text);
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
        choiceText1.text = "";
        choiceText2.text = "";
    }

    public static void SkipDialogueTypewriter()
    {
        Global.dialogueAnimatorPlayer.SkipTypewriter();
    }
}