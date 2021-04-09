using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockToCamera : MonoBehaviour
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
        objectToLock.position = new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y, 0f);
    }
}
