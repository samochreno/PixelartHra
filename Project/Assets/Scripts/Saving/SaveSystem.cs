using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class SaveSystem : MonoBehaviour // Save / Load system
{
    [SerializeField] private GameObject characters, dialogueZones;
    [SerializeField] private CustomVariableStorage variableStorage;
    [SerializeField] private ActivatorStorage activatorStorage;
    [SerializeField] private Inventory inventory;
    [HideInInspector] public int timesPlayed;
    private StatsManager statsManager;

    private void Awake() 
    {
        statsManager = GetComponent<StatsManager>();
        timesPlayed = PlayerPrefs.GetInt("TimesPlayed") + 1;
    }

    [YarnCommand("save")]
    public void Save() // Saving
    {
        PlayerPrefs.SetInt("TimesPlayed", timesPlayed);
        PlayerPrefs.SetInt("Reset", 0);
        
        statsManager.MaxOutHP();

        Global.playerController.Save(); // Player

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

        inventory.Save();

        statsManager.Save();
    }

    public void Load() // Loading 
    {

        Global.playerController.Load(); // Player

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

        inventory.Load();

        statsManager.Load();
    }

    public void Reset() // Po resete musi vzdy nasledovat Load();
    {
        Global.playerController.Reset(); // Player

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

        inventory.Reset();

        statsManager.Reset();

        InputManager.Reset();
        
        StartCoroutine(CoReset());
    }

    private IEnumerator CoReset()
    {
        yield return null;
        Load();
    }
}
