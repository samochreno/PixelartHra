using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class NPCScript : MonoBehaviour
{
    [SerializeField] PlayerController playerMovement; 
    bool playerInRange;
    [Header("Character info")]
    public string characterName = "";
    public string talkToNode = "";
    [Header("Optional")]
    public YarnProgram scriptToLoad;
    DialogueRunner dialogueRunner;
    NPCScript target;
    Animator anim;
    [Header("Animator stuff")]
    [SerializeField] bool isRotatable = false;
    [SerializeField] int facingSide;
    Vector2 facingDirection;

    void Awake()
    {
        anim = GetComponent<Animator>();
        if(isRotatable == true)
        {
            Face();
        }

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
        if(playerInRange == true)
        {
            Interact();
            
            if(isRotatable == true)
            {
                if(Input.GetButtonDown("Interact"))
                {
                    Face();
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

        if(other.gameObject.tag == "InteractDown")
        {
            facingSide = 1;
        }

        if(other.gameObject.tag == "InteractUp")
        {
            facingSide = 2;
        }

        if(other.gameObject.tag == "InteractRight")
        {
            facingSide = 4;
        }

        if(other.gameObject.tag == "InteractLeft")
        {
            facingSide = 3;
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

    void Face()
    {
        switch(facingSide)
        {
            case 1:
                facingDirection.x = 0;
                facingDirection.y = 1;
                anim.SetFloat("Horizontal", facingDirection.x);
                anim.SetFloat("Vertical", facingDirection.y);
                break;
            case 2:
                facingDirection.x = 0;
                facingDirection.y = -1;
                anim.SetFloat("Horizontal", facingDirection.x);
                anim.SetFloat("Vertical", facingDirection.y);
                break;
            case 3:
                facingDirection.x = 1;
                facingDirection.y = 0;
                anim.SetFloat("Horizontal", facingDirection.x);
                anim.SetFloat("Vertical", facingDirection.y);
                break;
            case 4:
                facingDirection.x = -1;
                facingDirection.y = 0;
                anim.SetFloat("Horizontal", facingDirection.x);
                anim.SetFloat("Vertical", facingDirection.y);
                break;
            default:
                Debug.LogError("Incorrect side");
                break;     
        }
    }

    public void LoadNode(string NodeToLoad)
    {
        talkToNode = NodeToLoad;
    }
}
