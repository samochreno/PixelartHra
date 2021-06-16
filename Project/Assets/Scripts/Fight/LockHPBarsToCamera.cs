using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class LockHPBarsToCamera : MonoBehaviour
{
    [SerializeField] private Transform blackscreen, tiredBarAnimation, playerBar, enemyBar, tiredBar, cameraFollow;

    private void FixedUpdate()
    {
        playerBar.position = new Vector3(cameraFollow.position.x - 3f, cameraFollow.position.y + 4.6f, 0f);
        enemyBar.position = new Vector3(cameraFollow.position.x + 3f, cameraFollow.position.y + 4.6f, 0f);
        tiredBar.position = new Vector3(cameraFollow.position.x + 0.027667f, cameraFollow.position.y - 4.583f, 0f);
        tiredBarAnimation.position = new Vector3(cameraFollow.position.x, cameraFollow.position.y, 0f);
        blackscreen.position = new Vector3(cameraFollow.position.x, cameraFollow.position.y, 0f);
    }
}
