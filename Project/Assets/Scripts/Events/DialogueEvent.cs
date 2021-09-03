using System.Collections;
using UnityEngine;

public class DialogueEvent : MonoBehaviour
{
    [SerializeField] private NPCScript npcScript;
    [SerializeField] private string nodeToLoad;

    public void Event()
    {
        npcScript.talkToNode = npcScript.characterName + "." + nodeToLoad;
        StartCoroutine(CoDialogueStart());
    }

    private IEnumerator CoDialogueStart()
    {
        yield return null;
        npcScript.StartDialogue();
    }
}
