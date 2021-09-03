using System.Collections;
using UnityEngine;
using Yarn.Unity;
using UnityEngine.UI;
using Febucci.UI;
using Febucci.UI.Core;
using Cinemachine;
using TMPro;

public class GameManager : MonoBehaviour
{
    #region Variables
    private SaveSystem saveScript;
    [SerializeField] private GameObject playersHitbox;
    [SerializeField] private GameObject fightPlayersHitbox;
    [SerializeField] private GameObject fightPlayersHolder;
    [SerializeField] private Animator fullscreenPanel;
    [SerializeField] private Animator fullscreenPanel2;
    [SerializeField] private Image[] hpBarImages;
    [SerializeField] private Image[] dashBarImages;
    [SerializeField] private SpriteRenderer playerFace;
    [SerializeField] private SpriteRenderer enemyFace;
    [SerializeField] private TextAnimatorPlayer dialogueAnimatorPlayer;
    [SerializeField] private TextAnimator dialogueTextAnimator;
    [SerializeField] private Animator fightTransition;
    public SpriteRenderer fightForeground;
    private float shakeTimer;
    [SerializeField] private TextAnimatorPlayer fightEndTextAnimatorPlayer;
    [SerializeField] private TextAnimator fightEndTextAnimator;
    [SerializeField] private TextMeshPro fightEndText;
    [SerializeField] private GameObject blackscreen;
    private string fightEndTextString;
    public bool fightEndIsTyping { private get; set; }
    private bool isInFightEnd;
    [SerializeField] private GameObject fightSceneParent;
    [SerializeField] private TextMeshPro playerFightName;
    [SerializeField] private TextAsset prefab;

    private void Awake()
    {
        Global.gameState = GameState.Overworld;
        
        TAnimBuilder.InitializeGlobalDatabase();
        saveScript = GetComponent<SaveSystem>();
        fightPlayersHitbox.SetActive(false);
        HPBarsAndFacesOff();
        dialogueTextAnimator.textSpacing = Global.defaultTextSpacing;
        fightForeground.enabled = false;
        fightEndTextAnimator.textSpacing = Global.defaultTextSpacing;
    }

    private void Start()
    {
        fullscreenPanel.SetTrigger("gameStart");

        if(PlayerPrefs.GetInt("Reset") == 0) saveScript.Load();
        else if(PlayerPrefs.GetInt("Reset") == 1) saveScript.Reset();
    }

    private void Update()
    {
        CamShake();

        if(isInFightEnd == true)
        {
            if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact"))
            {
                if(fightEndIsTyping == true)
                {
                    fightEndTextAnimatorPlayer.SkipTypewriter();
                }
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
            Global.gameState = GameState.FightPaused;
            fightTransition.SetTrigger("Transition");
            Global.fightPlayerController.RefreshHPBar();
            PlayerPrefs.SetInt("LevelBeforeFight", Global.statsManager.GetCurrentLevel().levelID);
            PlayerPrefs.SetInt("XPBeforeFight", Global.statsManager.xp);
            PlayerPrefs.SetInt("GoldBeforeFight", Global.statsManager.gold);
            PlayerPrefs.SetInt("DamageBeforeFight", Global.statsManager.GetBaseDamage());
            PlayerPrefs.SetInt("HPBeforeFight", Global.statsManager.GetMaxHP());
            Global.fightPlayerController.dashPoints = 100f;
            playerFightName.SetText(Global.GetSpacing() + Global.variableStorage.GetStringValue("playerName"));
            Global.fightPlayerController.FightStart();

            if(Global.variableStorage.GetStringValue("FirstFight") == "true") // Tu budem handlovat tutorial neskor
            {
                Global.variableStorage.TempSave("FirstFight_false");
            }
            else if(Global.variableStorage.GetStringValue("FirstFight") == "false")
            {

            }
        }
    }

    public void FightCo1()
    {
        Global.fightPlayerController.gameObject.transform.position = Global.fightPlayerSpawnPos;

        playersHitbox.SetActive(false);
        fightPlayersHitbox.SetActive(true);
        fightPlayersHolder.SetActive(false);
        Global.fightPlayerController.ResetDirection();
        Global.spawnManager.SpawnEnemy(Global.publicEnemyID);
    }

    public void ActualFightStart()
    {
        Global.gameState = GameState.Fighting;
    }

    public void FightEnd()
    {
        if(Global.gameState == GameState.Fighting) StartCoroutine(CoPreFightEnd());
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
        Global.gameState = GameState.FightPaused;
        Global.fightPlayerController.FightEnd();

        fightEndIsTyping = true;
        isInFightEnd = true;
        
        fightEndTextString = "<color=yellow><font=hpyellow>YOU WON!</color></font>\n";

        if(Global.statsManager.GetCurrentLevel().levelID > PlayerPrefs.GetInt("LevelBeforeFight"))
        {
            if(Global.statsManager.GetCurrentLevel() == Global.statsManager.GetMaxLevel())
            {
                fightEndTextString += "Your <color=yellow><font=hpyellow>LEVEL</color></font> was <color=yellow><font=hpyellow><?levelup>MAXED OUT</color></font>.\n";
            }
            else
            {
                fightEndTextString += "Your <color=yellow><font=hpyellow>LEVEL</color></font> increased to <color=yellow><font=hpyellow>" + Global.statsManager.GetCurrentLevel().levelID.ToString() + "</color></font>.\n";
            }

            fightEndTextString += "Your <color=yellow><font=hpyellow>DAMAGE</color></font> increased by <color=yellow><font=hpyellow>" + (Global.statsManager.GetBaseDamage() - PlayerPrefs.GetInt("DamageBeforeFight")) + "</color></font>.\n";
            fightEndTextString += "Your <color=yellow><font=hpyellow>HP</color></font> increased by <color=yellow><font=hpyellow>" + (Global.statsManager.GetMaxHP() - PlayerPrefs.GetInt("HPBeforeFight")) + "</color></font>.\n";
        }
        
        if(Global.statsManager.gold - PlayerPrefs.GetInt("GoldBeforeFight") > 0)
        {
            fightEndTextString += "You gained <color=yellow><font=hpyellow>" + (Global.statsManager.gold - PlayerPrefs.GetInt("GoldBeforeFight")).ToString() + " GOLD</color></font>.\n";
        }

        if(Global.statsManager.xp - PlayerPrefs.GetInt("XPBeforeFight") > 0 && Global.statsManager.GetCurrentLevel() != Global.statsManager.GetMaxLevel())
        {
            fightEndTextString += "You gained <color=yellow><font=hpyellow>" + (Global.statsManager.xp - PlayerPrefs.GetInt("XPBeforeFight")).ToString() + " XP</color></font>.\n";
        }

        try
        {
            fightEndTextString += "Gain <color=yellow><font=hpyellow>" + (Global.statsManager.Levels[Global.statsManager.GetCurrentLevel().levelID + 1].xpRequired - Global.statsManager.xp).ToString() + " XP</color></font> to <color=yellow><font=hpyellow>LEVEL UP</color></font>.\n";   
        }
        catch {}

        blackscreen.SetActive(true);
        fightEndText.SetText(fightEndTextString);
    }

    private IEnumerator CoFightEnd2()
    {
        yield return new WaitForSeconds(0.5f);
        Global.gameState = GameState.Overworld;

        playersHitbox.SetActive(true);
        fightPlayersHitbox.SetActive(false);
        fightPlayersHolder.SetActive(true);

        Global.spawnManager.DestroyEnemies();

        HPBarsAndFacesOff();
        fightForeground.enabled = false;

        fightEndText.ClearMesh(true);
        blackscreen.SetActive(false);

        foreach(Transform child in fightSceneParent.transform)
        {
            Destroy(child.gameObject);
        }
    }

    public void InstantFightEnd()
    {
        if(Global.gameState == GameState.Fighting)
        {
            Global.gameState = GameState.Overworld;

            Global.fightPlayerController.FightEnd();

            playersHitbox.SetActive(true);
            fightPlayersHitbox.SetActive(false);
            fightPlayersHolder.SetActive(true);

            Global.spawnManager.DestroyEnemies();

            HPBarsAndFacesOff();
            fightForeground.enabled = false;

            foreach(Transform child in fightSceneParent.transform)
            {
                Destroy(child.gameObject);
            }
        }
    }

    public void HPBarsAndFacesOn()
    {
        foreach(Image image in hpBarImages) 
        {
            image.enabled = true;
        }

        if(Global.statsManager.GetCanDash() == true)
        {
            foreach(Image image in dashBarImages) 
            {
                image.enabled = true;
            }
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
        
        foreach(Image image in dashBarImages) 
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
        var textSpeed = float.Parse(textSpeedInput);
        
        dialogueAnimatorPlayer.waitForNormalChars = (Global.defaultTextSpeed * 1 / textSpeed);
        dialogueAnimatorPlayer.waitMiddle = (Global.defaultTextSpeed * 1 / textSpeed * 3.5f);
        dialogueAnimatorPlayer.waitLong = (Global.defaultTextSpeed * 1 / textSpeed * 7f);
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

    public void DialogueIsTypingTrue() 
    { 
        Global.dialogueIsTyping = true; 
    }

    public void DialogueIsTypingFalse() 
    { 
        Global.dialogueIsTyping = false; 
    }

    #endregion

    #region Camera Shake
    public void ShakeCamera(float intensity, float duration)
    {
        CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = Global.currentCam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = intensity;
        shakeTimer = duration;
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