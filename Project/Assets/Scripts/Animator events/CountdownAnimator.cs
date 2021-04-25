using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CountdownAnimator : MonoBehaviour
{
    [SerializeField] AudioManager audioManager;
    [SerializeField] GameManager gameManager;
    [SerializeField] FightPlayerMovement fightPlayerMovement;

    public void Countdown321Sound()
    {
        audioManager.Play("countdown321");
    }

    public void CountdownEndSound()
    {
        audioManager.Play("countdownEnd");
    }

    public void ActualFightStart()
    {
        gameManager.HPBarsAndFacesOn();
        fightPlayerMovement.StartMovement();
    }
}
