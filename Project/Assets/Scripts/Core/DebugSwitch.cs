using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugSwitch : MonoBehaviour
{
    public bool debugMode;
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
            debugMode = !debugMode;
        }

        if(debugMode == true)
        {
            debugCanvas.SetActive(true);
            disableTilemaps.TilemapsON();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if(debugMode == false)
        {
            debugCanvas.SetActive(false);
            disableTilemaps.TilemapsOFF();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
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
