using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using Yarn.Unity;
using System;

public class NPCSave : MonoBehaviour
{
    #region Variables
    private NPCScript npcscript;
    private string characterName;
    private Vector2 startPosition;
    private bool isRotatable, isMoving;
    private int startFacingSide;

    private void Awake()
    {
        npcscript = GetComponent<NPCScript>();
        characterName = npcscript.characterName;
        isRotatable = npcscript.isRotatable;
        isMoving = npcscript.isMoving;
        startFacingSide = npcscript.startFacingSide;
        PlayerPrefs.SetFloat(characterName + "StartPositionX", transform.position.x);
        PlayerPrefs.SetFloat(characterName + "StartPositionY", transform.position.y);
    }

    private void Start()
    {
        StartCoroutine(ResetTempSave());
    }

    private IEnumerator ResetTempSave()
    {
        yield return null;
        PlayerPrefs.SetString(characterName + "LoadNode", PlayerPrefs.GetString(characterName + "DialogueSave"));
    }

    public void Save()
    {
        SaveDialogue();
        if(isMoving == true) SavePosition();
        if(isRotatable == true) SaveFacingSide();
    }

    public void Load()
    {
        LoadDialogue();
        if(isMoving == true) LoadPosition();
        if(isRotatable == true) LoadFacingSide();
    }

    public void Reset()
    {
        ResetDialogue();
        if(isMoving == true) ResetPosition();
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

    private void SaveDialogue()
    {
        PlayerPrefs.SetString(characterName + "DialogueSave", PlayerPrefs.GetString(characterName + "LoadNode"));
    }

    private void LoadDialogue()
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

    private void ResetDialogue()
    {
        PlayerPrefs.SetString(characterName + "DialogueSave", characterName + ".Start");
        PlayerPrefs.SetString(characterName + "LoadNode", characterName + ".Start");
    }
    #endregion

    #region Position
    private void SavePosition()
    {
        PlayerPrefs.SetFloat(characterName + "PositionSaveX", transform.position.x);
        PlayerPrefs.SetFloat(characterName + "PositionSaveY", transform.position.y);
    }

    private void LoadPosition()
    {
        transform.position = new Vector2(PlayerPrefs.GetFloat(characterName + "PositionSaveX"), PlayerPrefs.GetFloat(characterName + "PositionSaveY"));
    }

    private void ResetPosition()
    {
        PlayerPrefs.SetFloat(characterName + "PositionSaveX", PlayerPrefs.GetFloat(characterName + "StartPositionX"));
        PlayerPrefs.SetFloat(characterName + "PositionSaveY", PlayerPrefs.GetFloat(characterName + "StartPositionY"));
    }
    #endregion

    #region Facing Side
    private void SaveFacingSide()
    {
        PlayerPrefs.SetInt(characterName + "FacingSideSave", npcscript.facingSide);
    }

    private void LoadFacingSide()
    {
        npcscript.facingSide = PlayerPrefs.GetInt(characterName + "FacingSideSave");
        StartCoroutine(CoFace());
    }

    private void ResetFacingSide()
    {
        PlayerPrefs.SetInt(characterName + "FacingSideSave", startFacingSide);
    }

    private IEnumerator CoFace()
    {
        yield return null;
        npcscript.Face();
    }
    #endregion
}