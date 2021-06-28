using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightTransitionInAnimator : MonoBehaviour
{
    [SerializeField] Animator fullscreenPanel, fullscreenPanel2;
    [SerializeField] GameObject postProcessing;

    private IEnumerator Transition()
    {
        postProcessing.SetActive(true);
        fullscreenPanel.SetTrigger("fadeInTransition");

        yield return new WaitForSeconds(0.5f);

        fullscreenPanel2.SetTrigger("fadeOutTransition");
        Global.gameManager.FightCo1();
        Global.gameManager.fightForeground.enabled = true;
        Global.currentEnemy.GetComponent<Enemy>().ResetDirection();

        yield return new WaitForSeconds(1f);

        Global.gameManager.ActualFightStart();
        Global.gameManager.HPBarsAndFacesOn();
        postProcessing.SetActive(false);
    }
}