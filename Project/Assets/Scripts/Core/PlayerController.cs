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
    public Vector2 movementDirection, movement;
    bool SprintByDef, isMovement;
    SaveSystem saveScript;
    public bool isInDialogue;
    [SerializeField] GameObject gameManagerObj;
    [SerializeField] DialogueRunner dialogueRunner;
    [SerializeField] FightPlayerMovement fightPlayerMovement;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = gameObject.GetComponent<Animator>();
        SprintByDef = false;
        saveScript = gameManagerObj.GetComponent<SaveSystem>();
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
    }
    public void StopMovement()
    {
        isMovement = false;
        body.velocity = new Vector2(0,0); 
    }
    public void StartMovement()
    {
        isMovement = true;
    }
    #endregion
    
    #region Dialogue
    public void DialogueEnd()
    {
        isInDialogue = false;
        isMovement = true;
    }
    public void DialogueStart()
    {
        isInDialogue = true;
        isMovement = false;
        body.velocity = new Vector2(0,0); 
    }
    #endregion

    #region Save
    // Sprint by default YES / NO
    public void SprintByDefYES()
    {
        SprintByDef = true; // Player
        speed = 0f;

        fightPlayerMovement.SprintByDef = true; // Fight player
        fightPlayerMovement.runSpeed = 0;

        saveScript.doSprintByDefault = 1; // Save
    }
    public void SprintByDefNO()
    {
        SprintByDef = false; // Player
        speed = 0f;

        fightPlayerMovement.SprintByDef = false; // Fight player
        fightPlayerMovement.runSpeed = 0;

        saveScript.doSprintByDefault = 0; // Save
    }

    public void Save()
    {
        playerX = transform.position.x; // Position
        playerY = transform.position.y;
        PlayerPrefs.SetFloat("playerX", playerX);
        PlayerPrefs.SetFloat("playerY", playerY);

        PlayerPrefs.SetFloat("playerHorizontal", animator.GetFloat("Horizontal")); // Facing direction
        PlayerPrefs.SetFloat("playerVertical", animator.GetFloat("Vertical"));
    }

    public void Load()
    {
        playerX = PlayerPrefs.GetFloat("playerX"); // Position
        playerY = PlayerPrefs.GetFloat("playerY");
        Vector2 playerLoadPos = new Vector2(playerX, playerY);
        transform.position = playerLoadPos;

        playerHorizontal = PlayerPrefs.GetFloat("playerHorizontal"); // Facing direction
        playerVertical = PlayerPrefs.GetFloat("playerVertical");
        animator.SetFloat("Horizontal", playerHorizontal);
        animator.SetFloat("Vertical", playerVertical);
    }

    public void Reset()
    {
        playerX = 0f; // Position
        playerY = 0f;
        PlayerPrefs.SetFloat("playerX", playerX);
        PlayerPrefs.SetFloat("playerY", playerY);

        PlayerPrefs.SetFloat("playerHorizontal", 0f); // Facing direction
        PlayerPrefs.SetFloat("playerVertical", 0f);
    }
    #endregion
}