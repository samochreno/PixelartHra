using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DisableTilemaps : MonoBehaviour
{
    void Awake()
    {
        foreach(Transform child in transform)
        {
            (child.gameObject).GetComponent<TilemapRenderer>().enabled = false;
        }
    }
}
