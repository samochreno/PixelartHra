using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class OnKeyboardRoom : MonoBehaviour
{
    [SerializeField] private Keyboard keyboard;
    [SerializeField] private GameObject player;
    
    public void Enter()
    {
        keyboard.enabled = true;
        player.GetComponent<SpriteRenderer>().enabled = false;
        Global.gameState = GameState.KeyboardRoom;
        player.transform.position = Global.playerController.keyboardRoomPosition;
        keyboard.ResetText();
    }

    public void Exit()
    {
        keyboard.enabled = false;
        player.GetComponent<SpriteRenderer>().enabled = true;
        player.transform.position = player.GetComponent<PlayerController>().startingPosition;
    }
}
