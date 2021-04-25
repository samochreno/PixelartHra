using Yarn.Unity;
using UnityEngine;
using Febucci.UI;

public class DialogueControls : MonoBehaviour
{
    [SerializeField] TMPro.TMP_Text dialogue = null;
    [SerializeField] DialogueUI dialogueUI = null;
    TMPro.TMP_Text[] options;
    int optionSize;
    int currentOption;
    bool isOptionDisplayed;
    [SerializeField] GameManager gameManager;
    [SerializeField] OptionsDots dot1, dot2;
    AudioManager audioManager;
    [SerializeField] TextAnimatorPlayer textAnimatorPlayer;
    public bool isTypeWriting;

    void Awake()
    {
        isOptionDisplayed = false;
        optionSize = dialogueUI.optionButtons.Count;
        currentOption = 0;
        options = new TMPro.TMP_Text[optionSize];
        for (int i = 0; i < optionSize; i++)
        {
            options[i] = dialogueUI.optionButtons[i].GetComponentInChildren<TMPro.TMP_Text>();
        }
        audioManager = gameManager.gameObject.GetComponent<AudioManager>();
    }

    void Update()
    {
        ControlOptions();

        if(currentOption == 0)
        {
            dot1.SpriteSelected();
            dot2.SpriteNotSelected();
        }

        if(currentOption == 1)
        {
            dot2.SpriteSelected();
            dot1.SpriteNotSelected();
        }
    }

    void ControlOptions()
    {
        if (isOptionDisplayed)
        {
            ChangeOptions();
            SelectOption();
        }
        else
        {
            Typewriter();
        }
    }

    bool isAxisInUseController;
    bool isAxisInUse;
    bool isAxisInUseController2;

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
        TypewriterStart();
        currentOption = (currentOption + 1) % optionSize;
        dialogue.SetText(options[currentOption].text);
        audioManager.Play("switch");
    }

    void Typewriter()
    {
        if(Input.GetButtonDown("Interact"))
        {
            if(isTypeWriting == true)
            {
                textAnimatorPlayer.SkipTypewriter();
                isTypeWriting = false;
            }
            else if(isTypeWriting == false)
            {
                dialogueUI.MarkLineComplete();
            }
        }
    }

    public void TypewriterStart()
    {
        isTypeWriting = true;
    }
    
    public void TypewriterDone()
    {
        isTypeWriting = false;
    }

    void SelectOption()
    {
        if(Input.GetButtonDown("Interact"))
        {
            if(isTypeWriting == false)
            {
                dialogueUI.SelectOption(currentOption);
                ResetCurrentOption();
                audioManager.Play("confirm");
            }
            else if(isTypeWriting == true)
            {
                textAnimatorPlayer.SkipTypewriter();
                isTypeWriting = false;
            }
        }
    }

    void ResetCurrentOption()
    {
        currentOption = 0;
        dialogue.color = new Color32(255, 255, 255, 255);
    }

    public void SetStartingOption()
    {
        dialogue.SetText(options[0].text);
        dialogue.color = new Color32(255 , 255, 255, 255); // Tu mozem zmenit farbu options textu
        audioManager.Play("switch");
    }

    public void SetOptionDisplayed(bool flag)
    {
        isOptionDisplayed = flag;
    }
}