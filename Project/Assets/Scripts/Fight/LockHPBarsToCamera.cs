using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class LockHPBarsToCamera : MonoBehaviour
{
    [SerializeField] Transform playerBar, enemyBar, tiredBar, cameraFollow;

    void FixedUpdate()
    {
        playerBar.position = new Vector3(cameraFollow.position.x - 3f, cameraFollow.position.y + 4.6f, 0f);
        enemyBar.position = new Vector3(cameraFollow.position.x + 3f, cameraFollow.position.y + 4.6f, 0f);
        tiredBar.position = new Vector3(cameraFollow.position.x, cameraFollow.position.y - 4.6f, 0f);
    }
}
