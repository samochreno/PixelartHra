using Yarn.Unity;
using UnityEngine;
using Febucci.UI;
using TMPro;

public class DialogueControls : MonoBehaviour
{
    [SerializeField] TMPro.TMP_Text dialogue, choiceText1, choiceText2;
    [SerializeField] TMPro.TMP_Text option1, option2;
    int optionSize;
    int currentOption;
    bool isOptionDisplayed;
    [SerializeField] TMP_FontAsset HPWhite, HPYellow;
    bool isAxisInUseController, isAxisInUse, isAxisInUseController2;

    void Start()
    {
        isOptionDisplayed = false;
        optionSize = Global.dialogueUI.optionButtons.Count;
        currentOption = 0;
    }

    void Update()
    {
        if(isOptionDisplayed)
        {
            ChangeOptions();
        }

        if(InputManager.instance.GetKeyDown("Interact") || InputManager.instance.GetKeyDown("Cancel"))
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

    void ChangeOptions()
    {
        if(InputManager.instance.GetKeyDown("Left")) ChangeOption();
        if(InputManager.instance.GetKeyDown("Right")) ChangeOption();
    }

    void ChangeOption()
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


    void SelectCurrentOption()
    {
        Global.dialogueUI.SelectOption(currentOption);
        ResetCurrentOption();
        Global.audioManager.Play("confirm");
    }

    void ResetCurrentOption()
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

    void Choice1()
    {
        choiceText1.font = HPYellow;
        choiceText1.color = Color.yellow;
        choiceText2.font = HPWhite;
        choiceText2.color = Color.white;
    }

    void Choice2()
    {
        choiceText1.font = HPWhite;
        choiceText1.color = Color.white;
        choiceText2.font = HPYellow;
        choiceText2.color = Color.yellow;
    }

    void ClearChoices()
    {
        choiceText1.text = "";
        choiceText2.text = "";
    }

    public static void SkipDialogueTypewriter()
    {
        Global.dialogueAnimatorPlayer.SkipTypewriter();
    }
}