using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class ItemDescription : MonoBehaviour
{
    // Inspector 
    public string description = "Type item description here.";
    [SerializeField] private string letterSound = "defaulttypewriter";
    [SerializeField] private string textSpacing = "0.25";
    [SerializeField] private string textSpeed = "1";
    [SerializeField] private bool isSavepoint;
    [SerializeField] private UnityEvent onInteract;

    // Not in inspector
    private bool playerInDialogueWithThis;
    private string originalDescription;
    private bool playerInRange;
    [HideInInspector] public bool isOnScreen;

    private void Awake()
    {
        originalDescription = description;
    }

    private void Update() 
    { 
        if(isOnScreen == true) UpdateWhenInRange(); 
    }

    public void UpdateWhenInRange()
    {
        if(playerInRange == true) Interact();

        if(playerInDialogueWithThis == true)
        {
            if(Global.inputManager.GetKeyDown("Interact") || Global.inputManager.GetKey("Cancel") || Input.GetButtonDown("Interact") || Input.GetButton("Cancel"))
            {
                if(Global.dialogueIsTyping == true)
                {
                    DialogueControls.SkipDialogueTypewriter();
                }
                else if(Global.dialogueIsTyping == false)
                {
                    if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact"))
                    {
                        CloseDialogue();
                    }
                }
            }
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("InteractUp") || other.gameObject.CompareTag("InteractDown") || other.gameObject.CompareTag("InteractLeft") || other.gameObject.CompareTag("InteractRight"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("InteractUp") || other.gameObject.CompareTag("InteractDown") || other.gameObject.CompareTag("InteractLeft") || other.gameObject.CompareTag("InteractRight"))
        {
            playerInRange = false;
        }
    }

    private void Interact()
    {
        if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact") == true)
        {
            if(Global.gameState == GameState.Overworld)
            {
                if(Global.GetCanInteract() == true)
                {
                    Global.ResetInteractTimer();
                    onInteract.Invoke();

                    if(string.IsNullOrWhiteSpace(description) == false) StartDialogue();
                }
            }
        }
    }

    public void StartDialogue()
    {
        if(Global.gameState != GameState.Cutscene) Global.gameState = GameState.Dialogue;

        if(letterSound != string.Empty) Global.currentLetterSound = letterSound;
        else Global.currentLetterSound = Global.defaultLetterSound;

        if(textSpacing != string.Empty) Global.gameManager.TextSpacing(textSpacing);
        else Global.gameManager.TextSpacing(Global.defaultTextSpacing);

        if(textSpeed != string.Empty) Global.gameManager.TextSpeed(textSpeed);
        else Global.gameManager.TextSpeed("1");

        Global.dialogueText.SetText(description);
        StartCoroutine(OpenDialogue());
    }

    private IEnumerator OpenDialogue()
    {
        yield return null;
        Global.dialogueContainer.SetActive(true);
        Global.dialogueIsTyping = true;
        playerInDialogueWithThis = true;
    }

    private void CloseDialogue()
    {
        Global.dialogueText.ClearMesh(true);
        Global.dialogueContainer.SetActive(false);
        description = originalDescription;
        Global.gameState = GameState.Overworld;
        playerInDialogueWithThis = false;

        if(isSavepoint == true) Global.OpenSaveMenu();
    }
}
