using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "ScriptableObjects/Item")]
public class Item : ScriptableObject
{
    public int itemID;
    public string itemName;
    public string description;
    public bool isEmpty;
    public bool isWeapon;
        public int damage;
        public float attackRange;
        public GameObject hitParticle;
        public float shakeIntensity;
        public float shakeTime;
        public float hitFlashDuration;
    public bool isArmor;
        public int armor;
    public bool isBoots;
        public float bonusRunSpeed;
        public bool canDoubleJump;
    public bool isConsumable;
        public int hpHeal;
}
