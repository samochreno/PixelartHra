using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightTransitionAnimator : MonoBehaviour
{
    [SerializeField] Animator fullscreenPanel;
    [SerializeField] GameObject postProcessing;

    public void Event0()
    {
        postProcessing.SetActive(true);
    }

    public void Event1()
    {
        fullscreenPanel.SetTrigger("fadeFightStart");
    }

    public void Event2()
    {
        Global.gameManager.FightCo1();
        Global.gameManager.fightForeground.enabled = true;
        Global.currentEnemy.GetComponent<Enemy>().ResetDirection();
    }

    public void Event3()
    {
        StartCoroutine(CoEvent3());
    }

    IEnumerator CoEvent3()
    {
        yield return new WaitForSeconds(0.5f);
        Global.gameManager.ActualFightStart();
        Global.gameManager.HPBarsAndFacesOn();
        postProcessing.SetActive(false);
    }
}
