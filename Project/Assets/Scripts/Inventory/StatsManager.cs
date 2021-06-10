using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatsManager : MonoBehaviour
{
    [System.Serializable]
    public class Level
    {
        public int xpRequired;
        public int levelID;
    }

    public Level[] Levels;

    Level storeLevel;

    public Level currentLevel() // Level
    {
        foreach(Level thisLevel in Levels)
        {
            if(xp >= Levels[thisLevel.levelID].xpRequired && xp < Levels[thisLevel.levelID + 1].xpRequired)
            {
                storeLevel = thisLevel;
            }   
        }
        return storeLevel;
    }

    public int baseHP() // HP
    {
        if(currentLevel().levelID < 1)
        {
            return 1000;
        }
        else
        {
            return 2000;
        }
    }

    public int baseDamage() // Damage
    {
        if(currentLevel().levelID < 1)
        {
            return 20;
        }
        else
        {
            return 40;
        }
    }

    public float defaultRunSpeed = 11f;
    public int currentHP, xp, gold;

    public int damage()
    {
        return baseDamage() + Global.inventory.currentWeapon.damage;
    }

    public float attackRange()
    {
        return Global.inventory.currentWeapon.attackRange;
    }

    public float runSpeed()
    {
        return defaultRunSpeed + Global.inventory.currentBoots.bonusRunSpeed;
    }

    public float hitFlashDuration()
    {
        return Global.inventory.currentWeapon.hitFlashDuration;
    }

    public float shakeIntensity()
    {
        return Global.inventory.currentWeapon.shakeIntensity;
    }

    public float shakeTime()
    {
        return Global.inventory.currentWeapon.shakeTime;
    }

    public GameObject hitParticle()
    {
        return Global.inventory.currentWeapon.hitParticle;
    }

    public bool canDoubleJump()
    {
        return Global.inventory.currentBoots.canDoubleJump;
    }

    public int maxHP()
    {
        return baseHP();
    }

    public int defense()
    {
        return Global.inventory.currentArmor.defense;
    }

    void Start()
    {
        StartCoroutine(CoStart());
    }

    IEnumerator CoStart()
    {
        yield return null;
        MaxOutHP();
    }

    public void MaxOutHP()
    {
        currentHP = maxHP();
    }

    public float currentFightXP;

    public void Save()
    {
        PlayerPrefs.SetInt("PlayerXPSave", xp);
        PlayerPrefs.SetInt("PlayerGoldSave", gold);
    }

    public void Load()
    {
        xp = PlayerPrefs.GetInt("PlayerXPSave");
        gold = PlayerPrefs.GetInt("PlayerGoldSave");
    }

    public void Reset()
    {
        PlayerPrefs.SetInt("PlayerXPSave", 0);
        PlayerPrefs.SetInt("PlayerGoldSave", 0);
    }
}
