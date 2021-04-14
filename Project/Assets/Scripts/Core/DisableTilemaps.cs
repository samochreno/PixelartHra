using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DisableTilemaps : MonoBehaviour
{
    [SerializeField] TilemapRenderer hitboxRenderer;
    [SerializeField] DebugSwitch debugSwitch;

    void Awake()
    {
        if(debugSwitch.debugMode == true)
        {
            TilemapsON();
        }
        else
        {
            TilemapsOFF();
        }
    }

    public void TilemapsON()
    {
        hitboxRenderer.enabled = true;
        foreach(Transform child in transform)
        {
            (child.gameObject).GetComponent<TilemapRenderer>().enabled = true;
        }
    }

    public void TilemapsOFF()
    {
        hitboxRenderer.enabled = false;
        foreach(Transform child in transform)
        {
            (child.gameObject).GetComponent<TilemapRenderer>().enabled = false;
        }
    }
}
