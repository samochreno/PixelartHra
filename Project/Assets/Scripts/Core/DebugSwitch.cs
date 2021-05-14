using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugSwitch : MonoBehaviour
{
    [SerializeField] GameObject debugCanvas;
    GameManager gameManager;
    [SerializeField] DisableTilemaps disableTilemaps;
    public bool doDrawConsole;

    void Awake()
    {
        gameManager = GetComponent<GameManager>();
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Tab))
        {
            Global.debugMode = !Global.debugMode;
        }

        if(Global.debugMode == true)
        {
            debugCanvas.SetActive(true);
            disableTilemaps.TilemapsON();
        }
        else if(Global.debugMode == false)
        {
            debugCanvas.SetActive(false);
            disableTilemaps.TilemapsOFF();
            doDrawConsole = false;
        }

        if(doDrawConsole == true)
        {
            gameObject.GetComponent<ConsoleToGUI>().enabled = true;
        }
        else
        {
            gameObject.GetComponent<ConsoleToGUI>().enabled = false;
        }
    }

    public void DrawConsole()
    {
        doDrawConsole = !doDrawConsole;
    }
}
