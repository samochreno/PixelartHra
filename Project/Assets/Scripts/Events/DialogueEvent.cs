using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueEvent : MonoBehaviour
{
    [SerializeField] private NPCScript npcScript;
    [SerializeField] private string nodeToLoad;

    public void Event()
    {
        npcScript.LoadNode(npcScript.characterName + "." + nodeToLoad);
        StartCoroutine(CoDialogueStart());
    }

    private IEnumerator CoDialogueStart()
    {
        yield return null;
        npcScript.StartDialogue();
    }
}
