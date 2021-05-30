using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugSwitch : MonoBehaviour
{
    [SerializeField] GameObject debugCanvas;
    [SerializeField] DisableTilemaps disableTilemaps;
    bool doDrawConsole;
    [SerializeField] ConsoleToGUI consoleToGUI;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.CapsLock))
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
            consoleToGUI.enabled = true;
        }
        else
        {
            consoleToGUI.enabled = false;
        }
    }

    public void DrawConsole()
    {
        doDrawConsole = !doDrawConsole;
    }
}
