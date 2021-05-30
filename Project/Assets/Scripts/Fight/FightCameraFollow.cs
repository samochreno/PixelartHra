using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightCameraFollow : MonoBehaviour
{
    void FixedUpdate()
    {
        if(Global.isInFight)
        {
            try
            {
                transform.position = new Vector2((Global.fightPlayer.transform.position.x + Global.currentEnemy.transform.position.x) / 2, -70);
            }
            catch
            {
                transform.position = new Vector2(Global.fightPlayer.transform.position.x, -70);
            }
        }
    }
}
