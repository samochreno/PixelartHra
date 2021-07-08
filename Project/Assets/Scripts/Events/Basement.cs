using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Basement : MonoBehaviour
{
    [SerializeField] private NPCScript tatkoNpcScript;

    public void Event0()
    {
        Global.gameState = GameState.Dialogue;
        tatkoNpcScript.LoadNode("Tatko.Event0");
        StartCoroutine(CoDialogueStart());
        tatkoNpcScript.anim.SetFloat("Horizontal", 0);
        tatkoNpcScript.anim.SetFloat("Vertical", -1);
        Global.playerController.animator.SetFloat("Horizontal", 1);
        Global.playerController.animator.SetFloat("Vertical", 0);
    }

    public void Event1()
    {
        Global.gameState = GameState.Dialogue;
        tatkoNpcScript.LoadNode("Tatko.Event1");
        StartCoroutine(CoDialogueStart());
        tatkoNpcScript.anim.SetFloat("Horizontal", 0);
        tatkoNpcScript.anim.SetFloat("Vertical", -1);
        Global.playerController.animator.SetFloat("Horizontal", 0);
        Global.playerController.animator.SetFloat("Vertical", 1);
    }

    public void Event2()
    {
        Global.gameState = GameState.Cutscene;
        tatkoNpcScript.gameObject.GetComponent<PathController>().StartPath("0");
        Global.playerController.animator.SetFloat("Horizontal", 1);
        Global.playerController.animator.SetFloat("Vertical", 0);
    }

    public void Event3()
    {
        Global.gameState = GameState.Cutscene;
        tatkoNpcScript.anim.SetFloat("Horizontal", -1);
        tatkoNpcScript.anim.SetFloat("Vertical", 0);
        Global.playerController.animator.SetFloat("Horizontal", 1);
        Global.playerController.animator.SetFloat("Vertical", 0);
        tatkoNpcScript.gameObject.GetComponent<Animator>().SetTrigger("GiveCable");
        Global.playerController.animator.SetTrigger("GiveCable");
        StartCoroutine(CoEvent4());
    }

    private IEnumerator CoEvent4()
    {
        yield return new WaitForSeconds(1.5f);
        Event4();
    }

    public void Event4()
    {
        Global.gameState = GameState.Cutscene;
        tatkoNpcScript.gameObject.GetComponent<PathController>().StartPath("1");
    }

    public void Event5()
    {
        Global.gameState = GameState.Cutscene;
        tatkoNpcScript.gameObject.GetComponent<Animator>().SetTrigger("CableFall");
    }

    private IEnumerator CoDialogueStart()
    {
        yield return null;
        tatkoNpcScript.StartDialogue();
    }
}
