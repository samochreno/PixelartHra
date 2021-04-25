using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;
using UnityEngine.UI;
using Febucci.UI;

public class GameManager : MonoBehaviour
{
    #region Variables
    SaveSystem saveScript;
    public float defaultTextSpeed = 0.03f;
    public string defaultTextSpacing = "0.25";
    [SerializeField] PlayerController playerMovement;
    [SerializeField] FightPlayerMovement fightPlayerMovement;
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

    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        reset = GameObject.FindWithTag("Reset");
        saveScript = gameObject.GetComponent<SaveSystem>();
        fightPlayersHitbox.SetActive(false);
        HPBarsAndFacesOff();
        dialogueTextAnimator.textSpacing = defaultTextSpacing;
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
            PlayerPrefs.SetInt("Reset", 0);
        }
    }
    #endregion
    
    #region Fight Manager

    public void FightStart()
    {
        // If player is in: Dialogue, Transition, Fight, Cutscene? -> The fight wont start
        if(playerMovement.isInDialogue == false && isInTransition == false && isInFight == false && isInCutscene == false)
        {
            StartCoroutine(FightCo1());
            fullscreenPanel.SetTrigger("fadeFightStart");
            playerMovement.StopMovement(); // Stop player's movement
            isInFight = true;
        }
    }

    IEnumerator FightCo1()
    {
        yield return new WaitForSeconds(1f);

        fightPlayerMovement.gameObject.transform.position = new Vector2(fightPlayerSpawnPos, 47.51543f);

        playersHitbox.SetActive(false); // Turning on / off hitboxes for camera swap
        fightPlayersHitbox.SetActive(true);
        fightPlayersHolder.SetActive(false);

        fightPlayerController.ResetDirection();

        fightManager.SpawnEnemy(publicEnemyID);

        StartCoroutine(FightCo2());
    }

    IEnumerator FightCo2()
    {
        yield return new WaitForSeconds(0.5f);

        countdown.SetTrigger("Countdown");
        countdownPanel.SetTrigger("Countdown");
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

    public void ResetTextSpeed(string textSpeedInput)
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
    #endregion
}