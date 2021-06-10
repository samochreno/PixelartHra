using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockToFightCamera : MonoBehaviour
{
    [SerializeField] Transform objectToLock;

    void Awake()
    {
        if(objectToLock == null)
        {
            objectToLock = gameObject.transform;
        }
    }

    void LateUpdate()
    {
        objectToLock.position = new Vector3(Global.fightCameraFollow.position.x, Global.fightCameraFollow.position.y, 0f);
    }
}
