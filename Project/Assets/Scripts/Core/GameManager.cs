using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;
using UnityEngine.UI;
using Febucci.UI;
using Febucci.UI.Core;
using Cinemachine;

public class GameManager : MonoBehaviour
{
    #region Variables
    SaveSystem saveScript;
    GameObject reset;
    [SerializeField] PlayerController playerMovement;
    [SerializeField] FightPlayerController fightPlayerController;
    [SerializeField] GameObject playersHitbox, fightPlayersHitbox, fightPlayersHitbox2, fightPlayersHolder;
    [SerializeField] FightManager fightManager;
    [SerializeField] DialogueUI dialogueUI;
    [SerializeField] Animator countdownPanel, fullscreenPanel, fullscreenPanel2;
    [SerializeField] Image[] hpBarImages;
    [SerializeField] SpriteRenderer playerFace, enemyFace;
    [SerializeField] TextAnimatorPlayer dialogueAnimatorPlayer;
    [SerializeField] TextAnimator dialogueTextAnimator;
    [SerializeField] Animator fightTransition;
    [SerializeField] Material flashMaterial;
    [SerializeField] LayerMask fightPlayerLayers;
    [SerializeField] HealthBar playerHealthBar, enemyHealthBar;
    float shakeTimer;

    void Awake()
    {
        Global.gameManager = this;
        Global.audioManager = GetComponent<AudioManager>();
        Global.enemyHealthBar = enemyHealthBar;
        Global.playerHealthBar = playerHealthBar;
        Global.fightPlayerLayers = fightPlayerLayers;
        Global.flashMaterial = flashMaterial;
        Global.fightManager = fightManager;
        Global.fullscreenPanel = fullscreenPanel;
        Global.fullscreenPanel2 = fullscreenPanel2;
        TAnimBuilder.InitializeGlobalDatabase();
        reset = GameObject.FindWithTag("Reset");
        saveScript = GetComponent<SaveSystem>();
        fightPlayersHitbox.SetActive(false);
        fightPlayersHitbox2.SetActive(false);
        HPBarsAndFacesOff();
        dialogueTextAnimator.textSpacing = Global.defaultTextSpacing;
    }

    void Start()
    {
        fullscreenPanel.SetTrigger("fadeGameStart");

        if(PlayerPrefs.GetInt("Reset") == 0)
        {
            saveScript.Load();
        }
        else if(PlayerPrefs.GetInt("Reset") == 1)
        {
            saveScript.Reset();
        }
    }

    void Update()
    {
        CamShake();
    }
    #endregion
    
    #region Fight Manager

    public void FightStart()
    {
        // If player is in: Dialogue, Transition, Fight, Cutscene? -> The fight wont start
        if(playerMovement.isInDialogue == false && Global.isInTransition == false && Global.isInFight == false && Global.isInCutscene == false)
        {
            fightTransition.SetTrigger("Transition");
            playerMovement.StopMovement(); // Stop player's movement
            Global.isInFight = true;
            fightPlayerController.RefreshHealthBar();
        }
    }

    public void FightCo1()
    {
        fightPlayerController.gameObject.transform.position = Global.fightPlayerSpawnPos;

        playersHitbox.SetActive(false); // Turning on / off hitboxes for camera swap
        fightPlayersHitbox.SetActive(true);
        fightPlayersHitbox2.SetActive(true);
        fightPlayersHolder.SetActive(false);

        fightPlayerController.ResetDirection();

        fightManager.SpawnEnemy(Global.publicEnemyID);
    }

    public void FightEnd()
    {
        if(Global.isInFight == true)
        {
            Global.isInFight = false;

            playerMovement.StartMovement(); // Start player's movement
            fightPlayerController.StopMovement(); // Stop fight player's movement

            playersHitbox.SetActive(true); // Turning on / off hitboxes for camera swap
            fightPlayersHitbox.SetActive(false);
            fightPlayersHitbox2.SetActive(false);
            fightPlayersHolder.SetActive(true);

            fightManager.DestroyEnemies();

            HPBarsAndFacesOff();
        }
    }

    public void HPBarsAndFacesOn()
    {
        foreach(Image image in hpBarImages)
        {
            image.enabled = true;
        }
        playerFace.enabled = true;
        enemyFace.enabled = true;
    }

    public void HPBarsAndFacesOff()
    {
        foreach(Image image in hpBarImages)
        {
            image.enabled = false;
        }
        playerFace.enabled = false;
        enemyFace.enabled = false;
    }
    #endregion

    #region Text stuff
    float textSpeed;
    [YarnCommand("textspeed")]
    public void TextSpeed(string textSpeedInput)
    {
        textSpeed = float.Parse(textSpeedInput);
        dialogueAnimatorPlayer.waitForNormalChars = (Global.defaultTextSpeed * 1 / textSpeed);
        dialogueAnimatorPlayer.waitMiddle = (Global.defaultTextSpeed * 1 / textSpeed * 1.5f);
        dialogueAnimatorPlayer.waitLong = (Global.defaultTextSpeed * 1 / textSpeed * 2f);
    }

    public void ResetTextSpeed()
    {
        dialogueAnimatorPlayer.waitForNormalChars = (Global.defaultTextSpeed);
        dialogueAnimatorPlayer.waitMiddle = (Global.defaultTextSpeed * 1.5f);
        dialogueAnimatorPlayer.waitLong = (Global.defaultTextSpeed * 2f);
    }

    public void TextSpacing(string textSpacingInput)
    {
        dialogueTextAnimator.textSpacing = textSpacingInput;
    }
    #endregion

    #region Camera Shake
    public void ShakeCamera(float intensity, float time)
    {
        try
        {
            CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = Global.currentCam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
            cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = intensity;
            shakeTimer = time;
        }
        catch
        {
            Debug.LogError("Camera shake error");
        }
    }

    void CamShake()
    {
        if(shakeTimer > 0)
        {
            shakeTimer -= Time.deltaTime;
            if(shakeTimer <= 0f)
            {
                CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = Global.currentCam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
                cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = 0f;
            }
        }
    }
    #endregion
}