using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightPlayerAttack : MonoBehaviour
{
    public float timeBtwAttack;
    public float startTimeBtwAttack, attackRange;
    public Transform attackPos;
    public LayerMask whatIsEnemies;
    public int damage;
    public GameObject enemy;
    bool enemyInRange;

    public void Swing()
    {
        if(timeBtwAttack <= 0)
        {
            if(enemyInRange == true)
            {
                enemy.GetComponent<Enemy>().TakeDamage(damage); // Musim spravit enemyinrange aby fungovalo nejak
                Debug.Log("interactfight");
            } 
        }
        else
        {
            timeBtwAttack -= Time.deltaTime;
        }
    }
}
