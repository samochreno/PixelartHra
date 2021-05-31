using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class Global : MonoBehaviour
{
    public static bool isInFight;
    public static bool isInTransition;
    public static bool isInCutscene;
    public static bool isInDialogue;
    public static bool isInTab;
    public static bool isInKeyboardRoom;
    
    public static GameObject player;
    public static GameObject fightPlayer;
    public static float defaultTextSpeed = 0.03f;
    public static string defaultTextSpacing = "0.25";
    public static int publicEnemyID = 0;
    public static CinemachineVirtualCamera currentCam;
    public static float pixelSnap = 0.05555556f;
    public static bool debugMode = false;
    public static string defaultLetterSound = "typewriter2";
    public static string currentLetterSound;
    public static Vector2 fightPlayerSpawnPos = new Vector2(-2f, -71.777782f);
    public static Animator fullscreenPanel;
    public static Animator fullscreenPanel2;
    public static FightManager fightManager;
    public static Material flashMaterial;
    public static LayerMask fightPlayerLayers;
    public static FightPlayerController fightPlayerController;
    public static HealthBar enemyHealthBar;
    public static HealthBar playerHealthBar;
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

    public static void ResetTemp()
    {
        isInFight = false;
        isInTransition = false;
        isInCutscene = false;
        isInDialogue = false;
        isInTab = false;
        isInKeyboardRoom = false;
    }
}
