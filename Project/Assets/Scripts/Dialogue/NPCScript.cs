using System.Collections;
using UnityEngine;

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
    [HideInInspector] public Animator anim;
    public string letterSound = "defaulttypewriter";
    public string textSpacing = "0.25";
    public string textSpeed = "1";

    [Header("Saving stuff (0 = Up, 1 = Down, 2 = Right, 3 = Left)")]
    public bool isMoving = false;
    public bool isRotatable = false;
    public bool hasTalkingAnimation = false;
    [HideInInspector] public Side facingSide;
    public Side startFacingSide = Side.Down;
    private Vector2 facingDirection;
    private PixelSnapper pixelSnapper;
    [HideInInspector] public bool isOnScreen;

    private void Awake()
    {
        talkToNode = characterName + ".Start";
        anim = GetComponent<Animator>();
        pixelSnapper = GetComponent<PixelSnapper>();

        if(scriptToLoad != null)
        {
            try
            {
                Global.dialogueRunner.Add(scriptToLoad);  
            }
            catch {}
        }
    }

    private void Start() 
    { 
        if(isMoving == true) StartCoroutine(CoPixelSnap());
    }

    private IEnumerator CoPixelSnap()
    {
        yield return null;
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

            if(isMoving == true) pixelSnapper.PixelSnap();
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        switch(other.gameObject.tag)
        {
            case "InteractDown":
                playerInRange = true;
                facingSide = Side.Up;
                break;
            case "InteractUp":
                playerInRange = true;
                facingSide = Side.Down;
                break;
            case "InteractLeft":
                playerInRange = true;
                facingSide = Side.Right;
                break;
            case "InteractRight":
                playerInRange = true;
                facingSide = Side.Left;
                break;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("InteractDown") || other.gameObject.CompareTag("InteractUp") || other.gameObject.CompareTag("InteractLeft") || other.gameObject.CompareTag("InteractRight"))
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

        Global.dialogueRunner.StartDialogue(talkToNode);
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
            case Side.Up:
                facingDirection.x = 0;
                facingDirection.y = 1;
                anim.SetFloat("Horizontal", facingDirection.x);
                anim.SetFloat("Vertical", facingDirection.y);
                break;
            case Side.Down:
                facingDirection.x = 0;
                facingDirection.y = -1;
                anim.SetFloat("Horizontal", facingDirection.x);
                anim.SetFloat("Vertical", facingDirection.y);
                break;
            case Side.Right:
                facingDirection.x = 1;
                facingDirection.y = 0;
                anim.SetFloat("Horizontal", facingDirection.x);
                anim.SetFloat("Vertical", facingDirection.y);
                break;
            case Side.Left:
                facingDirection.x = -1;
                facingDirection.y = 0;
                anim.SetFloat("Horizontal", facingDirection.x);
                anim.SetFloat("Vertical", facingDirection.y);
                break;  
            default:
                Debug.LogError("Default is not a valid side");
                break; 
        }
    }

    public void LoadNode(string NodeToLoad)
    {
        talkToNode = NodeToLoad;
    }

    public void StartTalkingAnimation()
    {
        if(hasTalkingAnimation == true) anim.SetBool("isTalking", true);
    }

    public void StopTalkingAnimation()
    {
        if(hasTalkingAnimation == true) anim.SetBool("isTalking", false);
    }
}