using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class NPCScript : MonoBehaviour
{
    GameObject player;
    PlayerController playerMovement;
    bool playerInRange;
    [Header("Character info")]
    public string characterName = "";
    public string talkToNode = "";
    [Header("Optional")]
    public YarnProgram scriptToLoad;
    DialogueRunner dialogueRunner;
    NPCScript target;

    void Awake()
    {
        player = GameObject.FindWithTag("Player");
    }

    void Start()
    {
        playerMovement = player.GetComponent<PlayerController>();

        if (scriptToLoad != null)
        {
            Yarn.Unity.DialogueRunner dialogueRunner = FindObjectOfType<Yarn.Unity.DialogueRunner>();
            dialogueRunner.Add(scriptToLoad);
        }
        dialogueRunner = FindObjectOfType<DialogueRunner>();
        target = GetComponent<NPCScript>();
    }

    void Update()
    {
        Interact();
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Interact")
        {
            playerInRange = true;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "Interact")
        {
            playerInRange = false;
        }
    }

    void Interact()
    {
        // Check input
        if(Input.GetButtonDown("Interact"))
        {
            // Check if player is in range and not already in dialogue
            if(playerInRange && !playerMovement.isInDialogue)
            {
                playerMovement.isInDialogue = true;
                dialogueRunner.StartDialogue(target.talkToNode);
            }
        }
    }
}
