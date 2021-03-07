using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GameManager : MonoBehaviour // Quit game na esc hold, FPS lock, Fullscreen toggle
{
    #region Variables
    private float startTime, timer, holdTime;
    public Animator quitting;
    private bool held = false;
    public int fpsLock;
    private SaveSystem saveScript;
    public TilemapRenderer hitboxRenderer;

    void Start ()
    {
        saveScript = gameObject.GetComponent<SaveSystem>();
        startTime = 0f;
        timer = 0f;
        holdTime = 1f;
        hitboxRenderer.enabled = false;
        CursorHide();

        // Fps lock
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = fpsLock;
    }
    void Update()
    {
        Quitting();
    }

    #endregion
    
    #region Esc quit
    void Quitting()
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
            // Odtialto az po koniec FixedUpdate funkcie je to iba UI na quitting animaciu.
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
    #endregion

    #region Disable mouse input

    void CursorHide()
    {
        /* Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked; */
    }

    #endregion

    #region Save options
    // Fullscreen / Windowed
    public void FullscreenYES()
    {
        Screen.SetResolution(1440, 1080, true);
        saveScript.isFullscreen = 1;
    }
    public void FullscreenNO()
    {
        Screen.SetResolution(1440, 1080, false);
        saveScript.isFullscreen = 0;
    }
    #endregion
}