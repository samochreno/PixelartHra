using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class PlayerController : MonoBehaviour // Movement, animacia, sprint by default, dialogue manager
{
    #region Variables
    public int HP = 10, maxHP = 10, level = 1, damage = 3;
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
    }

    void FixedUpdate()
    {
        if(isMovement)
        {
            Movement1();
        }
    }

    void Movement1()
    {
        body.velocity = movementDirection * speed; // Cela dlzka animacie (7 framov) = 3,375 / speed a vynasobit cisla za desatinnou ciarkou 60kou

        if (movementDirection != Vector2.zero)
        {
           animator.SetFloat("Horizontal", body.velocity.x);
           animator.SetFloat("Vertical", body.velocity.y);
        }
    }

    void Movement2()
    {
        movementDirection = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        if(Input.GetAxisRaw("ControllerHorizontal") > 0f && Input.GetAxisRaw("ControllerHorizontal") <= 0.50f) movementDirection.x = 0.50f;
        else if(Input.GetAxisRaw("ControllerHorizontal") > 0.50f) movementDirection.x = 1f;
        else if(Input.GetAxisRaw("ControllerHorizontal") < 0f && Input.GetAxisRaw("ControllerHorizontal") >= -0.50f) movementDirection.x = -0.50f;
        else if(Input.GetAxisRaw("ControllerHorizontal") < -0.50f) movementDirection.x = -1f;

        if(Input.GetAxisRaw("ControllerVertical") > 0f && Input.GetAxisRaw("ControllerVertical") <= 0.50f) movementDirection.y = 0.50f;
        else if(Input.GetAxisRaw("ControllerVertical") > 0.50f) movementDirection.y = 1f;
        else if(Input.GetAxisRaw("ControllerVertical") < 0f && Input.GetAxisRaw("ControllerVertical") >= -0.50f) movementDirection.y = -0.50f;
        else if(Input.GetAxisRaw("ControllerVertical") < -0.50f) movementDirection.y = -1f;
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
        if(gameManager.isInCutscene == false)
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

        PlayerPrefs.SetInt("playerHP", HP); // HP
        PlayerPrefs.SetInt("playerMaxHP", maxHP);
    }

    public void Load()
    {
        transform.position = new Vector2(PlayerPrefs.GetFloat("playerX"), PlayerPrefs.GetFloat("playerY")); // Position

        animator.SetFloat("Horizontal", PlayerPrefs.GetFloat("playerHorizontal")); // Facing direction
        animator.SetFloat("Vertical", PlayerPrefs.GetFloat("playerVertical"));

        HP = PlayerPrefs.GetInt("playerHP"); // HP
        maxHP = PlayerPrefs.GetInt("playerMaxHP");
        RefreshHpBar();
    }

    public void Reset()
    {
        PlayerPrefs.SetFloat("playerX", keyboardRoomPosition.x); // Position
        PlayerPrefs.SetFloat("playerY", keyboardRoomPosition.y);

        PlayerPrefs.SetFloat("playerHorizontal", 0); // Facing direction
        PlayerPrefs.SetFloat("playerVertical", 0);

        PlayerPrefs.SetInt("playerHP", 10); // HP
        PlayerPrefs.SetInt("playerMaxHP", 10);
    }
    #endregion

    #region Fight
    void RefreshHpBar()
    {
        healthBar.SetHealth(maxHP, HP);

    }
    public void TakeDamage(int damage)
    {
        HP -= damage;
        RefreshHpBar();
    }
    #endregion
}