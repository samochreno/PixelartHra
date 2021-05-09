using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyData enemyData;
    [HideInInspector] public string enemyName;
    /*[HideInInspector]*/ public int HP;
    /*[HideInInspector]*/ public int maxHP;
    [HideInInspector] public int damage;
    [HideInInspector] public int xp;
    [HideInInspector] public int gold;
    [HideInInspector] public float spawnX;
    [HideInInspector] public float spawnY;
    SimpleFlash flashEffect;
    float newPosX, newPosY;

    void Awake()
    {
        enemyName = enemyData.enemyName;
        HP = enemyData.HP;
        maxHP = enemyData.maxHP;
        damage = enemyData.damage;
        xp = enemyData.xp;
        gold = enemyData.gold;
        spawnX = enemyData.spawnX;
        spawnY = enemyData.spawnY;

        flashEffect = GetComponent<SimpleFlash>();
    }

    void Update()
    {
        PixelSnap();
    }

    void FixedUpdate()
    {
        PixelSnap();
    }

    void PixelSnap() // multipleOf = 1 / PPU
    {
        newPosX = Mathf.Round(transform.position.x / Global.pixelSnap) * Global.pixelSnap;
        newPosY = Mathf.Round(transform.position.y / Global.pixelSnap) * Global.pixelSnap;

        transform.position = (new Vector2(newPosX, newPosY));
    }

    public void TakeDamage(GameManager gameManager, int damageToTake, float shakeIntensity, float shakeTime, float hitFlashDuration,HealthBar healthBar, AudioManager audioManager)
    {
        HP -= damageToTake;

        if(HP <= 0)
        {
            Die();
        }

        flashEffect.duration = hitFlashDuration;
        flashEffect.Flash();
        gameManager.ShakeCamera(shakeIntensity, shakeTime);

        healthBar.SetHealth(maxHP, HP);

        audioManager.Play("hitEnemy");
    }

    void Die()
    {
        // Die animation

        Destroy(gameObject);
    }
}