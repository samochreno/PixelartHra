using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class OnKeyboardRoom : MonoBehaviour
{
    [SerializeField] Keyboard keyboard;
    [SerializeField] GameObject player;
    [SerializeField] Vector2 keyboardRoomPosition;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox" || other.gameObject.tag == "FightPlayersHitbox")
        {
            Enter();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox" || other.gameObject.tag == "FightPlayersHitbox")
        {
            Exit();
        }
    }

    public void Enter()
    {
        keyboard.enabled = true;
        player.GetComponent<SpriteRenderer>().enabled = false;
        player.GetComponent<PlayerController>().StopMovement();
        player.transform.position = keyboardRoomPosition;
        keyboard.ResetText();
        Global.isInKeyboardRoom = true;
    }

    public void Exit()
    {
        keyboard.enabled = false;
        player.GetComponent<SpriteRenderer>().enabled = true;
        player.GetComponent<PlayerController>().StartMovement();
        player.transform.position = player.GetComponent<PlayerController>().startingPosition;
        Global.isInKeyboardRoom = false;
    }
}
