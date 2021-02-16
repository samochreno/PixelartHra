using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour // Quit game na esc hold, FPS lock, Load system activator.
{
    private float startTime, timer, holdTime;
    public Animator quitting;
    private bool held = false;
    private string key = "escape";
    public Player playerScript;

    void Start ()
    {
        startTime = 0f;
        timer = 0f;
        holdTime = 1f;
    // Halo preco fps lock
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 30;
    // Load dat
        playerScript.LoadPlayer();
    }
    void Update ()
    {
        if (Input.GetKeyDown(key))
        {
            startTime = Time.time;
            timer = startTime;
        }
        if (Input.GetKey(key) && held == false)
        {
            timer += Time.deltaTime;
            if (timer > (startTime + holdTime))
            {
                held = true;
                ButtonHeld();
            }
        }
    }
    void ButtonHeld()
    {
        Application.Quit();
        Debug.Log("Application was quit");
    }
    void FixedUpdate()
    {
            // Odtialto az po koniec FixedUpdate funkcie je to iba UI na quitting animaciu.
         if (Input.GetKeyDown("escape"))
            {
                quitting.SetTrigger("Holding");
            }
        if (Input.GetKeyUp("escape"))
            {
                quitting.SetTrigger("Release");
            }
    }      
}


