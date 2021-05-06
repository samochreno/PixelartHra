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
    public float defaultTextSpeed = 0.03f;
    public string defaultTextSpacing = "0.25";
    [SerializeField] PlayerController playerMovement;
    [SerializeField] FightPlayerController fightPlayerController;
    [SerializeField] GameObject playersHitbox, fightPlayersHitbox, fightPlayersHolder;
    [SerializeField] bool isInFight;
    public bool isInTransition;
    public bool isInCutscene;
    GameObject reset;
    [SerializeField] FightManager fightManager;
    public float fightPlayerSpawnPos;
    public int publicEnemyID;
    [SerializeField] DialogueUI dialogueUI;
    [SerializeField] Animator countdown, countdownPanel, fullscreenPanel;
    [SerializeField] Image[] hpBarImages;
    [SerializeField] SpriteRenderer playerFace, enemyFace;
    [SerializeField] TextAnimatorPlayer dialogueAnimatorPlayer;
    [SerializeField] TextAnimator dialogueTextAnimator;
    [SerializeField] Animator fightTransition;
    DebugSwitch debugSwitch;
    public CinemachineVirtualCamera currentCam;
    float shakeTimer;

    void Awake()
    {
        TAnimBuilder.InitializeGlobalDatabase();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        reset = GameObject.FindWithTag("Reset");
        saveScript = GetComponent<SaveSystem>();
        fightPlayersHitbox.SetActive(false);
        HPBarsAndFacesOff();
        dialogueTextAnimator.textSpacing = defaultTextSpacing;
        debugSwitch = GetComponent<DebugSwitch>();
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
        if(playerMovement.isInDialogue == false && isInTransition == false && isInFight == false && isInCutscene == false)
        {
            fightTransition.SetTrigger("Transition");
            playerMovement.StopMovement(); // Stop player's movement
            isInFight = true;
        }
    }

    public void FightCo1()
    {
        fightPlayerController.gameObject.transform.position = new Vector2(fightPlayerSpawnPos, 47.51543f);

        playersHitbox.SetActive(false); // Turning on / off hitboxes for camera swap
        fightPlayersHitbox.SetActive(true);
        fightPlayersHolder.SetActive(false);

        fightPlayerController.ResetDirection();

        fightManager.SpawnEnemy(publicEnemyID);
        fightPlayerController.ResetEnemyHealthBar();
    }

    public void FightEnd()
    {
        if(isInFight == true)
        {
            isInFight = false;

            playerMovement.StartMovement(); // Start player's movement
            fightPlayerController.StopMovement(); // Stop fight player's movement

            playersHitbox.SetActive(true); // Turning on / off hitboxes for camera swap
            fightPlayersHitbox.SetActive(false);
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
    [YarnCommand("textspeed")]
    public void TextSpeed(string textSpeedInput)
    {
        dialogueAnimatorPlayer.waitForNormalChars = (float.Parse(textSpeedInput));
        dialogueAnimatorPlayer.waitMiddle = (float.Parse(textSpeedInput) * 1.5f);
        dialogueAnimatorPlayer.waitLong = (float.Parse(textSpeedInput) * 2f);
    }

    public void ResetTextSpeed()
    {
        dialogueAnimatorPlayer.waitForNormalChars = (defaultTextSpeed);
        dialogueAnimatorPlayer.waitMiddle = (defaultTextSpeed * 1.5f);
        dialogueAnimatorPlayer.waitLong = (defaultTextSpeed * 2f);
    }

    [YarnCommand("textspacing")]
    public void TextSpacing(string textSpacingInput)
    {
        dialogueTextAnimator.textSpacing = textSpacingInput;
    }

    public void ResetTextSpacing()
    {
        dialogueTextAnimator.textSpacing = defaultTextSpacing;
    }
    #endregion

    #region Camera Shake
    public void ShakeCamera(float intensity, float time)
    {
        CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = currentCam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = intensity;
        shakeTimer = time;
    }

    void CamShake()
    {
        if(shakeTimer > 0)
        {
            shakeTimer -= Time.deltaTime;
            if(shakeTimer <= 0f)
            {
                CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = currentCam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
                cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = 0f;
            }
        }
    }
    #endregion
}