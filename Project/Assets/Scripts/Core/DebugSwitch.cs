using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugSwitch : MonoBehaviour
{
    public bool debugMode;
    [SerializeField] GameObject debugCanvas;
    GameManager gameManager;
    [SerializeField] DisableTilemaps disableTilemaps;

    void Awake()
    {
        gameManager = GetComponent<GameManager>();
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Tab))
        {
            debugMode = !debugMode;
        }

        if(debugMode == true)
        {
            debugCanvas.SetActive(true);
            disableTilemaps.TilemapsON();
            gameObject.GetComponent<ConsoleToGUI>().enabled = true;
        }

        if(debugMode == false)
        {
            debugCanvas.SetActive(false);
            disableTilemaps.TilemapsOFF();
            gameObject.GetComponent<ConsoleToGUI>().enabled = false;
        }
    }
}
