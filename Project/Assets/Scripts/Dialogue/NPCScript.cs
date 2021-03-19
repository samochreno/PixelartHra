using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class NPCScript : MonoBehaviour
{
    #region Variables
    GameObject player;
    PlayerController playerMovement;
    [SerializeField] bool playerInRange;
    Rigidbody2D body;
    [SerializeField] GameObject dialogueRunnerObj;
    DialogueRunner dialogueRunner;
    [SerializeField] YarnProgram scriptToLoad;

    void Awake()
    {
        player = GameObject.FindWithTag("Player");
        
        DialogueRunner dialogueRunner = FindObjectOfType<Yarn.Unity.DialogueRunner>();
    }
    void Start()
    {
        playerMovement = player.GetComponent<PlayerController>();
        body = player.GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        Interact();
    }
    #endregion
    
    #region Is player in range?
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
    #endregion

    #region Dialogue Start
    void Interact()
    {
        // Check input
        if(Input.GetButtonDown("Interact"))
        {
            // Check if player is in range and not already in dialogue
            if(playerInRange && !playerMovement.isInDialogue)
            {
                playerMovement.isInDialogue = true; // Disable players movement
                playerMovement.StopMovement();
                dialogueRunnerObj.SetActive(true); // Turn on Dialogue Runner
                if (scriptToLoad != null) 
                {
                    dialogueRunner.Add(scriptToLoad);      
                }
            }
        }
    }
    #endregion

    #region Dialogue End
    public void DialogueEnd()
    {
        playerMovement.isInDialogue = false; // Reenable players movement
        playerMovement.StartMovement(); 
    }
    #endregion
}
