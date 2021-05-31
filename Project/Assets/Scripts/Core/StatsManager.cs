using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatsManager : MonoBehaviour
{
    public enum Levels
    {
        level1 = 20,
        level2 = 100,
        level3 = 500,
        level4 = 1500,
        level5 = 5000
    };

    int returnLevel;
    public int level() // Level
    {
        if(xp <= ((int)Levels.level1))
        {
            returnLevel = 0;
        }
        else if(xp > ((int)Levels.level1) && xp <= ((int)Levels.level2))
        {
            returnLevel = 1;
        }
        else if(xp > ((int)Levels.level2) && xp <= ((int)Levels.level3))
        {
            returnLevel = 2;
        }
        else if(xp > ((int)Levels.level3) && xp <= ((int)Levels.level4))
        {
            returnLevel = 3;
        }
        else if(xp > ((int)Levels.level4) && xp <= ((int)Levels.level5))
        {
            returnLevel = 4;
        }
        else if(xp > ((int)Levels.level5))
        {
            returnLevel = 5;
        }

        return returnLevel;
    }

    public int nextLevel()
    {
        if(level() == 0) return ((int)Levels.level1);
        else if(level() == 1) return ((int)Levels.level2);
        else if(level() == 2) return ((int)Levels.level3);
        else if(level() == 3) return ((int)Levels.level4);
        else if(level() == 4) return ((int)Levels.level5);
        else return 0;
    }

    void Update(){print(level());}

    public int baseHP() // HP
    {
        if(level() >= 1)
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
        if(level() >= 1)
        {
            return 1000;
        }
        else
        {
            return 2000;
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
        return baseHP() + Global.inventory.currentArmor.armor;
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

    public void Save()
    {
        // Save XP
        // Save GOLD
    }

    public void Load()
    {
        // Load XP
        // Load GOLD
    }

    public void Reset()
    {
        // Reset XP
        // Reset GOLD
    }
}
