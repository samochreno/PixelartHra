using System.Collections;
using UnityEngine;

public class FightTransitionInAnimator : MonoBehaviour
{
    private IEnumerator Transition()
    {
        Global.grayscale.SetActive(true);
        Global.fullscreenPanel.SetTrigger("fadeInTransition");

        yield return new WaitForSeconds(0.5f);
        Global.fullscreenPanel2.SetTrigger("fadeOutTransition");
        Global.gameManager.FightCo1();
        Global.gameManager.fightForeground.enabled = true;

        yield return new WaitForSeconds(1f);
        Global.gameManager.ActualFightStart();
        Global.gameManager.HPBarsAndFacesOn();
        Global.grayscale.SetActive(false);
    }
}