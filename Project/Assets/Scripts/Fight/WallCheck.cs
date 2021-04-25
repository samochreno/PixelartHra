using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallCheck : MonoBehaviour
{
    [SerializeField] FightPlayerController fightPlayerController;

    void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == "Wall")
        {
            fightPlayerController.wall = true;
            print("true");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "Wall")
        {
            fightPlayerController.wall = false;
            print("false");
        }
    }
}
