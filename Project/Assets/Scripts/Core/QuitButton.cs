using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuitButton : MonoBehaviour
{
    private float startTime, timer, holdTime;
    private bool held = false;
    [SerializeField] private Animator quitting;

    private void Awake()
    {
        startTime = 0f;
        timer = 0f;
        holdTime = 1f;    
    }

    private void Update()
    {
        if(Global.inventory != null && Global.inventory.isBindingButton == true) return;

        if(InputManager.instance.GetKeyDown("Quit"))
        {
            startTime = Time.time;
            timer = startTime;
        }

        if (InputManager.instance.GetKey("Quit") && held == false)
        {
            timer += Time.deltaTime;
            if (timer > (startTime + holdTime))
            {
                held = true;
                ButtonHeld();
            }
        }
        
        quitting.SetBool("Holding", InputManager.instance.GetKey("Quit"));
    }

    private void ButtonHeld()
    {
        Application.Quit();
        Debug.Log("Application was quit");
    }
}
