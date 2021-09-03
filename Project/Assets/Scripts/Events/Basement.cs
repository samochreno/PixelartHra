using System.Collections;
using UnityEngine;

public class Basement : MonoBehaviour
{
    [SerializeField] private NPCScript tatkoNpcScript;
    private PathController tatkoPathController;
    private Animator tatkoAnimator;
    private Animator playerAnimator;
    [SerializeField] private Animator skrinaAnimator;
    [SerializeField] private Animator portalAnimator;
    private SpriteRenderer playerRenderer;
    [SerializeField] private GameObject blackscreen;
    [SerializeField] private Sprite screenImage;
    [SerializeField] private SpriteRenderer button;
    [SerializeField] private Sprite buttonPressed;
    [SerializeField] private GameObject portalOff;
    [SerializeField] private GameObject portalOn;

    private void Awake()
    {
        tatkoPathController = tatkoNpcScript.gameObject.GetComponent<PathController>();
        tatkoAnimator = tatkoNpcScript.gameObject.GetComponent<Animator>();
        playerAnimator = Global.playerController.animator;
        playerRenderer = Global.player.GetComponent<SpriteRenderer>();

        portalOff.SetActive(true);
        portalOn.SetActive(false);
    }

    public void Enter()
    {
        Global.playerController.speed = Global.defaultPlayerSpeed * 0.85f;
        tatkoAnimator.SetBool("Afk", true);
    }

    public void Exit()
    {
        Global.playerController.speed = Global.defaultPlayerSpeed;
    }

    public void Event0()
    {
        StartCoroutine(Event1());
    }

    private IEnumerator Event1()
    {
        Global.gameState = GameState.Dialogue;

        tatkoAnimator.SetBool("Afk", false);
        Global.playerController.animator.SetFloat("Horizontal", 0);
        Global.playerController.animator.SetFloat("Vertical", 1);

        yield return new WaitForSeconds(0.25f);
        tatkoAnimator.SetFloat("Horizontal", 0);
        tatkoAnimator.SetFloat("Vertical", -1);

        yield return new WaitForSeconds(0.25f);
        tatkoNpcScript.talkToNode = "Tatko.Event0";
        StartCoroutine(CoDialogueStart());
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
        tatkoAnimator.SetFloat("Horizontal", -1);
        tatkoAnimator.SetFloat("Vertical", 0);

        playerAnimator.SetFloat("Horizontal", 1);
        playerAnimator.SetFloat("Vertical", 0);

        tatkoAnimator.SetTrigger("GiveCable");
        playerAnimator.SetTrigger("GiveCable");

        StartCoroutine(CoEvent3());
    }

    private IEnumerator CoEvent3()
    {
        yield return new WaitForSeconds(1.5f);
        tatkoPathController.StartPath("1");

        yield return new WaitForSeconds(0.55f);
        playerAnimator.SetFloat("Horizontal", 0);
        playerAnimator.SetFloat("Vertical", -1);

        yield return new WaitForSeconds(1f);
        playerAnimator.SetFloat("Horizontal", -1);
        playerAnimator.SetFloat("Vertical", 0);
    }

    public void Event4()
    {
        StartCoroutine(CoEvent4());
    }

    private IEnumerator CoEvent4()
    {
        yield return new WaitForSeconds(1f);
        Global.audioManager.Play("click");
        button.sprite = buttonPressed;
        portalOff.SetActive(false);
        portalOn.SetActive(true);

        yield return new WaitForSeconds(0.2f);
        tatkoAnimator.SetFloat("Horizontal", 1);
        tatkoAnimator.SetFloat("Vertical", 0);

        yield return new WaitForSeconds(0.1f);
        tatkoAnimator.SetFloat("Horizontal", 0);
        tatkoAnimator.SetFloat("Vertical", -1);

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.StartPath("2");
        StartCoroutine(Co2Event4());
    }

    public void Event5()
    {
        StartCoroutine(CoEvent5());
    }

    private IEnumerator CoEvent5()
    {
        yield return null;
        tatkoAnimator.SetFloat("Horizontal", 0);
        tatkoAnimator.SetFloat("Vertical", 1);

        yield return new WaitForSeconds(0.3f);
        tatkoAnimator.SetFloat("Horizontal", 1);
        tatkoAnimator.SetFloat("Vertical", 0);

        yield return new WaitForSeconds(0.2f);
        tatkoPathController.StartPath("3");

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();

        yield return new WaitForSeconds(0.1f);
        tatkoPathController.paths[3].speed -= Get10Percent();
    }

    private float Get10Percent()
    {
        return tatkoPathController.paths[3].speed / 5;
    }

    public void Otocenie()
    {
        tatkoAnimator.SetFloat("Horizontal", 0);
        tatkoAnimator.SetFloat("Vertical", 1);
    }

    private IEnumerator Co2Event4()
    {
        yield return new WaitForSeconds(0.8f);
        Global.audioManager.Play("click");
        skrinaAnimator.SetTrigger("Fall");
        playerRenderer.enabled = false;

        yield return new WaitForSeconds(0.45f);
        Global.audioManager.Play("cymbal");
        portalAnimator.SetTrigger("Boom");
        Global.fullscreenPanel.SetTrigger("PortalBoom");

        blackscreen.SetActive(true);
        Global.gameManager.ShakeCamera(1f, 0.4f);

        yield return new WaitForSeconds(0.4f);
        Global.gameManager.ShakeCamera(5f, 0.4f);

        yield return new WaitForSeconds(0.4f);
        Global.gameManager.ShakeCamera(10f, 0.4f);

        yield return new WaitForSeconds(0.4f);
        Global.gameManager.ShakeCamera(15f, 0.4f);

        yield return new WaitForSeconds(0.4f);
        Global.gameManager.ShakeCamera(20f, 0.4f);

        yield return new WaitForSeconds(0.25f);
        playerRenderer.enabled = true;
        Global.player.transform.position = new Vector2(52, -136);
        playerAnimator.SetFloat("Horizontal", 0);
        playerAnimator.SetFloat("Vertical", -1);

        yield return new WaitForSeconds(5f);
        Global.audioManager.Play("click");
        blackscreen.GetComponent<SpriteRenderer>().sprite = screenImage;
        Global.gameManager.ShakeCamera(1f, 0.05f);

        yield return new WaitForSeconds(2.5f);
        Global.audioManager.Play("click");
        blackscreen.SetActive(false);
        Global.gameState = GameState.Overworld;

        Global.dayNightCycle.SetDayPart(DayNightCycle.DayPart.Night);

        Global.variableStorage.TempSave("KitchenSink_false");
        Global.variableStorage.TempSave("BathroomSink_false");
        Global.variableStorage.TempSave("BathroomBath_false");
        Global.variableStorage.TempSave("WashingMachine_false");
    }

    private IEnumerator CoDialogueStart()
    {
        yield return null;
        tatkoNpcScript.StartDialogue();
    }
}
