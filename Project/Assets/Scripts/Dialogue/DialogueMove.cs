using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueMove : MonoBehaviour
{
    [SerializeField] RectTransform bubble, dialogueFace, dot1, dot2;
    [SerializeField] TextSize textSize;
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
            bubble.position = new Vector2(720, 890);
            dialogueFace.position = new Vector2(65, 765);
            dot1.position = new Vector2(665, 750);
            dot2.position = new Vector2(715, 750);
        }
        else if (isInCollider == false)
        {
            bubble.position = new Vector2(720, 190);
            dialogueFace.position = new Vector2(65, 65);
            dot1.position = new Vector2(665, 50);
            dot2.position = new Vector2(715, 50);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox")
        {
            isInCollider = true;
            textSize.isOnTop = true;
            Refresh();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox")
        {
            isInCollider = false;
            textSize.isOnTop = false;
            Refresh();
        }
    }
}
