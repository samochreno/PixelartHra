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
    [SerializeField] private CustomVariableStorage _variableStorage;
    [SerializeField] private ActivatorStorage _activatorStorage;
    [SerializeField] private GameObject _fightPlayer;
    [SerializeField] private GameObject _player;
    [SerializeField] private DialogueUI _dialogueUI;
    [SerializeField] private Animator _fullscreenPanel;
    [SerializeField] private Animator _fullscreenPanel2;
    [SerializeField] private SpriteRenderer _playerFace;
    [SerializeField] private SpriteRenderer _enemyFace;
    [SerializeField] private TextAnimatorPlayer _dialogueAnimatorPlayer;
    [SerializeField] private Material _flashMaterial;
    [SerializeField] private LayerMask _fightPlayerLayers;
    [SerializeField] private HealthBar _playerHealthBar;
    [SerializeField] private HealthBar _enemyHealthBar;
    [SerializeField] private HealthBar _dashBar;
    [SerializeField] private Transform _particleParentObject;
    [SerializeField] private Transform _damageParticlePlayerPos;
    [SerializeField] private Transform  _damageParticleEnemyPos;
    [SerializeField] private SpriteRenderer _fightForeground;
    [SerializeField] private GameObject _fightCameraFollowParticles;
    [SerializeField] private GameObject _damageParticle;
    [SerializeField] private Inventory _inventory;
    [SerializeField] private TextMeshPro _dialogueText;
    [SerializeField] private GameObject _dialogueContainer;
    [SerializeField] private GameObject _doubleJumpParticle;
    [SerializeField] private Transform _fightCameraFollow;
    [SerializeField] private TMP_FontAsset _hp;
    [SerializeField] private TMP_FontAsset _hpBlue;
    [SerializeField] private TMP_FontAsset _hpGreen;
    [SerializeField] private TMP_FontAsset _hpOrange;
    [SerializeField] private TMP_FontAsset _hpPurple;
    [SerializeField] private TMP_FontAsset _hpRed;
    [SerializeField] private TMP_FontAsset _hpWhite;
    [SerializeField] private TMP_FontAsset _hpYellow;
    [SerializeField] private GameObject _fightSceneParent;
    [SerializeField] private Image _dashIcon;
    [SerializeField] private Sprite _dashIcon1;
    [SerializeField] private Sprite _dashIcon2;
    [SerializeField] private TextMeshPro _enemyFightName;
    [SerializeField] private GameObject _defaultHitParticle;
    [SerializeField] private DialogueRunner _dialogueRunner;
    [SerializeField] private GameObject _fightRoom;
    [SerializeField] private Collider2D _playerHitbox;
    [SerializeField] private GameObject _grayscale;

    private void Awake()
    {
        Global.playerHitbox = _playerHitbox;
        Global.fightRoom = _fightRoom;
        Global.activatorStorage = _activatorStorage;
        Global.variableStorage = _variableStorage;
        Global.fightPlayer = _fightPlayer;
        Global.fightPlayerController = _fightPlayer.GetComponent<FightPlayerController>();
        Global.player = _player;
        Global.playerController = _player.GetComponent<PlayerController>();
        Global.dialogueRunner = _dialogueRunner;
        Global.defaultHitParticle = _defaultHitParticle;
        Global.enemyFightName = _enemyFightName;
        Global.dashIcon2 = _dashIcon2;
        Global.dashIcon1 = _dashIcon1;
        Global.dashIcon = _dashIcon;
        Global.dashBar = _dashBar;
        Global.fightForegroundAnim = _fightForeground.GetComponent<Animator>();
        Global.fightSceneParent = _fightSceneParent;
        Global.hp = _hp;
        Global.hpBlue = _hpBlue;
        Global.hpGreen = _hpGreen;
        Global.hpOrange = _hpOrange;
        Global.hpPurple = _hpPurple;
        Global.hpRed = _hpRed;
        Global.hpWhite = _hpWhite;
        Global.hpYellow = _hpYellow;
        Global.playerFace = _playerFace;
        Global.enemyFace = _enemyFace;
        Global.qualityManager = GetComponent<QualityManager>();
        Global.saveSystem = GetComponent<SaveSystem>();
        Global.fightCameraFollow = _fightCameraFollow;
        Global.doubleJumpParticle = _doubleJumpParticle;
        Global.dialogueUI = _dialogueUI;
        Global.dialogueContainer = _dialogueContainer;
        Global.dialogueText = _dialogueText;
        Global.dialogueAnimatorPlayer = _dialogueAnimatorPlayer;
        Global.inventory = _inventory;
        Global.damageParticle = _damageParticle;
        Global.statsManager = GetComponent<StatsManager>();
        Global.fightCameraFollowParticles = _fightCameraFollowParticles;
        Global.damageParticleEnemyPos = _damageParticleEnemyPos;
        Global.damageParticlePlayerPos = _damageParticlePlayerPos;
        Global.particleParentObject = _particleParentObject;
        Global.gameManager = GetComponent<GameManager>();
        Global.enemyHealthBar = _enemyHealthBar;
        Global.playerHealthBar = _playerHealthBar;
        Global.fightPlayerLayers = _fightPlayerLayers;
        Global.flashMaterial = _flashMaterial;
        Global.spawnManager = GetComponent<SpawnManager>();
        Global.fullscreenPanel = _fullscreenPanel;
        Global.fullscreenPanel2 = _fullscreenPanel2;
        Global.grayscale = _grayscale;
    }

    public static GameState gameState;
    public static readonly bool DEBUGMODE = true;
    public static GameObject player;
    public static GameObject fightPlayer;
    public static readonly float defaultPlayerSpeed = 4.3f;
    public static readonly float defaultTextSpeed = 0.03f;
    public static readonly string defaultTextSpacing = "0.25";
    public static int publicEnemyID = 1;
    public static CinemachineVirtualCamera currentCam;
    public static readonly double pixelSnap = 0.055555555555556;
    public static readonly string defaultLetterSound = "defaulttypewriter";
    public static string currentLetterSound;
    public static readonly Vector2 fightPlayerSpawnPos = new Vector2(-2f, -71.777782f);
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
    public static Image dashIcon;
    public static Sprite dashIcon1;
    public static Sprite dashIcon2;
    public static TMP_Text choiceText1;
    public static TMP_Text choiceText2;
    public static CustomVariableStorage variableStorage;
    public static TextMeshPro enemyFightName;
    public static GameObject defaultHitParticle;
    public static DialogueRunner dialogueRunner;
    public static string GetSpacing()
    {
        return "<cspace=" + defaultTextSpacing + ">";
    }
    public static char q = '"';
    public static GameObject fightRoom;
    public static Collider2D playerHitbox;
    public static GameObject grayscale;
}
