using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockToFightCamera : MonoBehaviour
{
    [SerializeField] private Transform objectToLock;

    private void Awake()
    {
        if(objectToLock == null)
        {
            objectToLock = gameObject.transform;
        }
    }

    private void LateUpdate()
    {
        objectToLock.position = new Vector3(Global.fightCameraFollow.position.x, Global.fightCameraFollow.position.y, 0f);
    }
}
