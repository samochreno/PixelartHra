using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class OnKeyboardRoomEnter : MonoBehaviour
{
    [SerializeField] Keyboard keyboard;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox" || other.gameObject.tag == "FightPlayersHitbox")
        {
            keyboard.enabled = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox" || other.gameObject.tag == "FightPlayersHitbox")
        {
            keyboard.enabled = false;
        }
    }
}
