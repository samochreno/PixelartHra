using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using Yarn.Unity;
using System;

public class NPCSave : MonoBehaviour
{
    #region Variables
    NPCScript npcscript;
    string characterName;
    [SerializeField] SaveSystem saveSystem;
    Vector2 startPosition;
    bool isRotatable, isNPC;
    int startFacingSide;

    void Awake()
    {
        npcscript = GetComponent<NPCScript>();
        characterName = npcscript.characterName;
        isRotatable = npcscript.isRotatable;
        isNPC = npcscript.isNPC;
        startFacingSide = npcscript.startFacingSide;
        PlayerPrefs.SetFloat(characterName + "StartPositionX", transform.position.x);
        PlayerPrefs.SetFloat(characterName + "StartPositionY", transform.position.y);
    }

    void Start()
    {
        StartCoroutine(ResetTempSave());
    }

    IEnumerator ResetTempSave()
    {
        yield return null;
        PlayerPrefs.SetString(characterName + "LoadNode", PlayerPrefs.GetString(characterName + "DialogueSave"));
    }

    public void Save()
    {
        SaveDialogue();
        if(isNPC == true) SavePosition();
        if(isRotatable == true) SaveFacingSide();
    }

    public void Load()
    {
        LoadDialogue();
        if(isNPC == true) LoadPosition();
        if(isRotatable == true) LoadFacingSide();
    }

    public void Reset()
    {
        ResetDialogue();
        if(isNPC == true) ResetPosition();
        if(isRotatable == true) ResetFacingSide();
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
        if(String.IsNullOrEmpty(PlayerPrefs.GetString(characterName + "DialogueSave")))
        {
            PlayerPrefs.SetString(characterName + "DialogueSave", characterName + ".Start");
            LoadDialogue();
        }
        else
        {
            npcscript.LoadNode(PlayerPrefs.GetString(characterName + "DialogueSave"));
        }
    }

    void ResetDialogue()
    {
        PlayerPrefs.SetString(characterName + "DialogueSave", characterName + ".Start");
        PlayerPrefs.SetString(characterName + "LoadNode", characterName + ".Start");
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
        PlayerPrefs.SetFloat(characterName + "PositionSaveX", PlayerPrefs.GetFloat(characterName + "StartPositionX"));
        PlayerPrefs.SetFloat(characterName + "PositionSaveY", PlayerPrefs.GetFloat(characterName + "StartPositionY"));
    }
    #endregion

    #region FacingSide
    void SaveFacingSide()
    {
        PlayerPrefs.SetInt(characterName + "FacingSideSave", npcscript.facingSide);
    }

    void LoadFacingSide()
    {
        npcscript.facingSide = PlayerPrefs.GetInt(characterName + "FacingSideSave");
        StartCoroutine(CoFace());
    }

    void ResetFacingSide()
    {
        PlayerPrefs.SetInt(characterName + "FacingSideSave", startFacingSide);
    }

    IEnumerator CoFace()
    {
        yield return null;
        npcscript.Face();
    }
    #endregion
}