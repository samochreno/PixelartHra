using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.Events;

public enum RoomType
{
    Normal,
    Shop,
    FightRoom,
    Keyboard,
}

public class Room : MonoBehaviour
{
    [SerializeField] private RoomType roomType;
    [SerializeField] private UnityEvent onRoomEnter;
    [SerializeField] private UnityEvent onRoomExit;

    private void OnTriggerEnter2D(Collider2D other)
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

            if(onRoomEnter != null) onRoomEnter.Invoke();

            Global.currentRoom = this;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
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

            if(onRoomExit != null) onRoomExit.Invoke();
        }
    }
}