using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraSwap : MonoBehaviour // Automaticky camera swap na enter room collideru
{
    [SerializeField] GameManager gameManager;

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox" || other.gameObject.tag == "FightPlayersHitbox")
        {
            foreach(Transform child in transform)
            {
                if(child.tag == "VCam")
                {
                    (child.gameObject).GetComponent<CinemachineVirtualCamera>().enabled = true;
                    gameManager.currentCam = child.GetComponent<CinemachineVirtualCamera>();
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
                    (child.gameObject).GetComponent<CinemachineVirtualCamera>().enabled = false;
                }
            }
        }
    }
}