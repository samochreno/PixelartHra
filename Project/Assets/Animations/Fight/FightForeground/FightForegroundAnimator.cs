using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightForegroundAnimator : MonoBehaviour
{
    [SerializeField] Animator fightTransitionOut;

    void PlayAnimation()
    {
        fightTransitionOut.SetTrigger("out");
    }
}
