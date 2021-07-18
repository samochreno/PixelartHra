using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemType
{
    Empty,
    Weapon,
    Armor,
    Boots,
    Consumable
}

[CreateAssetMenu(fileName = "NewItem", menuName = "ScriptableObjects/Item")]
public class Item : ScriptableObject
{
    public ItemType itemType;

    public int itemID;
    public string itemName = "Item name";
    public string description = "Item description";

    // Empty

    // Weapon
        public int damage;
        public float attackRange;
        public GameObject hitParticle;
        public float shakeIntensity;
        public float shakeTime;
        public float hitFlashDuration;

    // Armor
        public int defense;
        public bool canDash;

    // Boots
        public float bonusRunSpeed;
        public bool canDoubleJump;

    // Consumable
        public int hpHeal;
}
