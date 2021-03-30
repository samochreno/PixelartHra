using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuitButton : MonoBehaviour
{
    float startTime, timer, holdTime;
    bool held = false;
    [SerializeField] Animator quitting;

    void Awake()
    {
        startTime = 0f;
        timer = 0f;
        holdTime = 1f;    
    }

    void Update()
    {
        if (Input.GetButtonDown("Quit"))
        {
            startTime = Time.time;
            timer = startTime;
        }
        if (Input.GetButton("Quit") && held == false)
        {
            timer += Time.deltaTime;
            if (timer > (startTime + holdTime))
            {
                held = true;
                ButtonHeld();
            }
        }
            // Odtialto az po koniec funkcie je to iba UI na quitting animaciu.
         if (Input.GetButtonDown("Quit"))
            {
                quitting.SetTrigger("Holding");
            }
        if (Input.GetButtonUp("Quit"))
            {
                quitting.SetTrigger("Release");
            }
    }
    void ButtonHeld()
    {
        Application.Quit();
        Debug.Log("Application was quit");
    }
}
