using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using Yarn.Unity;

public class NPCSave : MonoBehaviour
{
    #region Variables
    NPCScript npcscript;
    string characterName;
    [SerializeField] SaveSystem saveSystem;
    [SerializeField] Vector2 startPosition;

    void Awake()
    {
        npcscript = GetComponent<NPCScript>();
        characterName = npcscript.characterName;
    }

    public void Save()
    {
        SaveDialogue();
        SavePosition();
    }

    public void Load()
    {

        LoadDialogue();
        LoadPosition();
    }

    public void Reset()
    {
        ResetDialogue();
        ResetPosition();
    }
    #endregion

    #region Dialogue
    [YarnCommand("saveandload")]
    public void TempSaveAndLoad(string saveNodeName)
    {
        PlayerPrefs.SetString(characterName + "LoadNode", characterName + "." + saveNodeName);
        npcscript.LoadNode(PlayerPrefs.GetString(characterName + "LoadNode"));
    }

    void SaveDialogue()
    {
        PlayerPrefs.SetString(characterName + "DialogueSave", PlayerPrefs.GetString(characterName + "LoadNode"));
    }

    void LoadDialogue()
    {
        if(PlayerPrefs.GetString(characterName + "DialogueSave") != null)
        {
            npcscript.LoadNode(PlayerPrefs.GetString(characterName + "DialogueSave"));
        }
        if(PlayerPrefs.GetString(characterName + "DialogueSave") == null)
        {
            ResetDialogue();
        }
    }

    void ResetDialogue()
    {
        PlayerPrefs.SetString(characterName + "DialogueSave", characterName + ".Start");
    }
    #endregion

    #region Position
    void SavePosition()
    {
        PlayerPrefs.SetFloat(characterName + "PositionSaveX", transform.position.x);
        PlayerPrefs.SetFloat(characterName + "PositionSaveY", transform.position.y);
    }

    void LoadPosition()
    {
        transform.position = new Vector2(PlayerPrefs.GetFloat(characterName + "PositionSaveX"), PlayerPrefs.GetFloat(characterName + "PositionSaveY"));
    }

    void ResetPosition()
    {
        PlayerPrefs.SetFloat(characterName + "PositionSaveX", startPosition.x);
        PlayerPrefs.SetFloat(characterName + "PositionSaveY", startPosition.y);
    }
    #endregion
}