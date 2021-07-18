using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class PlayerController : MonoBehaviour
{
    #region Variables
    private Rigidbody2D body;
    public Animator animator;
    private float playerX, playerY, playerHorizontal, playerVertical;
    public float speed;
    [HideInInspector] public Vector2 movementDirection, movement;

    private bool isMovement()
    {
        if(Global.gameState == GameState.Overworld) return true;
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
        speed = Global.defaultPlayerSpeed;
    }
    #endregion

    #region Movement 
    private void Update()
    {
        if(Global.gameState == GameState.Cutscene) return;

        if(body.velocity.magnitude > 0) animator.SetBool("isMoving", true);
        else if(body.velocity.magnitude == 0) animator.SetBool("isMoving", false);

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
        if(Global.gameState == GameState.Cutscene) return;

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
        if(Global.inputManager.GetKey("Left") == false && Global.inputManager.GetKey("Right") == false) movementDirection.x = 0;
        else if(Global.inputManager.GetKey("Left") == true && Global.inputManager.GetKey("Right") == false) movementDirection.x = -1f;
        else if(Global.inputManager.GetKey("Left") == false && Global.inputManager.GetKey("Right") == true) movementDirection.x = 1f;
        else if(Global.inputManager.GetKey("Left") == true && Global.inputManager.GetKey("Right") == true) movementDirection.x = 0;
        else if(Global.inputManager.GetKey("Left") == false && Global.inputManager.GetKey("Right") == false) movementDirection.x = 0;

        if(Global.inputManager.GetKey("Down") == false && Global.inputManager.GetKey("Up") == false) movementDirection.y = 0;
        else if(Global.inputManager.GetKey("Down") == true && Global.inputManager.GetKey("Up") == false) movementDirection.y = -1f;
        else if(Global.inputManager.GetKey("Down") == false && Global.inputManager.GetKey("Up") == true) movementDirection.y = 1f;
        else if(Global.inputManager.GetKey("Down") == true && Global.inputManager.GetKey("Up") == true) movementDirection.y = 0;
        else if(Global.inputManager.GetKey("Down") == false && Global.inputManager.GetKey("Up") == false) movementDirection.y = 0;

        if(Input.GetAxisRaw("Horizontal") > 0) movementDirection.x = 1;
        else if(Input.GetAxisRaw("Horizontal") < 0) movementDirection.x = -1;

        if(Input.GetAxisRaw("Vertical") < 0) movementDirection.y = 1;
        else if(Input.GetAxisRaw("Vertical") > 0) movementDirection.y = -1;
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
            Global.gameState = GameState.Overworld;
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