using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatsManager : MonoBehaviour
{
    public int defaultMaxHP = 1000;
    public float defaultRunSpeed = 11f;
    public int maxHP, currentHP, xp, gold, damage;
    public bool canDoubleJump;
    public float shakeIntensity, shakeTime, hitFlashDuration, runSpeed, attackRange;
    public GameObject hitParticle;
    public int level()
    {
        if(xp > 100)
        {
            return 1;
        }
        else
        {
            return 0;
        }
    }

    void Awake()
    {
        maxHP = defaultMaxHP + Global.inventory.currentArmor.armor;
        currentHP = maxHP;
        hitParticle = Global.inventory.currentWeapon.hitParticle;
        canDoubleJump = Global.inventory.currentBoots.canDoubleJump;
        shakeIntensity = Global.inventory.currentWeapon.shakeIntensity;
        shakeTime = Global.inventory.currentWeapon.shakeTime;
        hitFlashDuration = Global.inventory.currentWeapon.hitFlashDuration;
        runSpeed = defaultRunSpeed + Global.inventory.currentBoots.bonusRunSpeed;
        attackRange = Global.inventory.currentWeapon.attackRange;
        damage = Global.inventory.currentWeapon.damage;
    }

    public void MaxOutHP()
    {
        currentHP = maxHP;
    }

    public void Save()
    {
        // Save XP
        // Save LEVEL
        // Save GOLD
    }

    public void Load()
    {
        // Load XP
        // Load LEVEL
        // Load GOLD
    }

    public void Reset()
    {
        // Reset XP
        // Reset LEVEL
        // Reset GOLD
    }
}
