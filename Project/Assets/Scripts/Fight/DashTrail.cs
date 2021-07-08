using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashTrail : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = Global.fightPlayer.GetComponent<SpriteRenderer>().sprite;
        GetComponent<PixelSnapper>().PixelSnap();
    }

    private void FixedUpdate()
    {
        spriteRenderer.color = new Color(255, 255, 255, spriteRenderer.color.a - 0.02f);

        if(spriteRenderer.color.a <= 0) Destroy(gameObject);
    }
}
