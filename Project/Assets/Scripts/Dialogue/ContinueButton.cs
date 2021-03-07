using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;
public class ContinueButton : MonoBehaviour
{
    DialogueUI dialogueUI;

    void Start()
    {
        dialogueUI = gameObject.GetComponent<DialogueUI>();
    }
    void Update()
    {
        if(Input.GetButtonDown("Interact"))
        {
            dialogueUI.MarkLineComplete();
        }
    }
}
