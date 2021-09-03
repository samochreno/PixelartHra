using System.Collections;
using UnityEngine;
using Yarn.Unity;

public class SaveSystem : MonoBehaviour
{
    [SerializeField] private GameObject characters;
    [SerializeField] private GameObject dialogueZones;
    [SerializeField] private CustomVariableStorage variableStorage;
    [SerializeField] private ActivatorStorage activatorStorage;
    [SerializeField] private Inventory inventory;
    [HideInInspector] public int timesPlayed;
    private StatsManager statsManager;
    private DayNightCycle dayNightCycle;

    private void Awake() 
    {
        dayNightCycle = GetComponent<DayNightCycle>();
        statsManager = GetComponent<StatsManager>();
        timesPlayed = PlayerPrefs.GetInt("TimesPlayed") + 1;
    }

    [YarnCommand("save")]
    public void Save()
    {
        PlayerPrefs.SetInt("TimesPlayed", timesPlayed);
        PlayerPrefs.SetInt("Reset", 0);
        
        statsManager.MaxOutHP();

        Global.playerController.Save();

        foreach(Transform child in characters.transform)
        {
            NPCSave npcscript = child.GetComponent<NPCSave>();
            npcscript.Save();
        }

        foreach(Transform child in dialogueZones.transform)
        {
            NPCSave npcscript = child.GetComponent<NPCSave>();
            npcscript.Save();
        }

        variableStorage.Save();

        activatorStorage.Save();

        inventory.Save();

        statsManager.Save();

        dayNightCycle.Save();
    }

    public void Load()
    {

        Global.playerController.Load();

        foreach(Transform child in characters.transform)
        {
            child.GetComponent<NPCSave>().Load();
        }

        foreach(Transform child in dialogueZones.transform) 
        {
            child.GetComponent<NPCSave>().Load();
        }

        variableStorage.Load();

        activatorStorage.Load();

        inventory.Load();

        statsManager.Load();

        dayNightCycle.Load();
    }

    public void Reset()
    {
        Global.playerController.Reset();

        foreach(Transform child in characters.transform)
        {
            NPCSave npcscript = child.GetComponent<NPCSave>();
            npcscript.Reset();
        }

        foreach(Transform child in dialogueZones.transform)
        {
            NPCSave npcscript = child.GetComponent<NPCSave>();
            npcscript.Reset();
        }

        variableStorage.Reset();

        activatorStorage.Reset();

        inventory.Reset();

        statsManager.Reset();

        InputManager.Reset();

        dayNightCycle.Reset();
        
        StartCoroutine(CoReset());
    }

    private IEnumerator CoReset()
    {
        yield return null;
        Load();
    }
}
