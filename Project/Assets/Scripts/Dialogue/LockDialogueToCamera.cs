using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockDialogueToCamera : MonoBehaviour
{
    [SerializeField] Transform dialogue;
    [HideInInspector] public bool isOnTop;

    void LateUpdate()
    {
        if(isOnTop == false) dialogue.position = new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y, 0f);
        else if(isOnTop == true) dialogue.position = new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y + 7.75f, 0f);
    }
}
