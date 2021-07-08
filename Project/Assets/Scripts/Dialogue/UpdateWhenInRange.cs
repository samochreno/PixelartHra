using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateWhenInRange : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "NPC")
        {
            other.gameObject.GetComponent<NPCScript>().isOnScreen = true;
        }

        if(other.gameObject.tag == "ItemDescription")
        {
            other.gameObject.GetComponent<ItemDescription>().isOnScreen = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "NPC")
        {
            other.gameObject.GetComponent<NPCScript>().isOnScreen = false;
        }

        if(other.gameObject.tag == "ItemDescription")
        {
            other.gameObject.GetComponent<ItemDescription>().isOnScreen = false;
        }
    }
}
