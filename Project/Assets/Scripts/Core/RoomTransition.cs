using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomTransition : MonoBehaviour // Room transition
{
    #region Variables
    public float transX, transY;
    GameObject player, panel, panel2;
    Animator ScreenFadeIn, ScreenFadeOut, anim;
    Rigidbody2D body;
    PlayerController playerMovement;

    void Awake()
    {
        panel = GameObject.FindWithTag ("FadeIn");
        panel2 = GameObject.FindWithTag ("FadeOut");
        player = GameObject.FindWithTag ("Player");
    }
    void Start()
    {
        ScreenFadeIn = panel.GetComponent<Animator>();
        ScreenFadeOut = panel2.GetComponent<Animator>();
        anim = player.GetComponent<Animator>();
        body = player.GetComponent<Rigidbody2D>();
        playerMovement = player.GetComponent<PlayerController>();
    }
    #endregion
    
    #region Second half of transition
    IEnumerator CrossFade()
    {
        yield return new WaitForSeconds(0.5f);
        ScreenFadeOut.SetTrigger("FadeOut");
        playerMovement.StartMovement();  
        player.transform.position = new Vector2(transX, transY);
    }
    #endregion
    
    #region First half of transition
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox")
        {
            StartCoroutine(CrossFade());
            ScreenFadeIn.SetTrigger("FadeIn");
            playerMovement.StopMovement();    
        }
    }
    #endregion
}
