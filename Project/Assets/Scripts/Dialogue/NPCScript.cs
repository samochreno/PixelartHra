using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCScript : MonoBehaviour
{
    #region Variables
    GameObject player;
    PlayerController playerMovement;
    [SerializeField] bool playerInRange;
    Rigidbody2D body;

    void Awake()
    {
        player = GameObject.FindWithTag("Player");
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
                playerMovement.isMovement = false;
                body.velocity = new Vector2(0,0);
                foreach(Transform child in transform) // Turn on Dialogue Runner
                {
                    if(child.tag == "DialogueRunner")
                    {
                        (child.gameObject).SetActive(true);
                    }
                }
            }
        }
    }

    #endregion

    #region Dialogue End
    public void DialogueEnd()
    {
        playerMovement.isInDialogue = false; // Reenable players movement
        playerMovement.isMovement = true;
    }

    #endregion
}
