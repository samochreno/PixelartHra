using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnBasementRoom : MonoBehaviour
{
    public void Enter()
    {
        Global.playerController.speed = Global.defaultPlayerSpeed * 0.85f;
    }

    public void Exit()
    {
        Global.playerController.speed = Global.defaultPlayerSpeed;
    }
}
