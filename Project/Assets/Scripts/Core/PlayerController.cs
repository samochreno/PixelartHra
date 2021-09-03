using System.Collections;
using UnityEngine;
using Yarn.Unity;

public class PlayerController : MonoBehaviour
{
    #region Variables
    private Rigidbody2D body;
    public Animator animator;
    public float speed;
    [HideInInspector] public Vector2 movementDirection;
    [HideInInspector] public GameObject lastNpc;
    [SerializeField] private GameObject interactObject;
    public Vector2 startingPosition;
    private PixelSnapper pixelSnapper;
    public bool bathroomMirror { get; set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        pixelSnapper = GetComponent<PixelSnapper>();
        speed = Global.defaultPlayerSpeed;
    }
    #endregion

    #region Movement
    private void Update()
    {
        if(Global.gameState == GameState.Cutscene) return;

        if(body.velocity.x > 0.05f || body.velocity.x < -0.05f || body.velocity.y > 0.05f || body.velocity.y < -0.05f) animator.SetBool("isMoving", true);
        else animator.SetBool("isMoving", false);

        if(GetIsMovement() == true)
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

        if(bathroomMirror == true)
        {
            Global.bathroomMirrorPlayer.position = new Vector2(transform.position.x, Global.bathroomMirrorPos.y + (Global.bathroomMirrorPos.y - transform.position.y));
            
            Global.bathroomMirrorAnim.SetFloat("Horizontal", animator.GetFloat("Horizontal"));
            Global.bathroomMirrorAnim.SetFloat("Vertical", animator.GetFloat("Vertical") * -1f);
            Global.bathroomMirrorAnim.SetBool("isMoving", animator.GetBool("isMoving"));
        }
    }

    private void FixedUpdate()
    {
        if(Global.gameState == GameState.Cutscene) return;

        if(GetIsMovement() == true) Movement1();
        
        pixelSnapper.PixelSnap();
    }

    private bool GetIsMovement()
    {
        if(Global.gameState == GameState.Overworld) return true;
        else return false;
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
        if(Global.gameState != GameState.Cutscene) Global.gameState = GameState.Overworld;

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
        PlayerPrefs.SetFloat("PlayerX", transform.position.x);
        PlayerPrefs.SetFloat("PlayerY", transform.position.y);

        PlayerPrefs.SetFloat("PlayerHorizontal", animator.GetFloat("Horizontal"));
        PlayerPrefs.SetFloat("PlayerVertical", animator.GetFloat("Vertical"));
    }

    public void Load()
    {
        transform.position = new Vector2(PlayerPrefs.GetFloat("PlayerX"), PlayerPrefs.GetFloat("PlayerY"));

        animator.SetFloat("Horizontal", PlayerPrefs.GetFloat("PlayerHorizontal"));
        animator.SetFloat("Vertical", PlayerPrefs.GetFloat("PlayerVertical"));
    }

    public void Reset()
    {
        PlayerPrefs.SetFloat("PlayerX", Global.keyboardRoomPos.x);
        PlayerPrefs.SetFloat("PlayerY", Global.keyboardRoomPos.y);

        PlayerPrefs.SetFloat("PlayerHorizontal", 0);
        PlayerPrefs.SetFloat("PlayerVertical", 0);
    }
    #endregion
}