using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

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
                    (child.gameObject).GetComponent<CinemachineVirtualCamera>().enabled = true;
                    Global.currentCam = child.GetComponent<CinemachineVirtualCamera>();
                }
            }
            
            if(GetComponent<Parallax>() != null)
            {
                GetComponent<Parallax>().enabled = true;
                GetComponent<Parallax>().Enable();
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

            if(GetComponent<Parallax>() != null)
            {
                GetComponent<Parallax>().Disable();
                GetComponent<Parallax>().enabled = false;
            }
        }
    }
}