using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class SaveSystem : MonoBehaviour // Save / Load system
{
    [SerializeField] GameObject player, characters, dialogueZones;
    [HideInInspector] public int doSprintByDefault, timesPlayed;
    PlayerController playerScript;
    GameManager gameManager;

    void Awake() 
    {
        timesPlayed = PlayerPrefs.GetInt("TimesPlayed") + 1;
        playerScript = player.GetComponent<PlayerController>();
        gameManager = gameObject.GetComponent<GameManager>();
    }

    public void Save() // Saving
    {
        Debug.Log("Saved");
        PlayerPrefs.SetInt("TimesPlayed", timesPlayed);

        // Options
        PlayerPrefs.SetInt("SprintByDefault", doSprintByDefault); // Sprint by default

        playerScript.Save(); // Player

        foreach(Transform child in characters.transform) // NPCs
        {
            NPCSave npcscript = child.GetComponent<NPCSave>();
            npcscript.Save();
        }

        foreach(Transform child in dialogueZones.transform) // Objects
        {
            NPCSave npcscript = child.GetComponent<NPCSave>();
            npcscript.Save();
        }
    }

    public void Load() // Loading 
    {
        Debug.Log("Loaded");

        // Options
        if(PlayerPrefs.GetInt("SprintByDefault") == 1) playerScript.SprintByDefYES(); else playerScript.SprintByDefNO(); // Sprint by default

        playerScript.Load(); // Player

        foreach(Transform child in characters.transform) // NPCs
        {
            NPCSave npcscript = child.GetComponent<NPCSave>();
            npcscript.Load();
        }

        foreach(Transform child in dialogueZones.transform) // Objects
        {
            NPCSave npcscript = child.GetComponent<NPCSave>();
            npcscript.Load();
        }
    }

    public void Reset() // Po resete musi vzdy nasledovat Load();
    {
        Debug.Log("Reset");

        // Loading
        PlayerPrefs.SetInt("SprintByDefault", 0); // Sprint by default

        playerScript.Reset(); // Player

        foreach(Transform child in characters.transform) // NPCs
        {
            NPCSave npcscript = child.GetComponent<NPCSave>();
            npcscript.Reset();
        }

        foreach(Transform child in dialogueZones.transform) // Objects
        {
            NPCSave npcscript = child.GetComponent<NPCSave>();
            npcscript.Reset();
        }
        
        StartCoroutine(CoReset());
    }

    IEnumerator CoReset()
    {
        yield return null;
        Load();
    }

    [YarnCommand("save")]
    public void YarnSave()
    {
        Save();
    }
}
