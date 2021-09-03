using System.Collections;
using UnityEngine;

public class RoomTransition : MonoBehaviour
{
    public Vector2 transition;
    [SerializeField] private Side sideOut = Side.Default;

    public void OnEnter()
    {
        StartCoroutine(Transition());

        // if(Global.DEBUGMODE == false) StartCoroutine(Transition());
        // else StartCoroutine(DebugTransition());
    }
    
    private IEnumerator Transition()
    {
        Global.gameState = GameState.RoomTransition;
        Global.fullscreenPanel.SetTrigger("fadeInTransition");

        yield return new WaitForSeconds(0.5f);
        Global.player.transform.position = new Vector2(transition.x, transition.y);
        Global.fullscreenPanel2.SetTrigger("fadeOutTransition");
        Global.gameState = GameState.Overworld;

        var horizontal = 0;
        var vertical = 0;

        switch(sideOut)
        {
            case Side.Up:
                horizontal = 0;
                vertical = 1;
                break;
            case Side.Down:
                horizontal = 0;
                vertical = -1;
                break;
            case Side.Left:
                horizontal = -1;
                vertical = 0;
                break;
            case Side.Right:
                horizontal = 1;
                vertical = 0;
                break;
        }

        if(sideOut != Side.Default)
        {
            Global.playerController.animator.SetFloat("Horizontal", horizontal);
            Global.playerController.animator.SetFloat("Vertical", vertical);
        }
    }

    private IEnumerator DebugTransition()
    {
        yield return null;
        Global.player.transform.position = new Vector2(transition.x, transition.y);
        
        var horizontal = 0;
        var vertical = 0;

        switch(sideOut)
        {
            case Side.Up:
                horizontal = 0;
                vertical = 1;
                break;
            case Side.Down:
                horizontal = 0;
                vertical = -1;
                break;
            case Side.Left:
                horizontal = -1;
                vertical = 0;
                break;
            case Side.Right:
                horizontal = 1;
                vertical = 0;
                break;
        }

        if(sideOut != Side.Default)
        {
            Global.playerController.animator.SetFloat("Horizontal", horizontal);
            Global.playerController.animator.SetFloat("Vertical", vertical);
        }
    }
}
