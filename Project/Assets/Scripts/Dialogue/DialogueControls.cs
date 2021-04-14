using Yarn.Unity;
using UnityEngine;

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

    void Awake()
    {
        // Flag needed to check when the Options are displayed to enable the controls for them
        isOptionDisplayed = false;
        // Save the number of options available
        optionSize = dialogueUI.optionButtons.Count;
        // Initialize the current index
        currentOption = 0;
        // Initialize the array size to the number of options
        options = new TMPro.TMP_Text[optionSize];
        // Get the TextMeshPro Text components from the option buttons in the DialogueUI 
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
            SkipDialogue();
        }
    }

    bool isAxisInUseController;
    bool isAxisInUse;
    bool isAxisInUseController2;

    void ChangeOptions()
    {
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
    }

    void ChangeOption()
    {
        currentOption = (currentOption + 1) % optionSize;
        dialogue.SetText("<cspace=" + gameManager.optionsTextSpacing + ">" + options[currentOption].text);
        audioManager.Play("switch");
    }

    void SkipDialogue()
    {
        if (Input.GetButtonDown("Interact"))
        {
            dialogueUI.MarkLineComplete();
        }
    }

    void SelectOption()
    {
        if (Input.GetButtonDown("Interact"))
        {
            dialogueUI.SelectOption(currentOption);
            ResetCurrentOption();
            audioManager.Play("confirm");
        }
    }

    void ResetCurrentOption()
    {
        currentOption = 0;
        dialogue.color = new Color32(255, 255, 255, 255);
    }

    public void SetStartingOption()
    {
        dialogue.SetText("<cspace=" + gameManager.optionsTextSpacing + ">" + options[0].text);
        dialogue.color = new Color32(255 , 255, 255, 255); // Tu mozem zmenit farbu options textu
        audioManager.Play("switch");
    }

    public void SetOptionDisplayed(bool flag)
    {
        isOptionDisplayed = flag;
    }
}