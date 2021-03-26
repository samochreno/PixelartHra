using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GameManager : MonoBehaviour // Quit game na esc hold, FPS lock, Fullscreen toggle
{
    #region Variables
    public string playerName = "kkt";
    [SerializeField] int fpsLock;
    float startTime, timer, holdTime;
    bool held = false;
    SaveSystem saveScript;
    [SerializeField] Animator quitting;
    [SerializeField] TilemapRenderer hitboxRenderer;
    [SerializeField] PlayerController playerMovement;
    [SerializeField] FightPlayerMovement fightPlayerMovement;
    [SerializeField] GameObject playersHitbox, fightPlayersHitbox, fightPlayersHolder, interactObj;
    [SerializeField] bool isInFight;
    public bool isInTransition;
    GameObject reset;

    void Awake()
    {
        reset = GameObject.FindWithTag("Reset");
        hitboxRenderer.enabled = false;
        saveScript = gameObject.GetComponent<SaveSystem>();
        startTime = 0f;
        timer = 0f;
        holdTime = 1f;
        fightPlayersHitbox.SetActive(false);

        // Fps lock
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = fpsLock;
    }

    void Start()
    {
        if(PlayerPrefs.GetInt("Reset") == 0)
        {
            saveScript.Load();  
        }
        if(PlayerPrefs.GetInt("Reset") == 1)
        {
            saveScript.Reset();
        }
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
    #endregion

    #region Save options
    // Fullscreen / Windowed
    public void FullscreenYES()
    {
        Screen.SetResolution(1440, 1080, true);
    }
    public void FullscreenNO()
    {
        Screen.SetResolution(1440, 1080, false);
    }
    #endregion
    
    #region Fight Manager

    public void FightStart()
    {
        // && isInCutscene
        if(playerMovement.isInDialogue == false && isInTransition == false && isInFight == false)
        // If player is in: Dialogue, Transition, Fight, Cutscene? -> The fight wont start
        {
            isInFight = true;

            playerMovement.StopMovement(); // Stop player's movement
            fightPlayerMovement.StartMovement(); // Start fight player's movement

            playersHitbox.SetActive(false); // Turning on / off hitboxes for camera swap
            fightPlayersHitbox.SetActive(true);
            fightPlayersHolder.SetActive(false);

            interactObj.SetActive(false); // Turning off interact object
        }
    }

    public void FightEnd()
    {
        if(isInFight == true)
        {
            isInFight = false;

            playerMovement.StartMovement(); // Start player's movement
            fightPlayerMovement.StopMovement(); // Stop fight player's movement

            playersHitbox.SetActive(true); // Turning on / off hitboxes for camera swap
            fightPlayersHitbox.SetActive(false);
            fightPlayersHolder.SetActive(true);

            interactObj.SetActive(true); // Turning on interact object
        }
    }

    #endregion
}