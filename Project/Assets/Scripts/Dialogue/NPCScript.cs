using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(AutoSpriteSorter))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(NPCSave))]
[RequireComponent(typeof(PixelSnapper))]
public class NPCScript : MonoBehaviour
{
    private bool playerInRange;
    
    [Header("Character info")]
    public string characterName = "";
    [HideInInspector] public string talkToNode;
    public YarnProgram scriptToLoad;
    private DialogueRunner dialogueRunner;
    [HideInInspector] public Animator anim;
    public string letterSound = "defaulttypewriter";
    public string textSpacing = "0.25";
    public string textSpeed = "1";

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

            try
            {
                dialogueRunner.Add(scriptToLoad);  
            }
            catch {}
        }
        dialogueRunner = FindObjectOfType<DialogueRunner>();
        if(isMoving == true && GetComponent<PixelSnapper>() == null) pixelSnapper = gameObject.AddComponent<PixelSnapper>();
        else if(isMoving == true && GetComponent<PixelSnapper>() != null) pixelSnapper = GetComponent<PixelSnapper>();
    }

    private void Start() 
    { 
        if(isMoving == true) StartCoroutine(CoPixelSnap());
    }

    private IEnumerator CoPixelSnap()
    {
        yield return new WaitForSeconds(0.05f);
        pixelSnapper.PixelSnap();
    }

    private void Update() 
    { 
        if(isOnScreen == true) UpdateWhenInRange(); 
    }

    public void UpdateWhenInRange()
    {
        if(playerInRange == true)
        {
            Interact();
            
            if(isRotatable == true)
            {
                if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact"))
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
        if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact") == true)
        {
            if(Global.gameState == GameState.Overworld)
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