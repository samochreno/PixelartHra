using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class NPCScript : MonoBehaviour
{
    private bool playerInRange;
    
    [Header("Character info")]
    public string characterName = "";
    [HideInInspector] public string talkToNode;
    public YarnProgram scriptToLoad;
    private DialogueRunner dialogueRunner;
    private Animator anim;
    public string letterSound;
    public string textSpacing;
    public string textSpeed;

    [Header("Saving stuff (0 = Up, 1 = Down, 2 = Right, 3 = Left)")]
    public bool isMoving = false;
    public bool isRotatable = false;
    public bool hasTalkingAnimation = false;
    [HideInInspector] public int facingSide;
    public int startFacingSide;
    private Vector2 facingDirection;
    private PixelSnapper pixelSnapper;
    [HideInInspector] public bool isOnScreen;

    private void Awake()
    {
        talkToNode = characterName + ".Start";
        anim = GetComponent<Animator>();
        if(scriptToLoad != null)
        {
            Yarn.Unity.DialogueRunner dialogueRunner = FindObjectOfType<Yarn.Unity.DialogueRunner>();
            dialogueRunner.Add(scriptToLoad);
        }
        dialogueRunner = FindObjectOfType<DialogueRunner>();
        pixelSnapper = GetComponent<PixelSnapper>();
    }

    private void Update() { if(isOnScreen == true) UpdateWhenInRange(); }

    public void UpdateWhenInRange()
    {
        if(playerInRange == true)
        {
            Interact();
            
            if(isRotatable == true)
            {
                if(InputManager.instance.GetKeyDown("Interact"))
                {
                    Face();
                }
            }

            if(isMoving == true)
            {
                pixelSnapper.PixelSnap();
            }
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "InteractUp" || other.gameObject.tag == "InteractDown" || other.gameObject.tag == "InteractLeft" || other.gameObject.tag == "InteractRight")
        {
            playerInRange = true;
        }
        if(other.gameObject.tag == "InteractDown")
        {
            facingSide = 0;
        }
        if(other.gameObject.tag == "InteractUp")
        {
            facingSide = 1;
        }
        if(other.gameObject.tag == "InteractRight")
        {
            facingSide = 3;
        }
        if(other.gameObject.tag == "InteractLeft")
        {
            facingSide = 2;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == "InteractUp" || other.gameObject.tag == "InteractDown" || other.gameObject.tag == "InteractLeft" || other.gameObject.tag == "InteractRight")
        {
            playerInRange = true;
        }
        if(other.gameObject.tag == "InteractDown")
        {
            facingSide = 0;
        }
        if(other.gameObject.tag == "InteractUp")
        {
            facingSide = 1;
        }
        if(other.gameObject.tag == "InteractRight")
        {
            facingSide = 3;
        }
        if(other.gameObject.tag == "InteractLeft")
        {
            facingSide = 2;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "InteractUp" || other.gameObject.tag == "InteractDown" || other.gameObject.tag == "InteractLeft" || other.gameObject.tag == "InteractRight")
        {
            playerInRange = false;
        }
    }

    private void Interact()
    {
        if(InputManager.instance.GetKeyDown("Interact"))
        {
            if(Global.gameState == GameState.Level)
            {
                StartDialogue();
            }
        }
    }

    public void StartDialogue()
    {
        if(Global.gameState != GameState.Cutscene) Global.gameState = GameState.Dialogue;

        dialogueRunner.StartDialogue(talkToNode);
        Global.playerController.lastNpc = gameObject;

        if(letterSound != "") Global.currentLetterSound = letterSound;
        else Global.currentLetterSound = Global.defaultLetterSound;

        if(textSpacing != "") Global.gameManager.TextSpacing(textSpacing);
        else Global.gameManager.TextSpacing(Global.defaultTextSpacing);

        if(textSpeed != "") Global.gameManager.TextSpeed(textSpeed);
        else Global.gameManager.TextSpeed("1");
        
    }

    public void Face()
    {
        switch(facingSide)
        {
            case 0:
                facingDirection.x = 0;
                facingDirection.y = 1;
                anim.SetFloat("Horizontal", facingDirection.x);
                anim.SetFloat("Vertical", facingDirection.y);
                break;
            case 1:
                facingDirection.x = 0;
                facingDirection.y = -1;
                anim.SetFloat("Horizontal", facingDirection.x);
                anim.SetFloat("Vertical", facingDirection.y);
                break;
            case 2:
                facingDirection.x = 1;
                facingDirection.y = 0;
                anim.SetFloat("Horizontal", facingDirection.x);
                anim.SetFloat("Vertical", facingDirection.y);
                break;
            case 3:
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

    public void StartTalkingAnimation()
    {
        if(hasTalkingAnimation == true)
        {
            anim.SetBool("isTalking", true);
        }
    }

    public void StopTalkingAnimation()
    {
        if(hasTalkingAnimation == true)
        {
            anim.SetBool("isTalking", false);
        }
    }
}
