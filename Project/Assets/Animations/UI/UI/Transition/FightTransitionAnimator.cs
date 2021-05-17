using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightTransitionAnimator : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    [SerializeField] FightPlayerController fightPlayerController;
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
        gameManager.FightCo1();
        gameManager.HPBarsAndFacesOn();
        postProcessing.SetActive(false);
    }

    public void Event3()
    {
        fightPlayerController.StartMovement();
        Global.fightManager.StartEnemyMovement();
    }
}
