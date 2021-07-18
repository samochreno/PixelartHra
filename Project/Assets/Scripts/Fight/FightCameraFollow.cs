using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightCameraFollow : MonoBehaviour
{
    private PixelSnapper pixelSnapper;

    private void Awake()
    {
        pixelSnapper = GetComponent<PixelSnapper>();
    }

    private void FixedUpdate()
    {
        Snap();
    }

    private void Snap()
    {
        if(Global.gameState == GameState.Fighting || Global.gameState == GameState.FightPaused)
        {
            try
            {
                if((Global.fightPlayer.transform.position.x + Global.currentEnemy.transform.position.x) / 2 < -8) transform.position = new Vector3(-8, -70, 0);
                else if((Global.fightPlayer.transform.position.x + Global.currentEnemy.transform.position.x) / 2 > 8) transform.position = new Vector3(8, -70, 0);
                else transform.position = new Vector3((Global.fightPlayer.transform.position.x + Global.currentEnemy.transform.position.x) / 2, -70, 0);
            }
            catch
            {
                if(Global.fightPlayer.transform.position.x < -8) transform.position = new Vector3(-8, -70, 0);
                else if(Global.fightPlayer.transform.position.x > 8) transform.position = new Vector3(8, -70, 0);
                else transform.position = new Vector3(Global.fightPlayer.transform.position.x, -70, 0);
            }
        }

        pixelSnapper.PixelSnap();
    }
}
