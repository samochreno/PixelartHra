using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class PlayerController : MonoBehaviour // Movement, animacia, sprint by default, dialogue manager
{
    #region Variables
    Rigidbody2D body;
    Animator animator;
    float speed, playerX, playerY, playerHorizontal, playerVertical;
    [HideInInspector] public Vector2 movementDirection, movement;
    bool SprintByDef, isMovement;
    [SerializeField] SaveSystem saveScript;
    [HideInInspector] public bool isInDialogue;
    [SerializeField] DialogueRunner dialogueRunner;
    [SerializeField] HealthBar healthBar;
    [HideInInspector] public GameObject lastNpc;
    [SerializeField] GameManager gameManager;
    [SerializeField] GameObject interactObject;
    public Vector2 keyboardRoomPosition;
    public Vector2 startingPosition;
    float newPosX, newPosY;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        SprintByDef = false;
        isMovement = true;
    }
    #endregion

    #region Movement 
    void Update()
    {
        animator.SetFloat("AnimSpeed", body.velocity.magnitude);
        if(SprintByDef == false)
        {
            if (Input.GetButtonDown("Sprint")) // Sprint
            {
                speed = 5;
            }
            if(Input.GetButton("Sprint") == false) // Walk
            {
                speed = 3;
            }
        }
        else
        {
            if (Input.GetButtonDown("Sprint")) // Sprint
            {
                speed = 3;
            }
            if(Input.GetButton("Sprint") == false) // Walk
            {
                speed = 5;
            }
        }

        if(isMovement)
        {
            Movement2();
        }

        PixelSnap();
    }

    void FixedUpdate()
    {
        if(isMovement)
        {
            Movement1();
        }
        PixelSnap();
    }

    void Movement1()
    {
        body.velocity = movementDirection * speed; // Cela dlzka animacie (7 framov) = 3,375 / speed a vynasobit cisla za desatinnou ciarkou 60kou

        if(movementDirection != Vector2.zero)
        {
           animator.SetFloat("Horizontal", body.velocity.x);
           animator.SetFloat("Vertical", body.velocity.y);
        }
    }

    void Movement2()
    {
        movementDirection = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        if(Input.GetAxisRaw("ControllerHorizontal") > 0f) movementDirection.x = 1;
        else if(Input.GetAxisRaw("ControllerHorizontal") < 0f) movementDirection.x = -1f;

        if(Input.GetAxisRaw("ControllerVertical") > 0f) movementDirection.y = 1f;
        else if(Input.GetAxisRaw("ControllerVertical") < 0f) movementDirection.y = -1;
    }

    void PixelSnap() // multipleOf = 1 / PPU
    {
        newPosX = Mathf.Round(transform.position.x / Global.pixelSnap) * Global.pixelSnap;
        newPosY = Mathf.Round(transform.position.y / Global.pixelSnap) * Global.pixelSnap;

        transform.position = (new Vector2(newPosX, newPosY));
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
        if(Global.isInCutscene == false)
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
        isInDialogue = true;
        StopMovement();
    }

    public void DialogueEnd()
    {
        isInDialogue = false;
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
        lastNpc.GetComponent<NPCScript>().StopTalkingAnimation();
    }

    #endregion

    #region Save
    // Sprint by default YES / NO
    public void SprintByDefYES()
    {
        SprintByDef = true; // Player
        speed = 0f;

        saveScript.doSprintByDefault = 1; // Save
    }
    public void SprintByDefNO()
    {
        SprintByDef = false; // Player
        speed = 0f;

        saveScript.doSprintByDefault = 0; // Save
    }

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