using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSwap : MonoBehaviour // Automaticky camera swap na enter room collideru
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox" || other.gameObject.tag == "FightPlayersHitbox")
        {
            foreach(Transform child in transform)
            {
                if(child.tag == "VCam")
                {
                    (child.gameObject).SetActive(true);
                }
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox" || other.gameObject.tag == "FightPlayersHitbox")
        {
            foreach(Transform child in transform)
            {
                if(child.tag == "VCam")
                {
                    (child.gameObject).SetActive(false);
                }
            }
        }
    }
}