using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Basement : MonoBehaviour
{
    [SerializeField] private NPCScript tatkoNpcScript;
    private PathController tatkoPathController;
    private Animator tatkoAnimator;
    private Animator playerAnimator;

    private void Start()
    {
        tatkoPathController = tatkoNpcScript.gameObject.GetComponent<PathController>();
        tatkoAnimator = tatkoNpcScript.gameObject.GetComponent<Animator>();
        playerAnimator = Global.playerController.animator;
    }

    public void Event0()
    {
        Global.gameState = GameState.Dialogue;

        tatkoNpcScript.LoadNode("Tatko.Event0");
        StartCoroutine(CoDialogueStart());

        tatkoNpcScript.anim.SetFloat("Horizontal", 0);
        tatkoNpcScript.anim.SetFloat("Vertical", -1);

        Global.playerController.animator.SetFloat("Horizontal", 0);
        Global.playerController.animator.SetFloat("Vertical", 1);
    }

    public void Event2()
    {
        Global.gameState = GameState.Cutscene;

        tatkoPathController.StartPath("0");

        playerAnimator.SetFloat("Horizontal", 1);
        playerAnimator.SetFloat("Vertical", 0);
    }

    public void Event3()
    {
        Global.gameState = GameState.Cutscene;

        tatkoNpcScript.anim.SetFloat("Horizontal", -1);
        tatkoNpcScript.anim.SetFloat("Vertical", 0);

        playerAnimator.SetFloat("Horizontal", 1);
        playerAnimator.SetFloat("Vertical", 0);

        tatkoAnimator.SetTrigger("GiveCable");
        playerAnimator.SetTrigger("GiveCable");

        StartCoroutine(CoEvent3());
    }

    private IEnumerator CoEvent3()
    {
        yield return new WaitForSeconds(1.5f);

        Event4();
    }

    public void Event4()
    {
        Global.gameState = GameState.Cutscene;

        tatkoPathController.StartPath("1");

        StartCoroutine(CoEvent4());
    }

    private IEnumerator CoEvent4()
    {
        yield return new WaitForSeconds(0.55f);

        playerAnimator.SetFloat("Horizontal", 0);
        playerAnimator.SetFloat("Vertical", -1);
    }

    public void Event5()
    {
        Global.gameState = GameState.Cutscene;

        tatkoAnimator.SetTrigger("CableFall");
    }

    private IEnumerator CoDialogueStart()
    {
        yield return null;

        tatkoNpcScript.StartDialogue();
    }
}
