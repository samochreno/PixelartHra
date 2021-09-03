using UnityEngine;

public class UpdateWhenInRange : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        switch(other.gameObject.tag)
        {
            case "NPC":
                other.gameObject.GetComponent<NPCScript>().isOnScreen = true;
                break;
            case "ItemDescription":
                other.gameObject.GetComponent<ItemDescription>().isOnScreen = true;
                break;
            case "Interactable":
                other.gameObject.GetComponent<ItemDescription>().isOnScreen = true;
                break;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        switch(other.gameObject.tag)
        {
            case "NPC":
                other.gameObject.GetComponent<NPCScript>().isOnScreen = false;
                break;
            case "ItemDescription":
                other.gameObject.GetComponent<ItemDescription>().isOnScreen = false;
                break;
            case "Interactable":
                other.gameObject.GetComponent<ItemDescription>().isOnScreen = false;
                break;
        }
    }
}
