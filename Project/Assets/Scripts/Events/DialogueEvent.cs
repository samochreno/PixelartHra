using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueEvent : MonoBehaviour
{
    [SerializeField] NPCScript npcScript;
    [SerializeField] string nodeToLoad;

    public void Event()
    {
        npcScript.LoadNode(npcScript.characterName + "." + nodeToLoad);
        StartCoroutine(CoDialogueStart());
    }

    IEnumerator CoDialogueStart()
    {
        yield return null;
        npcScript.StartDialogue();
    }
}
