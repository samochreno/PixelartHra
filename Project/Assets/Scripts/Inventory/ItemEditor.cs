#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

[CustomEditor(typeof(Item))]
public class ItemEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var Item = target as Item;

        Item.itemType = (ItemType)EditorGUILayout.EnumPopup("Item type:", Item.itemType);

        Item.itemID = EditorGUILayout.IntField(Item.itemID);

        Item.itemName = EditorGUILayout.TextArea(Item.itemName);

        if(Item.itemType != ItemType.Empty) Item.description = EditorGUILayout.TextArea(Item.description);

        // Weapon
        if(Item.itemType == ItemType.Weapon)
        {
            Item.damage = EditorGUILayout.IntField("Weapon's damage:", Item.damage);
            Item.attackRange = EditorGUILayout.FloatField("Weapon's attack range:", Item.attackRange);
            Item.hitParticle = (GameObject) EditorGUILayout.ObjectField("Weapon's hit particle", Item.hitParticle, typeof (GameObject), false);
            Item.shakeIntensity = EditorGUILayout.FloatField("Cam shake intensity:", Item.shakeIntensity);
            Item.shakeTime = EditorGUILayout.FloatField("Cam shake duration:", Item.shakeTime);
            Item.hitFlashDuration = EditorGUILayout.FloatField("Weapon's hit flash duration:", Item.hitFlashDuration);
        }

        // Armor
        else if(Item.itemType == ItemType.Armor)
        {
            Item.defense = EditorGUILayout.IntSlider(Item.defense, 0, 100);
            Item.canDash = EditorGUILayout.Toggle("Can you dash", Item.canDash);
        }

        // Boots
        else if(Item.itemType == ItemType.Boots)
        {
            Item.bonusRunSpeed = EditorGUILayout.FloatField("Boots additional run speed", Item.bonusRunSpeed);
            Item.canDoubleJump = EditorGUILayout.Toggle("Can you double jump", Item.canDoubleJump);
        }

        // Consumable
        else if(Item.itemType == ItemType.Consumable)
        {
            Item.hpHeal = EditorGUILayout.IntField("Item's HP heal:", Item.hpHeal);
        }

        EditorUtility.SetDirty(target);
    }
}
#endif