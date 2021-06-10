using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDescription : MonoBehaviour
{
    public string description = "Type item description here";
    bool playerInRange;
    public string letterSound;
    public string textSpacing;
    public string textSpeed;
    bool playerInDialogueWithThis;
    [HideInInspector] public bool isOnScreen;

    void Update() { if(isOnScreen == true) UpdateWhenInRange(); }

    public void UpdateWhenInRange()
    {
        if(playerInRange == true)
        {
            Interact();
        }

        if(playerInDialogueWithThis == true)
        {
            if(InputManager.instance.GetKeyDown("Interact") || InputManager.instance.GetKeyDown("Cancel"))
            {
                if(Global.dialogueIsTyping  == true)
                {
                    DialogueControls.SkipDialogueTypewriter();
                }
                else if(Global.dialogueIsTyping == false)
                {
                    if(InputManager.instance.GetKeyDown("Interact"))
                    {
                        Global.dialogueText.ClearMesh(true);
                        Global.dialogueContainer.SetActive(false);
                        Global.playerController.StartMovement();
                        playerInDialogueWithThis = false;
                        Global.isInDialogue = false;
                    }
                }
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "InteractUp" || other.gameObject.tag == "InteractDown" || other.gameObject.tag == "InteractLeft" || other.gameObject.tag == "InteractRight")
        {
            playerInRange = true;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == "InteractUp" || other.gameObject.tag == "InteractDown" || other.gameObject.tag == "InteractLeft" || other.gameObject.tag == "InteractRight")
        {
            playerInRange = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "InteractUp" || other.gameObject.tag == "InteractDown" || other.gameObject.tag == "InteractLeft" || other.gameObject.tag == "InteractRight")
        {
            playerInRange = false;
        }
    }

    void Interact()
    {
        if(InputManager.instance.GetKeyDown("Interact"))
        {
            if(Global.isInDialogue == false)
            {
                StartDialogue();
            }
        }
    }

    public void StartDialogue()
    {
        if(Global.isInTab == false && Global.isInDialogue == false && Global.isInCutscene == false && Global.isInFight == false && Global.isInTransition == false)
        {
            Global.isInDialogue = true;

            if(letterSound != "") Global.currentLetterSound = letterSound;
            else Global.currentLetterSound = Global.defaultLetterSound;

            if(textSpacing != "") Global.gameManager.TextSpacing(textSpacing);
            else Global.gameManager.TextSpacing(Global.defaultTextSpacing);

            if(textSpeed != "") Global.gameManager.TextSpeed(textSpeed);
            else Global.gameManager.TextSpeed("1");
            
            Global.dialogueText.text = description;
            StartCoroutine(OpenDialogue());
        }
    }

    IEnumerator OpenDialogue()
    {
        yield return null;
        Global.dialogueContainer.SetActive(true);
        Global.playerController.StopMovement();
        playerInDialogueWithThis = true;
    }
}
