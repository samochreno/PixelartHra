using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugSwitch : MonoBehaviour
{
    bool isOnOff = true;
    [SerializeField] GameObject debugCanvas;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Tab))
        {
            isOnOff = !isOnOff;
        }

        if(isOnOff == true)
        {
            debugCanvas.SetActive(true);
        }

        if(isOnOff == false)
        {
            debugCanvas.SetActive(false);
        }
    }
}
