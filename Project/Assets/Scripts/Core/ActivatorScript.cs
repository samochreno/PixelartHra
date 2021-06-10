using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivatorScript : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox")
        {
            Global.activatorStorage.ActivateEvent(GetComponent<Collider2D>());
        }
    }
}
