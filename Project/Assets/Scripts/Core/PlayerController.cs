using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class PlayerController : MonoBehaviour
{
    #region Variables
    Rigidbody2D body;
    Animator animator;
    float speed = 4.75f, playerX, playerY, playerHorizontal, playerVertical;
    [HideInInspector] public Vector2 movementDirection, movement;
    bool isMovement;
    [SerializeField] DialogueRunner dialogueRunner;
    [SerializeField] HealthBar healthBar;
    [HideInInspector] public GameObject lastNpc;
    [SerializeField] GameObject interactObject;
    public Vector2 keyboardRoomPosition;
    public Vector2 startingPosition;
    PixelSnapper pixelSnapper;

    void Awake()
    {
        Global.player = gameObject;
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        isMovement = true;
        pixelSnapper = GetComponent<PixelSnapper>();
    }
    #endregion

    #region Movement 
    void Update()
    {
        animator.SetFloat("AnimSpeed", body.velocity.magnitude);

        if(isMovement)
        {
            Movement2();
        }

        pixelSnapper.PixelSnap();
    }

    void FixedUpdate()
    {
        if(isMovement)
        {
            Movement1();
        }
        
        pixelSnapper.PixelSnap();
    }

    void Movement1()
    {
        body.velocity = movementDirection * speed;

        if(movementDirection != Vector2.zero)
        {
           animator.SetFloat("Horizontal", body.velocity.x);
           animator.SetFloat("Vertical", body.velocity.y);
        }
    }

    void Movement2()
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

    public void StopMovement()
    {
        movementDirection = new Vector2(0,0);
        body.velocity = new Vector2(0,0);
        isMovement = false;
        interactObject.SetActive(false);
    }

    public void StartMovement()
    {
        if(Global.gameState != GameState.Cutscene)
        {
            movementDirection = new Vector2(0,0);
            body.velocity = new Vector2(0,0);
            isMovement = true;
            interactObject.SetActive(true);
        }
    }
    #endregion
    
    #region Dialogue
    public void DialogueStart()
    {
        Global.gameState = GameState.Dialogue;
        StopMovement();
    }

    public void DialogueEnd()
    {
        Global.gameState = GameState.Level;
        StartMovement();
        NPCStopTalkingAnimation();
    }

    public void NPCStartTalkingAnimation()
    {
        StartCoroutine(CoStartTalkingAnim());
    }

    IEnumerator CoStartTalkingAnim()
    {
        yield return null;
        lastNpc.GetComponent<NPCScript>().StartTalkingAnimation();
    }

    public void NPCStopTalkingAnimation()
    {
        StartCoroutine(CoStopTalking());
    }

    IEnumerator CoStopTalking()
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