using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class PlayerController : MonoBehaviour
{
    #region Variables
    private Rigidbody2D body;
    private Animator animator;
    private float speed = 4.75f, playerX, playerY, playerHorizontal, playerVertical;
    [HideInInspector] public Vector2 movementDirection, movement;

    private bool isMovement()
    {
        if(Global.gameState == GameState.Level) return true;
        else return false;
    }

    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private HealthBar healthBar;
    [HideInInspector] public GameObject lastNpc;
    [SerializeField] private GameObject interactObject;
    public Vector2 keyboardRoomPosition;
    public Vector2 startingPosition;
    private PixelSnapper pixelSnapper;

    private void Awake()
    {
        Global.player = gameObject;
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        pixelSnapper = GetComponent<PixelSnapper>();
    }
    #endregion

    #region Movement 
    private void Update()
    {
        animator.SetFloat("AnimSpeed", body.velocity.magnitude);

        if(isMovement() == true)
        {
            Movement2();
            interactObject.SetActive(true);
        }
        else
        {
            movementDirection = new Vector2(0,0);
            body.velocity = new Vector2(0,0);
            interactObject.SetActive(false);
        }

        pixelSnapper.PixelSnap();
    }

    private void FixedUpdate()
    {
        if(isMovement() == true)
        {
            Movement1();
        }
        
        pixelSnapper.PixelSnap();
    }

    private void Movement1()
    {
        body.velocity = movementDirection * speed;

        if(movementDirection != Vector2.zero)
        {
           animator.SetFloat("Horizontal", body.velocity.x);
           animator.SetFloat("Vertical", body.velocity.y);
        }
    }

    private void Movement2()
    {
        if(InputManager.instance.GetKey("Left") == false && InputManager.instance.GetKey("Right") == false) movementDirection.x = 0;
        else if(InputManager.instance.GetKey("Left") == true && InputManager.instance.GetKey("Right") == false) movementDirection.x = -1f;
        else if(InputManager.instance.GetKey("Left") == false && InputManager.instance.GetKey("Right") == true) movementDirection.x = 1f;
        else if(InputManager.instance.GetKey("Left") == true && InputManager.instance.GetKey("Right") == true) movementDirection.x = 0;
        else if(InputManager.instance.GetKey("Left") == false && InputManager.instance.GetKey("Right") == false) movementDirection.x = 0;

        if(InputManager.instance.GetKey("Down") == false && InputManager.instance.GetKey("Up") == false) movementDirection.y = 0;
        else if(InputManager.instance.GetKey("Down") == true && InputManager.instance.GetKey("Up") == false) movementDirection.y = -1f;
        else if(InputManager.instance.GetKey("Down") == false && InputManager.instance.GetKey("Up") == true) movementDirection.y = 1f;
        else if(InputManager.instance.GetKey("Down") == true && InputManager.instance.GetKey("Up") == true) movementDirection.y = 0;
        else if(InputManager.instance.GetKey("Down") == false && InputManager.instance.GetKey("Up") == false) movementDirection.y = 0;
    }
    #endregion
    
    #region Dialogue
    public void DialogueStart()
    {
        Global.gameState = GameState.Dialogue;
    }

    public void DialogueEnd()
    {
        if(Global.gameState != GameState.Cutscene)
        {
            Global.gameState = GameState.Level;
        }
        
        NPCStopTalkingAnimation();
    }

    public void NPCStartTalkingAnimation()
    {
        StartCoroutine(CoStartTalkingAnim());
    }

    private IEnumerator CoStartTalkingAnim()
    {
        yield return null;
        lastNpc.GetComponent<NPCScript>().StartTalkingAnimation();
    }

    public void NPCStopTalkingAnimation()
    {
        StartCoroutine(CoStopTalking());
    }

    private IEnumerator CoStopTalking()
    {
        yield return null;
        if(lastNpc != null) lastNpc.GetComponent<NPCScript>().StopTalkingAnimation();
    }

    #endregion

    #region Save
    public void Save()
    {
        PlayerPrefs.SetFloat("playerX", transform.position.x); // Position
        PlayerPrefs.SetFloat("playerY", transform.position.y);

        PlayerPrefs.SetFloat("playerHorizontal", animator.GetFloat("Horizontal")); // Facing direction
        PlayerPrefs.SetFloat("playerVertical", animator.GetFloat("Vertical"));
    }

    public void Load()
    {
        transform.position = new Vector2(PlayerPrefs.GetFloat("playerX"), PlayerPrefs.GetFloat("playerY")); // Position

        animator.SetFloat("Horizontal", PlayerPrefs.GetFloat("playerHorizontal")); // Facing direction
        animator.SetFloat("Vertical", PlayerPrefs.GetFloat("playerVertical"));
    }

    public void Reset()
    {
        PlayerPrefs.SetFloat("playerX", keyboardRoomPosition.x); // Position
        PlayerPrefs.SetFloat("playerY", keyboardRoomPosition.y);

        PlayerPrefs.SetFloat("playerHorizontal", 0); // Facing direction
        PlayerPrefs.SetFloat("playerVertical", 0);
    }
    #endregion
}