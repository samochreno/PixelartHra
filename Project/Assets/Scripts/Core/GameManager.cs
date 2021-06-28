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
    private SaveSystem saveScript;
    private GameObject reset;
    [SerializeField] private PlayerController playerMovement;
    [SerializeField] private FightPlayerController fightPlayerController;
    [SerializeField] private GameObject playersHitbox, fightPlayersHitbox, fightPlayersHolder;
    [SerializeField] private FightManager fightManager;
    [SerializeField] private DialogueUI dialogueUI;
    [SerializeField] private Animator fullscreenPanel, fullscreenPanel2;
    [SerializeField] private Image[] hpBarImages;
    [SerializeField] private SpriteRenderer playerFace, enemyFace;
    [SerializeField] private TextAnimatorPlayer dialogueAnimatorPlayer;
    [SerializeField] private TextAnimator dialogueTextAnimator;
    [SerializeField] private Animator fightTransition;
    [SerializeField] private Material flashMaterial;
    [SerializeField] private LayerMask fightPlayerLayers;
    [SerializeField] private HealthBar playerHealthBar, enemyHealthBar, tiredBar;
    [SerializeField] private Transform particleParentObject;
    [SerializeField] private Transform damageParticlePlayerPos, damageParticleEnemyPos;
    public SpriteRenderer fightForeground;
    [SerializeField] private GameObject fightCameraFollowParticles;
    [SerializeField] private StatsManager statsManager;
    [SerializeField] private GameObject damageParticle;
    private float shakeTimer;
    [SerializeField] private Inventory inventory;
    [SerializeField] private TMPro.TextMeshPro dialogueText;
    [SerializeField] private GameObject dialogueContainer;
    [SerializeField] private GameObject doubleJumpParticle;
    [SerializeField] private Transform fightCameraFollow;
    [SerializeField] private ActivatorStorage activatorStorage;
    [SerializeField] private TiredBarAnimation tiredBarAnimation;
    [SerializeField] private TextAnimatorPlayer fightEndTextAnimatorPlayer;
    [SerializeField] private TextAnimator fightEndTextAnimator;
    [SerializeField] private TMPro.TextMeshPro fightEndText;
    [SerializeField] private GameObject blackscreen;
    public float floatik;
    private string fightEndTextString;
    public bool fightEndIsTyping { private get; set; }
    private bool isInFightEnd;
    [SerializeField] private TMPro.TMP_FontAsset hp, hpBlue, hpGreen, hpOrange, hpPurple, hpRed, hpWhite, hpYellow;
    [SerializeField] private GameObject fightSceneParent;

    private void Awake()
    {
        Global.fightForegroundAnim = fightForeground.GetComponent<Animator>();
        Global.fightSceneParent = fightSceneParent;
        Global.hp = hp;
        Global.hpBlue = hpBlue;
        Global.hpGreen = hpGreen;
        Global.hpOrange = hpOrange;
        Global.hpPurple = hpPurple;
        Global.hpRed = hpRed;
        Global.hpWhite = hpWhite;
        Global.hpYellow = hpYellow;
        Global.gameState = GameState.Overworld;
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

    private void Start()
    {
        fullscreenPanel2.SetTrigger("fadeOutTransition");

        fightPlayerController.StopMovement();

        if(PlayerPrefs.GetInt("Reset") == 0)
        {
            saveScript.Load();
        }
        else if(PlayerPrefs.GetInt("Reset") == 1)
        {
            saveScript.Reset();
        }
    }

    private void Update()
    {
        CamShake();

        if(isInFightEnd == true)
        {
            if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact"))
            {
                if(fightEndIsTyping == true) fightEndTextAnimatorPlayer.SkipTypewriter();
                else if(fightEndIsTyping == false)
                {
                    fullscreenPanel.SetTrigger("fadeFightEnd2");
                    StartCoroutine(CoFightEnd2());
                    isInFightEnd = false;
                }
            }

            if(Global.inputManager.GetKey("Cancel") || Input.GetButton("Cancel"))
            {
                if(fightEndIsTyping == true) fightEndTextAnimatorPlayer.SkipTypewriter();
            }
        }
    }
    #endregion
    
    #region Fight Manager
    public void FightStart()
    {
        if(Global.gameState == GameState.Overworld)
        {
            Global.gameState = GameState.Fight;
            fightTransition.SetTrigger("Transition");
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

    private IEnumerator CoPreFightEnd()
    {
        yield return new WaitForSeconds(1f);
        StartCoroutine(CoFightEnd());
        Global.fightForegroundAnim.SetTrigger("transitionout");
    }

    private IEnumerator CoFightEnd()
    {
        yield return new WaitForSeconds(0.75f);
        fightPlayerController.StopMovement(); // Stop fightplayer's movement

        fightEndIsTyping = true;
        isInFightEnd = true;
        
        fightEndTextString = "<color=yellow><font=hpyellow>YOU WON!</color></font>\n";
        
        if(Global.statsManager.gold - PlayerPrefs.GetInt("GoldBeforeFight") > 0)
        {
            fightEndTextString += "You gained <color=yellow><font=hpyellow>" + (Global.statsManager.gold - PlayerPrefs.GetInt("GoldBeforeFight")).ToString() + " GOLD</color></font>.\n";
        }

        if(Global.statsManager.xp - PlayerPrefs.GetInt("XPBeforeFight") > 0)
        {
            fightEndTextString += "You gained <color=yellow><font=hpyellow>" + (Global.statsManager.xp - PlayerPrefs.GetInt("XPBeforeFight")).ToString() + " XP</color></font>.\n";
        }

        if(Global.statsManager.currentLevel().levelID > PlayerPrefs.GetInt("LevelBeforeFight"))
        {
            fightEndTextString += "Your <color=yellow><font=hpyellow>LEVEL</color></font> increased to <color=yellow><font=hpyellow>" + Global.statsManager.currentLevel().levelID.ToString() + "</color></font>.\n";
            fightEndTextString += "Your <color=yellow><font=hpyellow>DAMAGE</color></font> increased by <color=yellow><font=hpyellow>" + (Global.statsManager.baseDamage() - PlayerPrefs.GetInt("DamageBeforeFight")) + "</color></font>.\n";
            fightEndTextString += "Your <color=yellow><font=hpyellow>HP</color></font> increased by <color=yellow><font=hpyellow>" + (Global.statsManager.baseHP() - PlayerPrefs.GetInt("HPBeforeFight")) + "</color></font>.\n";
        }

        fightEndTextString += "Gain <color=yellow><font=hpyellow>" + (Global.statsManager.Levels[Global.statsManager.currentLevel().levelID + 1].xpRequired - Global.statsManager.xp).ToString() + " XP</color></font> to <color=yellow><font=hpyellow>LEVEL UP</color></font>.\n";

        blackscreen.SetActive(true);
        fightEndText.SetText(fightEndTextString);
    }

    private IEnumerator CoFightEnd2()
    {
        yield return new WaitForSeconds(0.5f);

        Global.gameState = GameState.Overworld;

        fightPlayerController.StopMovement();

        playersHitbox.SetActive(true);
        fightPlayersHitbox.SetActive(false);
        fightPlayersHolder.SetActive(true);

        fightManager.DestroyEnemies();

        HPBarsAndFacesOff();
        fightForeground.enabled = false;

        fightEndText.ClearMesh(true);
        blackscreen.SetActive(false);

        foreach(Transform child in fightSceneParent.transform) Destroy(child.gameObject);
    }

    public void InstantFightEnd()
    {
        if(Global.gameState == GameState.Fight)
        {
            Global.gameState = GameState.Overworld;

            fightPlayerController.StopMovement();

            playersHitbox.SetActive(true);
            fightPlayersHitbox.SetActive(false);
            fightPlayersHolder.SetActive(true);

            fightManager.DestroyEnemies();

            HPBarsAndFacesOff();
            fightForeground.enabled = false;

            foreach(Transform child in fightSceneParent.transform) Destroy(child.gameObject);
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

    private void CamShake()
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