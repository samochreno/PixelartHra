using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveSystem : MonoBehaviour // Save / Load system
{
    #region Variables
    private float playerX, playerY, playerHorizontal, playerVertical, NPCX, NPCY, NPCHorizontal, NPCVertical;
    public GameObject player, NPC;
    private Animator playerAnim, NPCAnim;
    public int doSprintByDefault, isFullscreen; // Musi byt public
    private PlayerController playermvmnt;
    private GameManager gameManager;

    void Start() 
    {
        playerAnim = player.GetComponent<Animator>();
        NPCAnim = NPC.GetComponent<Animator>();
        playermvmnt = player.GetComponent<PlayerController>();
        gameManager = gameObject.GetComponent<GameManager>();
    }
    #endregion
    
    #region Save
    public void Save() // Saving
    {
        Debug.Log("Saved");

        // Options
        PlayerPrefs.SetInt("SprintByDefault", doSprintByDefault); // Sprint by default
        PlayerPrefs.SetInt("Fullscreen", isFullscreen); // Fullscreen toggle

        // Player
        playerX = player.transform.position.x; // Position
        playerY = player.transform.position.y;
        PlayerPrefs.SetFloat("playerX", playerX);
        PlayerPrefs.SetFloat("playerY", playerY);

        playerHorizontal = playerAnim.GetFloat("Horizontal"); // Facing direction
        playerVertical = playerAnim.GetFloat("Vertical");
        PlayerPrefs.SetFloat("playerHorizontal", playerHorizontal);
        PlayerPrefs.SetFloat("playerVertical", playerVertical);

        // NPC
        NPCX = NPC.transform.position.x; // Position
        NPCY = NPC.transform.position.y;
        PlayerPrefs.SetFloat("NPCX", NPCX);
        PlayerPrefs.SetFloat("NPCY", NPCY);

        NPCHorizontal = NPCAnim.GetFloat("Horizontal"); // Facing direction
        NPCVertical = NPCAnim.GetFloat("Vertical");
        PlayerPrefs.SetFloat("NPCHorizontal", NPCHorizontal);
        PlayerPrefs.SetFloat("NPCVertical", NPCVertical);
    }
    #endregion

    #region Load
    public void Load() // Loading 
    {
        Debug.Log("Loaded");

        // Options
        if(PlayerPrefs.GetInt("SprintByDefault") == 1) playermvmnt.SprintByDefYES(); else playermvmnt.SprintByDefNO(); // Sprint by default
        if(PlayerPrefs.GetInt("Fullscreen") == 1) gameManager.FullscreenYES(); else gameManager.FullscreenNO(); // Fullscreen toggle

        // Player
        playerX = PlayerPrefs.GetFloat("playerX"); // Position
        playerY = PlayerPrefs.GetFloat("playerY");
        Vector2 playerLoadPos = new Vector2(playerX, playerY);
        player.transform.position = playerLoadPos;

        playerHorizontal = PlayerPrefs.GetFloat("playerHorizontal"); // Facing direction
        playerVertical = PlayerPrefs.GetFloat("playerVertical");
        playerAnim.SetFloat("Horizontal", playerHorizontal);
        playerAnim.SetFloat("Vertical", playerVertical);

        // NPC
        NPCX = PlayerPrefs.GetFloat("NPCX"); // Position
        NPCY = PlayerPrefs.GetFloat("NPCY");
        Vector2 NPCLoadPos = new Vector2(NPCX, NPCY);
        NPC.transform.position = NPCLoadPos;

        NPCHorizontal = PlayerPrefs.GetFloat("NPCHorizontal"); // Facing direction
        NPCVertical = PlayerPrefs.GetFloat("NPCVertical");
        NPCAnim.SetFloat("Horizontal", NPCHorizontal);
        NPCAnim.SetFloat("Vertical", NPCVertical);
    }
    #endregion
}
