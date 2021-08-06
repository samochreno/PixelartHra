using System.Collections;
using UnityEngine;

public class StatsManager : MonoBehaviour
{
    [System.Serializable]
    public class Level
    {
        [HideInInspector] public int levelID;
        public int xpRequired;
        public int baseHP;
        public int baseDamage;
    }

    public Level[] Levels;
    public float defaultRunSpeed = 11f;
    public int currentHP, gold;
    public int xp;

    private void Start()
    {
        for(int i = 0; i < Levels.Length; i += 1)
        {
            Levels[i].levelID = i;
        }

        StartCoroutine(CoStart());
    }

    private IEnumerator CoStart()
    {
        yield return null;
        MaxOutHP();
    }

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
    public Level GetCurrentLevel() // Level
    {
        foreach(Level thisLevel in Levels)
        {
            try
            {
                if(xp >= Levels[thisLevel.levelID].xpRequired && xp < Levels[thisLevel.levelID + 1].xpRequired) return thisLevel;
            }
            catch
            {
                return GetMaxLevel();
            }
        }

        return null;
    }

    public int GetBaseDamage() // Damage
    {
        return GetCurrentLevel().baseDamage;
    }

    public int GetDamage()
    {
        return GetBaseDamage() + Global.inventory.currentWeapon.damage;
    }

    public float GetAttackRange()
    {
        return Global.inventory.currentWeapon.attackRange;
    }

    public float GetRunSpeed()
    {
        return defaultRunSpeed + Global.inventory.currentBoots.bonusRunSpeed;
    }

    public float GetShakeIntensity()
    {
        return Global.inventory.currentWeapon.shakeIntensity;
    }

    public float GetShakeDuration()
    {
        return Global.inventory.currentWeapon.shakeTime;
    }

    public GameObject GetHitParticle()
    {
        return Global.inventory.currentWeapon.hitParticle;
    }

    public bool GetCanDoubleJump()
    {
        return Global.inventory.currentBoots.canDoubleJump;
    }

    public int GetMaxHP()
    {
        return GetCurrentLevel().baseHP;
    }

    public int GetDefense()
    {
        return Global.inventory.currentArmor.defense;
    }

    public void MaxOutHP()
    {
        currentHP = GetMaxHP();
    }

    public void AddXP(int xpToAdd)
    {
        xp += xpToAdd;

        if(xp > GetMaxLevel().xpRequired) xp = GetMaxLevel().xpRequired;
    }

    public Level GetMaxLevel()
    {
        return Levels[Levels.Length - 1];
    }
}
