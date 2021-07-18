using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using Febucci.UI;
using Yarn.Unity;
using TMPro;
using UnityEngine.UI;

public enum GameState
{
    Overworld,
    FightPaused,
    Fighting,
    RoomTransition,
    Cutscene,
    Dialogue,
    Inventory,
    Shop,
    KeyboardRoom
}

public class Global : MonoBehaviour
{
    public static GameState gameState;
    public static GameObject player;
    public static GameObject fightPlayer;
    public static float defaultTextSpeed = 0.03f;
    public static string defaultTextSpacing = "0.25";
    public static int publicEnemyID = 0;
    public static CinemachineVirtualCamera currentCam;
    public static double pixelSnap = 0.055555555555556;
    public static bool debugMode = false;
    public static string defaultLetterSound = "defaulttypewriter";
    public static string currentLetterSound;
    public static Vector2 fightPlayerSpawnPos = new Vector2(-2f, -71.777782f);
    public static Animator fullscreenPanel;
    public static Animator fullscreenPanel2;
    public static SpawnManager spawnManager;
    public static Material flashMaterial;
    public static LayerMask fightPlayerLayers;
    public static FightPlayerController fightPlayerController;
    public static HealthBar enemyHealthBar;
    public static HealthBar playerHealthBar;
    public static HealthBar dashBar;
    public static AudioManager audioManager;
    public static GameManager gameManager;
    public static Transform particleParentObject;
    public static Transform damageParticlePlayerPos;
    public static Transform damageParticleEnemyPos;
    public static GameObject fightCameraFollowParticles;
    public static GameObject currentEnemy;
    public static PlayerController playerController;
    public static StatsManager statsManager;
    public static GameObject damageParticle;
    public static Inventory inventory;
    public static TextAnimatorPlayer dialogueAnimatorPlayer;
    public static DialogueUI dialogueUI;
    public static GameObject dialogueContainer;
    public static TextMeshPro dialogueText;
    public static bool dialogueIsTyping;
    public static GameObject doubleJumpParticle;
    public static Transform fightCameraFollow;
    public static QualityManager qualityManager;
    public static SaveSystem saveSystem;
    public static SpriteRenderer playerFace;
    public static SpriteRenderer enemyFace;
    public static ActivatorStorage activatorStorage;
    public static TiredBarAnimation tiredBarAnimation;
    public static Room currentRoom;
    public static TMP_FontAsset hp;
    public static TMP_FontAsset hpBlue;
    public static TMP_FontAsset hpGreen;
    public static TMP_FontAsset hpOrange;
    public static TMP_FontAsset hpPurple;
    public static TMP_FontAsset hpRed;
    public static TMP_FontAsset hpWhite;
    public static TMP_FontAsset hpYellow;
    public static InputManager inputManager;
    public static GameObject fightSceneParent;
    public static Animator fightForegroundAnim;
    public static bool fastGame;
    public static Image dashIcon;
    public static Sprite dashIcon1;
    public static Sprite dashIcon2;
    public static TMP_Text choiceText1;
    public static TMP_Text choiceText2;
    public static CustomVariableStorage variableStorage;
    public static TextMeshPro enemyFightName;
    public static GameObject defaultHitParticle;
    public static float defaultPlayerSpeed = 4.75f;
}
