using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Yarn.Unity;

public class GameManager : MonoBehaviour // Quit game na esc hold, FPS lock, Fullscreen toggle
{
    #region Variables
    public string playerName = "kkt";
    [SerializeField] int fpsLock, vSyncCountLock;
    SaveSystem saveScript;
    public string npcTextSpacing = "0.25";
    public string optionsTextSpacing = "0.25";
    [SerializeField] TilemapRenderer hitboxRenderer;
    [SerializeField] PlayerController playerMovement;
    [SerializeField] FightPlayerMovement fightPlayerMovement;
    [SerializeField] GameObject playersHitbox, fightPlayersHitbox, fightPlayersHolder, interactObj;
    [SerializeField] bool isInFight;
    public bool isInTransition;
    GameObject reset;
    [SerializeField] FightManager fightManager;
    public float fightPlayerSpawnPos;
    public int publicEnemyID;
    [SerializeField] DialogueUI dialogueUI;

    void Awake()
    {
        reset = GameObject.FindWithTag("Reset");
        hitboxRenderer.enabled = false;
        saveScript = gameObject.GetComponent<SaveSystem>();
        fightPlayersHitbox.SetActive(false);

        // Quality Settings
        QualitySettings.vSyncCount = vSyncCountLock; // 0 = unlimited, 1 = 60fps, 2 = 30fps, 3 = 20fps, 4 = 15fps...
        Application.targetFrameRate = fpsLock;
        // Screen.SetResolution(1440, 1080, true);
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
            fightPlayerMovement.gameObject.transform.position = new Vector2(fightPlayerSpawnPos, 47.51543f);

            isInFight = true;

            playerMovement.StopMovement(); // Stop player's movement
            fightPlayerMovement.StartMovement(); // Start fight player's movement

            playersHitbox.SetActive(false); // Turning on / off hitboxes for camera swap
            fightPlayersHitbox.SetActive(true);
            fightPlayersHolder.SetActive(false);

            interactObj.SetActive(false); // Turning off interact object
            
            fightManager.SpawnEnemy(publicEnemyID);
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

            fightManager.DestroyEnemies();
        }
    }
    #endregion

    #region Text stuff
    [YarnCommand("textspeed")]
    public void TextSpeed(string textSpeedInput)
    {
        dialogueUI.textSpeed = float.Parse(textSpeedInput);
        Debug.Log("Global text speed: " + textSpeedInput);
    }

    [YarnCommand("textspacing")]
    public void TextSpacing(string textSpacingInput)
    {
        npcTextSpacing = textSpacingInput;
        Debug.Log("Global text spacing: " + textSpacingInput);
    }
    #endregion
}