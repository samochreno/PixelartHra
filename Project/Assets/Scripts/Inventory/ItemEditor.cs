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

        Item.itemID = EditorGUILayout.IntField(Item.itemID);

        Item.itemName = EditorGUILayout.TextArea(Item.itemName);

        if(Item.isEmpty == false) Item.description = EditorGUILayout.TextArea(Item.description);

        // Empty
        if(Item.isArmor == false && Item.isBoots == false && Item.isWeapon == false && Item.isConsumable == false) Item.isEmpty = GUILayout.Toggle(Item.isEmpty, "Empty Item");

        // Weapon
        if(Item.isArmor == false && Item.isBoots == false && Item.isEmpty == false && Item.isConsumable == false) Item.isWeapon = GUILayout.Toggle(Item.isWeapon, "Weapon Item");
            if(Item.isWeapon)
            {
                Item.damage = EditorGUILayout.IntField("Weapon's damage:", Item.damage);
                Item.attackRange = EditorGUILayout.FloatField("Weapon's attack range:", Item.attackRange);
                Item.hitParticle = (GameObject) EditorGUILayout.ObjectField("Weapon's hit particle", Item.hitParticle, typeof (GameObject), false);
                Item.shakeIntensity = EditorGUILayout.FloatField("Cam shake intensity:", Item.shakeIntensity);
                Item.shakeTime = EditorGUILayout.FloatField("Cam shake duration:", Item.shakeTime);
                Item.hitFlashDuration = EditorGUILayout.FloatField("Weapon's hit flash duration:", Item.hitFlashDuration);
            }

        // Armor
        if(Item.isWeapon == false && Item.isBoots == false && Item.isEmpty == false && Item.isConsumable == false) Item.isArmor = GUILayout.Toggle(Item.isArmor, "Armor Item ");
            if(Item.isArmor)
            {
                Item.armor = EditorGUILayout.IntField("Armor's defense points:", Item.armor);
            }

        // Boots
        if(Item.isWeapon == false && Item.isArmor == false && Item.isEmpty == false && Item.isConsumable == false) Item.isBoots = GUILayout.Toggle(Item.isBoots, "Boots Item ");
            if(Item.isBoots)
            {
                Item.bonusRunSpeed = EditorGUILayout.FloatField("Boots additional run speed", Item.bonusRunSpeed);
                Item.canDoubleJump = EditorGUILayout.Toggle("Can you double jump", Item.canDoubleJump);
            }

        // Consumable
        if(Item.isArmor == false && Item.isBoots == false && Item.isEmpty == false && Item.isWeapon == false) Item.isConsumable = GUILayout.Toggle(Item.isConsumable, "Consumable Item");
            if(Item.isConsumable)
            {
                Item.hpHeal = EditorGUILayout.IntField("Item's HP heal:", Item.hpHeal);
            }

        EditorUtility.SetDirty(target);
    }
}
#endif