using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomTransition : MonoBehaviour // Room transition
{

    public float transX, transY;
    GameObject player, panel, panel2;
    Animator ScreenFadeIn, ScreenFadeOut, anim;
    Rigidbody2D body;
    PlayerController playerMovement;
    GameObject gameManagerObj;
    GameManager gameManagerScript;

    void Awake()
    {
        panel = GameObject.FindWithTag("FadeIn");
        panel2 = GameObject.FindWithTag("FadeOut");
        player = GameObject.FindWithTag("Player");
        gameManagerObj = GameObject.FindWithTag("GameManager");
    }
    void Start()
    {
        ScreenFadeIn = panel.GetComponent<Animator>();
        ScreenFadeOut = panel2.GetComponent<Animator>();
        anim = player.GetComponent<Animator>();
        body = player.GetComponent<Rigidbody2D>();
        playerMovement = player.GetComponent<PlayerController>();
        gameManagerScript = gameManagerObj.GetComponent<GameManager>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox")
        {
            StartCoroutine(SecondHalf());
            ScreenFadeIn.SetTrigger("FadeIn");
            playerMovement.StopMovement();
            gameManagerScript.isInTransition = true;
        }
    }
    IEnumerator SecondHalf()
    {
        yield return new WaitForSeconds(0.5f);
        ScreenFadeOut.SetTrigger("FadeOut");
        playerMovement.StartMovement();  
        player.transform.position = new Vector2(transX, transY);
        StartCoroutine(AfterFadeOut());
    }

    IEnumerator AfterFadeOut()
    {
        yield return new WaitForSeconds(0.5f);
        gameManagerScript.isInTransition = false;
    }
}
