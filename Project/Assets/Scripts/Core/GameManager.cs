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
    [SerializeField] GameObject playersHitbox, fightPlayersHitbox, fightPlayersHolder;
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
    [SerializeField] HealthBar playerHealthBar, enemyHealthBar, tiredBar;
    [SerializeField] Transform particleParentObject;
    [SerializeField] Transform damageParticlePlayerPos, damageParticleEnemyPos;
    public SpriteRenderer fightForeground;
    [SerializeField] GameObject fightCameraFollowParticles;
    [SerializeField] StatsManager statsManager;
    [SerializeField] GameObject damageParticle;
    float shakeTimer;
    [SerializeField] Inventory inventory;
    [SerializeField] TMPro.TextMeshPro dialogueText;
    [SerializeField] GameObject dialogueContainer;
    [SerializeField] GameObject doubleJumpParticle;
    [SerializeField] Transform fightCameraFollow;
    [SerializeField] ActivatorStorage activatorStorage;

    void Awake()
    {
        Global.activatorStorage = activatorStorage;
        Global.playerFace = playerFace;
        Global.enemyFace = enemyFace;
        Global.qualityManager = GetComponent<QualityManager>();
        Global.saveSystem = GetComponent<SaveSystem>();
        Global.fightCameraFollow = fightCameraFollow;
        Global.doubleJumpParticle = doubleJumpParticle;
        Global.dialogueUI = dialogueUI;
        Global.dialogueContainer = dialogueContainer;
        Global.dialogueText = dialogueText;
        Global.dialogueAnimatorPlayer = dialogueAnimatorPlayer;
        Global.inventory = inventory;
        Global.damageParticle = damageParticle;
        Global.statsManager = statsManager;
        Global.playerController = playerMovement;
        Global.fightCameraFollowParticles = fightCameraFollowParticles;
        Global.damageParticleEnemyPos = damageParticleEnemyPos;
        Global.damageParticlePlayerPos = damageParticlePlayerPos;
        Global.particleParentObject = particleParentObject;
        Global.gameManager = this;
        Global.audioManager = GetComponent<AudioManager>();
        Global.enemyHealthBar = enemyHealthBar;
        Global.tiredBar = tiredBar;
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
        HPBarsAndFacesOff();
        dialogueTextAnimator.textSpacing = Global.defaultTextSpacing;
        fightForeground.enabled = false;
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
        if(Global.isInFight == false)
        {
            fightTransition.SetTrigger("Transition");
            playerMovement.StopMovement(); // Stop player's movement
            Global.isInFight = true;
            fightPlayerController.RefreshHPBar();
            Global.tiredBar.SetHealth(1, 0);
            Global.statsManager.currentFightXP = 0;
        }
    }

    public void FightCo1()
    {
        fightPlayerController.gameObject.transform.position = Global.fightPlayerSpawnPos;

        playersHitbox.SetActive(false); // Turning on / off hitboxes for camera swap
        fightPlayersHitbox.SetActive(true);
        fightPlayersHolder.SetActive(false);

        fightPlayerController.ResetDirection();

        fightManager.SpawnEnemy(Global.publicEnemyID);
    }

    public void ActualFightStart()
    {
        fightPlayerController.StartMovement();
        Global.fightManager.StartEnemyMovement();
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
            fightPlayersHolder.SetActive(true);

            fightManager.DestroyEnemies();

            HPBarsAndFacesOff();
            fightForeground.enabled = false;
            Global.statsManager.xp += Mathf.RoundToInt(Global.statsManager.currentFightXP / 100);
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

    public void DialogueIsTypingTrue() { Global.dialogueIsTyping = true; }

    public void DialogueIsTypingFalse() { Global.dialogueIsTyping = false; }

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