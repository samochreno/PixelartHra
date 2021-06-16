using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockToCamera : MonoBehaviour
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
        objectToLock.position = new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y, 0f);
    }
}
