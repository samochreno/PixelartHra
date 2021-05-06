using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivatorScript : MonoBehaviour
{
    [SerializeField] ActivatorStorage activatorStorage;
    string eventName;
    [SerializeField] NPCScript npcScript;
    [SerializeField] string nodeToLoad;

    void Awake()
    {
        eventName = gameObject.name;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox")
        {
            activatorStorage.ActivateEvent(eventName);
            npcScript.LoadNode(npcScript.characterName + "." + nodeToLoad);
            StartCoroutine(CoDialogueStart());
        }
    }

    IEnumerator CoDialogueStart()
    {
        yield return null;
        npcScript.StartDialogue();
    }
}
