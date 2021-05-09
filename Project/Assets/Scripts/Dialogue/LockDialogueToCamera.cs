using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockDialogueToCamera : MonoBehaviour
{
    [SerializeField] Transform dialogue;
    [HideInInspector] public bool isOnTop;

    void LateUpdate()
    {
        if(isOnTop == false) dialogue.position = new Vector2(0f, 35f);
        else if(isOnTop == true) dialogue.position = new Vector2(0f, 42.77778f);
    }
}
