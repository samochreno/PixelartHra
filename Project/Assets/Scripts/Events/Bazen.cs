using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bazen : MonoBehaviour
{
    [SerializeField] private GameObject stena;

    private void Awake()
    {
        stena.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("PlayersHitbox"))
        {
            Global.playerController.animator.SetBool("Bazen", true);
            stena.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("PlayersHitbox"))
        {
            Global.playerController.animator.SetBool("Bazen", false);
            stena.SetActive(false);
        }
    }
}
