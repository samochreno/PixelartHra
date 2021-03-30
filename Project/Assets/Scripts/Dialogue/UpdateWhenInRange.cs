using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateWhenInRange : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "NPC")
        {
            other.gameObject.GetComponent<NPCScript>().isOnScreen = true;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == "NPC")
        {
            other.gameObject.GetComponent<NPCScript>().isOnScreen = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "NPC")
        {
            other.gameObject.GetComponent<NPCScript>().isOnScreen = false;
        }
    }
}
