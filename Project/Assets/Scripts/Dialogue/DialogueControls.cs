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
            ChangeOption();
            SelectOption();
        }
        else
        {
            SkipDialogue();
        }
    }

    void ChangeOption()
    {

        if (Input.GetKeyDown(KeyCode.A))
        {
            currentOption = (currentOption + 1) % optionSize;
            dialogue.SetText("<cspace=" + gameManager.optionsTextSpacing + ">" + options[currentOption].text);
            audioManager.Play("switch");
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            //Move to the previous option
            if (currentOption == 0)
                currentOption = optionSize - 1;
            else
                currentOption = (Mathf.Abs(currentOption - 1) % optionSize);

            dialogue.SetText("<cspace=" + gameManager.optionsTextSpacing + ">" + options[currentOption].text);
            audioManager.Play("switch");
        }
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
            audioManager.Play("switch");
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