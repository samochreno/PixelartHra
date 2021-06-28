using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class OnKeyboardRoom : MonoBehaviour
{
    [SerializeField] private Keyboard keyboard;
    [SerializeField] private GameObject player;
    [SerializeField] private Vector2 keyboardRoomPosition;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox" || other.gameObject.tag == "FightPlayersHitbox")
        {
            Enter();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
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
        Global.gameState = GameState.KeyboardRoom;
        player.transform.position = keyboardRoomPosition;
        keyboard.ResetText();
    }

    public void Exit()
    {
        keyboard.enabled = false;
        player.GetComponent<SpriteRenderer>().enabled = true;
        Global.gameState = GameState.Overworld;
        player.transform.position = player.GetComponent<PlayerController>().startingPosition;
    }
}
