using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomTransition : MonoBehaviour // Room transition
{
    [Header("Transition Positions")]
    public float transX;
    public float transY;
    Animator anim;
    Rigidbody2D body;
    PlayerController playerMovement;

    void Start()
    {
        anim = Global.player.GetComponent<Animator>();
        body = Global.player.GetComponent<Rigidbody2D>();
        playerMovement = Global.player.GetComponent<PlayerController>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox")
        {
            StartCoroutine(SecondHalf());
            playerMovement.StopMovement();
            Global.gameState = GameState.RoomTransition;
            Global.fullscreenPanel.SetTrigger("fadeInTransition");
        }
    }
    
    IEnumerator SecondHalf()
    {
        yield return new WaitForSeconds(0.5f);
        playerMovement.StartMovement();  
        Global.player.transform.position = new Vector2(transX, transY);
        StartCoroutine(AfterFadeOut());
        Global.fullscreenPanel2.SetTrigger("fadeOutTransition");
    }

    IEnumerator AfterFadeOut()
    {
        yield return new WaitForSeconds(0.5f);
        Global.gameState = GameState.Level;
    }
}
