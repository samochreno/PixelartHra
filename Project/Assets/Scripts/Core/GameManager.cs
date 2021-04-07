using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GameManager : MonoBehaviour // Quit game na esc hold, FPS lock, Fullscreen toggle
{
    #region Variables
    public string playerName = "kkt";
    [SerializeField] int fpsLock;
    public string spacing;
    SaveSystem saveScript;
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

    void Awake()
    {
        reset = GameObject.FindWithTag("Reset");
        hitboxRenderer.enabled = false;
        saveScript = gameObject.GetComponent<SaveSystem>();
        fightPlayersHitbox.SetActive(false);

        // Fps lock
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = fpsLock;
        Screen.SetResolution(1920, 1080, true);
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
}