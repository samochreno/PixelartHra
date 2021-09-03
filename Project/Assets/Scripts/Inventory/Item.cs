public enum ItemType
{
    Weapon,
    Armor,
    Boots,
    Consumable
}

public class Item
{
    public Item(int inputID, ItemType inputType, string inputName, string inputDescription, int inputDamage, float inputRange, int inputParticle, float inputIntensity, float inputShakeTime, int inputDefense, bool inputDash, float inputRunSpeed, bool inputDoubleJump, int inputHeal)
    {
        this.itemID = inputID;
        this.itemType = inputType;
        this.itemName = inputName;
        this.description = inputDescription;
        this.damage = inputDamage;
        this.attackRange = inputRange;
        this.shakeIntensity = inputIntensity;
        this.shakeTime = inputShakeTime;
        this.hitParticle = inputParticle;
        this.defense = inputDefense;
        this.canDash = inputDash;
        this.bonusRunSpeed = inputRunSpeed;
        this.canDoubleJump = inputDoubleJump;
        this.hpHeal = inputHeal;
    }

    public int itemID;
    public ItemType itemType;
    public string itemName;
    public string description;

    public int damage;
    public float attackRange;
    public int hitParticle;
    public float shakeIntensity;
    public float shakeTime;

    public int defense;
    public bool canDash;

    public float bonusRunSpeed;
    public bool canDoubleJump;

    public int hpHeal;
}
