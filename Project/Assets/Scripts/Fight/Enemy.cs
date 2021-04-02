using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyData enemyData;
    [SerializeField] int HP, maxHP;

    void Awake()
    {
        HP = enemyData.HP;
        maxHP = enemyData.maxHP;
    }

    void Update()
    {
        if(HP <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        HP -= damage;
        Debug.Log("Damage taken");
    }
}
