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
    [SerializeField] TiredBarAnimation tiredBarAnimation;
    [SerializeField] TextAnimatorPlayer fightEndTextAnimatorPlayer;
    [SerializeField] TextAnimator fightEndTextAnimator;
    [SerializeField] TMPro.TextMeshPro fightEndText;
    [SerializeField] GameObject blackscreen;
    string fightEndTextString;
    public bool fightEndIsTyping { private get; set; }
    bool isInFightEnd;

    void Awake()
    {
        Global.gameState = GameState.Level;
        Global.tiredBarAnimation = tiredBarAnimation;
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
        fightEndTextAnimator.textSpacing = Global.defaultTextSpacing;
    }

    void Start()
    {
        fightPlayerController.StopMovement();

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

        if(isInFightEnd == true)
        {
            if(InputManager.instance.GetKeyDown("Interact"))
            {
                if(fightEndIsTyping == true) fightEndTextAnimatorPlayer.SkipTypewriter();
                else if(fightEndIsTyping == false)
                {
                    fullscreenPanel.SetTrigger("fadeFightEnd2");
                    StartCoroutine(CoFightEnd2());
                    isInFightEnd = false;
                }
            }
        }
    }
    #endregion
    
    #region Fight Manager
    public void FightStart()
    {
        if(Global.gameState == GameState.Level)
        {
            fightTransition.SetTrigger("Transition");
            playerMovement.StopMovement(); // Stop player's movement
            Global.gameState = GameState.Fight;
            fightPlayerController.RefreshHPBar();
            Global.tiredBar.SetHealth(1, 0);
            PlayerPrefs.SetInt("LevelBeforeFight", Global.statsManager.currentLevel().levelID);
            PlayerPrefs.SetInt("XPBeforeFight", Global.statsManager.xp);
            PlayerPrefs.SetInt("GoldBeforeFight", Global.statsManager.gold);
            PlayerPrefs.SetInt("DamageBeforeFight", Global.statsManager.baseDamage());
            PlayerPrefs.SetInt("HPBeforeFight", Global.statsManager.baseHP());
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
        if(Global.gameState == GameState.Fight)
        {
            StartCoroutine(CoPreFightEnd());
        }
    }

    IEnumerator CoPreFightEnd()
    {
        yield return new WaitForSeconds(1f);
        StartCoroutine(CoFightEnd());
        fullscreenPanel.SetTrigger("fadeFightEnd");
    }

    IEnumerator CoFightEnd()
    {
        yield return new WaitForSeconds(0.5f);
        fightPlayerController.StopMovement(); // Stop fightplayer's movement

        fightEndIsTyping = true;
        isInFightEnd = true;
        fightEndTextString = "<color=yellow><font=hpyellow>YOU WON!</color></font>\n";

        if(Global.statsManager.currentLevel().levelID > PlayerPrefs.GetInt("LevelBeforeFight"))
        {
            fightEndTextString += "Your <color=yellow><font=hpyellow>level</color></font> increased to <color=yellow><font=hpyellow>" + Global.statsManager.currentLevel().levelID.ToString() + "</color></font>.\n";
            fightEndTextString += "Your <color=yellow><font=hpyellow>damage</color></font> increased by <color=yellow><font=hpyellow>" + (PlayerPrefs.GetInt("DamageBeforeFight") - Global.statsManager.baseDamage()) + "</color></font>.\n";
            fightEndTextString += "Your <color=yellow><font=hpyellow>HP</color></font> increased by <color=yellow><font=hpyellow>" + (PlayerPrefs.GetInt("HPBeforeFight") - Global.statsManager.baseHP()) + "</color></font>.\n";
        }

        fightEndTextString += "Gain <color=yellow><font=hpyellow>" + (Global.statsManager.Levels[Global.statsManager.currentLevel().levelID + 1].xpRequired - Global.statsManager.xp).ToString() + "</color></font> more<color=yellow><font=hpyellow> XP</color></font> to level up.\n";
        fightEndTextString += "You gained <color=yellow><font=hpyellow>" + (Global.statsManager.xp - PlayerPrefs.GetInt("XPBeforeFight")).ToString() + " XP</color></font>.\n";
        fightEndTextString += "You gained <color=yellow><font=hpyellow>" + (Global.statsManager.gold - PlayerPrefs.GetInt("GoldBeforeFight")).ToString() + " gold</color></font>.\n";

        blackscreen.SetActive(true);
        fightEndText.SetText(fightEndTextString);
    }

    IEnumerator CoFightEnd2()
    {
        yield return new WaitForSeconds(0.5f);

        Global.gameState = GameState.Level;

        playerMovement.StartMovement();
        fightPlayerController.StopMovement();

        playersHitbox.SetActive(true);
        fightPlayersHitbox.SetActive(false);
        fightPlayersHolder.SetActive(true);

        fightManager.DestroyEnemies();

        HPBarsAndFacesOff();
        fightForeground.enabled = false;

        fightEndText.ClearMesh(true);
        blackscreen.SetActive(false);
    }

    public void InstantFightEnd()
    {
        if(Global.gameState == GameState.Fight)
        {
            Global.gameState = GameState.Level;

            playerMovement.StartMovement();
            fightPlayerController.StopMovement();

            playersHitbox.SetActive(true);
            fightPlayersHitbox.SetActive(false);
            fightPlayersHolder.SetActive(true);

            fightManager.DestroyEnemies();

            HPBarsAndFacesOff();
            fightForeground.enabled = false;
        }
    }

    public void HPBarsAndFacesOn()
    {
        foreach(Image image in hpBarImages) image.enabled = true;
        playerFace.enabled = true;
        enemyFace.enabled = true;
    }

    public void HPBarsAndFacesOff()
    {
        foreach(Image image in hpBarImages) image.enabled = false;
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