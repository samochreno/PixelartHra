using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Footstep : MonoBehaviour
{
    private int count;
    [SerializeField] private bool isMirrorPlayer;

    public void FootstepSound()
    {
        if(isMirrorPlayer) return;

        if(count % 2 == 0) Footstep1(); 
        else if(count % 2 == 1) Footstep2(); 

        count += 1;
    }

    public void Footstep1()
    {
        switch(Global.currentRoom.roomType)
        {
            case RoomType.House:
                Global.audioManager.Play("footstep1");
                break;
            case RoomType.Basement:
                Global.audioManager.Play("footstep3");
                break;
        }
    }

    public void Footstep2()
    {
        switch(Global.currentRoom.roomType)
        {
            case RoomType.House:
                Global.audioManager.Play("footstep2");
                break;
            case RoomType.Basement:
                Global.audioManager.Play("footstep4");
                break;
        }
    }
}
