using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class SaveSystem : MonoBehaviour // Save / Load system
{
    [SerializeField] GameObject player, characters, dialogueZones;
    [SerializeField] CustomVariableStorage variableStorage;
    [SerializeField] ActivatorStorage activatorStorage;
    [HideInInspector] public int doSprintByDefault, timesPlayed;
    PlayerController playerScript;
    GameManager gameManager;

    void Awake() 
    {
        timesPlayed = PlayerPrefs.GetInt("TimesPlayed") + 1;
        playerScript = player.GetComponent<PlayerController>();
        gameManager = GetComponent<GameManager>();
    }

    [YarnCommand("save")]
    public void Save() // Saving
    {
        PlayerPrefs.SetInt("TimesPlayed", timesPlayed);
        PlayerPrefs.SetInt("Reset", 0);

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

        variableStorage.Save();

        activatorStorage.Save();
    }

    public void Load() // Loading 
    {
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

        variableStorage.Load();

        activatorStorage.Load();
    }

    public void Reset() // Po resete musi vzdy nasledovat Load();
    {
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

        variableStorage.Reset();

        activatorStorage.Reset();
        
        StartCoroutine(CoReset());
    }

    IEnumerator CoReset()
    {
        yield return null;
        Load();
    }
}
