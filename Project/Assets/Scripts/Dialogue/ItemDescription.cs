using System.Collections;
using UnityEngine;

public class ItemDescription : MonoBehaviour
{
    public string description = "Type item description here";
    private bool playerInRange;
    public string letterSound = "defaulttypewriter";
    public string textSpacing = "0.25";
    public string textSpeed = "1";
    private bool playerInDialogueWithThis;
    [HideInInspector] public bool isOnScreen;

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
                if(Global.dialogueIsTyping  == true)
                {
                    DialogueControls.SkipDialogueTypewriter();
                }
                else if(Global.dialogueIsTyping == false)
                {
                    if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact"))
                    {
                        Global.dialogueText.ClearMesh(true);
                        Global.dialogueContainer.SetActive(false);
                        playerInDialogueWithThis = false;
                        Global.gameState = GameState.Overworld;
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
            if(Global.gameState == GameState.Overworld) StartDialogue();
        }
    }

    public void StartDialogue()
    {
        if(Global.gameState != GameState.Cutscene) Global.gameState = GameState.Dialogue;

        if(letterSound != "") Global.currentLetterSound = letterSound;
        else Global.currentLetterSound = Global.defaultLetterSound;

        if(textSpacing != "") Global.gameManager.TextSpacing(textSpacing);
        else Global.gameManager.TextSpacing(Global.defaultTextSpacing);

        if(textSpeed != "") Global.gameManager.TextSpeed(textSpeed);
        else Global.gameManager.TextSpeed("1");
            
        Global.dialogueText.SetText(description);
        StartCoroutine(OpenDialogue());
    }

    private IEnumerator OpenDialogue()
    {
        yield return null;
        Global.dialogueContainer.SetActive(true);
        playerInDialogueWithThis = true;
    }
}
