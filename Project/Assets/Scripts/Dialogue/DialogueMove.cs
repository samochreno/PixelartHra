using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueMove : MonoBehaviour
{
    // [SerializeField] RectTransform bubble, dialogueFace, dot1, dot2;
    [SerializeField] TextSize textSize;
    [SerializeField] LockDialogueToCamera lockScript;
    bool isInCollider;

    void Start()
    {
        Refresh();
        isInCollider = false;
    }
    void Refresh()
    {
        if(isInCollider == true)
        {
            lockScript.isOnTop = true;
        }
        else if (isInCollider == false)
        {
            lockScript.isOnTop = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox")
        {
            isInCollider = true;
            Refresh();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox")
        {
            isInCollider = false;
            Refresh();
        }
    }
}
