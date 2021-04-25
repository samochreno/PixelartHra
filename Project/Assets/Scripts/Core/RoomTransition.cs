using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomTransition : MonoBehaviour // Room transition
{
    [Header("Transition Positions")]
    public float transX;
    public float transY;
    [Header("Variables")]
    [SerializeField] GameObject player; 
    Animator anim;
    Rigidbody2D body;
    PlayerController playerMovement;
    [SerializeField] GameManager gameManagerScript;
    [SerializeField] Animator fullscreenPanel;
    [SerializeField] Animator fullscreenPanel2;


    void Start()
    {
        anim = player.GetComponent<Animator>();
        body = player.GetComponent<Rigidbody2D>();
        playerMovement = player.GetComponent<PlayerController>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox")
        {
            StartCoroutine(SecondHalf());
            playerMovement.StopMovement();
            gameManagerScript.isInTransition = true;
            fullscreenPanel.SetTrigger("fadeInTransition");
        }
    }
    
    IEnumerator SecondHalf()
    {
        yield return new WaitForSeconds(0.5f);
        playerMovement.StartMovement();  
        player.transform.position = new Vector2(transX, transY);
        StartCoroutine(AfterFadeOut());
        fullscreenPanel2.SetTrigger("fadeOutTransition");
    }

    IEnumerator AfterFadeOut()
    {
        yield return new WaitForSeconds(0.5f);
        gameManagerScript.isInTransition = false;
    }
}
