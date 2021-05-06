using Yarn.Unity;
using UnityEngine;
using Febucci.UI;
using TMPro;

public class DialogueControls : MonoBehaviour
{
    [SerializeField] TMPro.TMP_Text dialogue, choiceText1, choiceText2;
    [SerializeField] DialogueUI dialogueUI;
    [SerializeField] TMPro.TMP_Text option1, option2;
    int optionSize;
    int currentOption;
    bool isOptionDisplayed;
    [SerializeField] GameManager gameManager;
    [SerializeField] OptionsDots dot1, dot2;
    AudioManager audioManager;
    [SerializeField] TextAnimatorPlayer dialogueAnimatorPlayer, choiceAnimatorPlayer1, choiceAnimatorPlayer2;
    [SerializeField] TMP_FontAsset HPWhite, HPYellow;
    bool isAxisInUseController, isAxisInUse, isAxisInUseController2;
    bool DialogueIsTyping;


    void Awake()
    {
        dot1.gameObject.SetActive(false);
        dot2.gameObject.SetActive(false);

        isOptionDisplayed = false;
        optionSize = dialogueUI.optionButtons.Count;
        currentOption = 0;
        audioManager = gameManager.gameObject.GetComponent<AudioManager>();
    }

    void Update()
    {
        if(isOptionDisplayed)
        {
            ChangeOptions();
        }

        if(Input.GetButtonDown("Interact"))
        {
            if(isOptionDisplayed)
            {
                SelectCurrentOption();
            }
            else
            {
                if(DialogueIsTyping == true)
                {
                    SkipDialogueTypewriter();
                }
                else
                {
                    dialogueUI.MarkLineComplete();
                }
            }
        }
    }

    void ChangeOptions()
    {
        #region PC Input
        if(Input.GetAxisRaw("Horizontal") != 0)
        {
            if(isAxisInUse == false)
            {
                ChangeOption();
                isAxisInUse = true;
            }
        }
        if(Input.GetAxisRaw("Horizontal") == 0)
        {
            isAxisInUse = false;
        }
        #endregion
        
        #region Controller Input 1
        if(Input.GetAxisRaw("ControllerHorizontal") != 0)
        {
            if(isAxisInUseController == false)
            {
                ChangeOption();
                isAxisInUseController = true;
            }
        }
        if(Input.GetAxisRaw("ControllerHorizontal") == 0)
        {
            isAxisInUseController = false;
        } 
        #endregion

        #region Controller Input 2
        if(Input.GetAxisRaw("DpadX") != 0)
        {
            if(isAxisInUseController2 == false)
            {
                ChangeOption();
                isAxisInUseController2 = true;
            }
        }
        if(Input.GetAxisRaw("DpadX") == 0)
        {
            isAxisInUseController2 = false;
        }
        #endregion  
    }

    void ChangeOption()
    {
        audioManager.Play("switch");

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
        dialogueUI.SelectOption(currentOption);
        ResetCurrentOption();
        audioManager.Play("confirm");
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
        choiceText1.SetText("<cspace=" + gameManager.defaultTextSpacing + ">" + option1.text);
        choiceText2.SetText("<cspace=" + gameManager.defaultTextSpacing + ">" + option2.text);
        audioManager.Play("switch");
    }

    public void SetOptionDisplayed(bool flag)
    {
        isOptionDisplayed = flag;
    }

    void Choice1()
    {
        dot1.SpriteSelected();
        choiceText1.font = HPYellow;
        choiceText1.color = Color.yellow;
        dot2.SpriteNotSelected();
        choiceText2.font = HPWhite;
        choiceText2.color = Color.white;
    }

    void Choice2()
    {
        dot2.SpriteSelected();
        choiceText1.font = HPWhite;
        choiceText1.color = Color.white;
        dot1.SpriteNotSelected();
        choiceText2.font = HPYellow;
        choiceText2.color = Color.yellow;
    }

    void ClearChoices()
    {
        choiceText1.text = "";
        choiceText2.text = "";
    }

    void SkipDialogueTypewriter()
    {
        dialogueAnimatorPlayer.SkipTypewriter();
        DialogueIsTyping = false;
    }

    public void DialogueIsTypingTrue()
    {
        DialogueIsTyping = true;
    }
    public void DialogueIsTypingFalse()
    {
        DialogueIsTyping = false;
    }
}