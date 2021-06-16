using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivatorScript : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox")
        {
            Global.activatorStorage.ActivateEvent(GetComponent<Collider2D>());
        }
    }
}
