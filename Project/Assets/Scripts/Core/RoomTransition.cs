using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomTransition : MonoBehaviour // Room transition
{
    [Header("Transition Positions")]
    public float transX;
    public float transY;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox")
        {
            StartCoroutine(SecondHalf());
            Global.gameState = GameState.RoomTransition;
            Global.fullscreenPanel.SetTrigger("fadeInTransition");
        }
    }
    
    private IEnumerator SecondHalf()
    {
        yield return new WaitForSeconds(0.5f);
        Global.player.transform.position = new Vector2(transX, transY);
        Global.fullscreenPanel2.SetTrigger("fadeOutTransition");
        Global.gameState = GameState.Overworld;
    }
}
