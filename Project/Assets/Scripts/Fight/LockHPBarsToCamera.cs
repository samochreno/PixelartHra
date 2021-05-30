using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockHPBarsToCamera : MonoBehaviour
{
    [SerializeField] Transform playerBar, enemyBar;

    void LateUpdate()
    {
        playerBar.position = new Vector3(Camera.main.transform.position.x - 3f, Camera.main.transform.position.y + 4.6f, 0f);
        enemyBar.position = new Vector3(Camera.main.transform.position.x + 3f, Camera.main.transform.position.y + 4.6f, 0f);
    }
}
