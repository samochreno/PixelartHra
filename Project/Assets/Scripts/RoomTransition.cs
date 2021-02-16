using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomTransition : MonoBehaviour // Room transition
{
    public float transX, transY;
    public GameObject mainChara, panel;
    private Animator ScreenFade, anim;
    private Rigidbody2D body;

    void Start()
    {
        ScreenFade = panel.GetComponent<Animator>();
        anim = mainChara.GetComponent<Animator>();
        body = mainChara.GetComponent<Rigidbody2D>();
        panel.SetActive(true);
    }
    
    IEnumerator CrossFade()
    {
        yield return new WaitForSeconds(0.5f);
        mainChara.GetComponent<PlayerMovement>().enabled = true;
        mainChara.transform.position = new Vector2(transX, transY);
        ScreenFade.SetTrigger("FadeOut");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            StartCoroutine(CrossFade());
            mainChara.GetComponent<PlayerMovement>().enabled = false;
            anim.SetFloat("AnimSpeed", 0f);
            ScreenFade.SetTrigger("FadeIn");
            body.velocity = new Vector2(0,0);
        }
    }
}
