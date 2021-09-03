using UnityEngine;
using System;
using TMPro;

public class SaveMenu : MonoBehaviour
{
    [SerializeField] private TextMeshPro optionText1;
    [SerializeField] private TextMeshPro optionText2;
    [HideInInspector] public int optionInt;
    [HideInInspector] public bool saved;
    [SerializeField] private TextMeshPro place;
    [SerializeField] private TextMeshPro time;
    [SerializeField] private TextMeshPro gold;
    [SerializeField] private TextMeshPro level;
    [SerializeField] private TextMeshPro xp;
    [SerializeField] private TextMeshPro weapon;
    [SerializeField] private TextMeshPro armor;
    [SerializeField] private TextMeshPro boots;
    [SerializeField] private TextMeshPro[] itemTexts;

    private void OnEnable()
    {
        InputManager.OnControllerLeft += ControllerLeft;
        InputManager.OnControllerRight += ControllerRight;

        Global.gameState = GameState.SaveMenu;
        Global.audioManager.Play("confirm");
    }

    private void OnDisable()
    {
        InputManager.OnControllerLeft -= ControllerLeft;
        InputManager.OnControllerRight -= ControllerRight;

        Global.gameState = GameState.Overworld;
    }

    private void ControllerLeft(object sender, EventArgs e)
    {
        ChangeOption();
    }

    private void ControllerRight(object sender, EventArgs e)
    {
        ChangeOption();
    }

    private void Update() 
    {
        RefreshInput();
        RefreshUI();
    }

    private void RefreshInput()
    {
        if(Global.inputManager.GetKeyDown("Left")) ChangeOption();

        if(Global.inputManager.GetKeyDown("Right")) ChangeOption();

        if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact"))
        {
            Global.audioManager.Play("confirm");

            if(optionInt == 0)
            {
                Global.saveSystem.Save();
                saved = true;
                optionInt = 1;
            }
            else if(optionInt == 1)
            {
                Global.saveMenuBox.SetActive(false);
            }
        }
    }

    private void ChangeOption()
    {
        if(saved == true) return;

        if(optionInt == 0) optionInt = 1;
        else if(optionInt == 1) optionInt = 0;
        
        Global.audioManager.Play("switch");
    }

    private void RefreshUI()
    {
        if(saved == false)
        {
            if(optionInt == 0)
            {
                optionText1.color = Color.yellow;
                optionText1.font = Global.hpYellow;
                optionText2.color = Color.white;
                optionText2.font = Global.hpWhite;
            }
            else if(optionInt == 1)
            {
                optionText1.color = Color.white;
                optionText1.font = Global.hpWhite;
                optionText2.color = Color.yellow;
                optionText2.font = Global.hpYellow;
            }
        }
        else if(saved == true)
        {
            optionText1.color = Global.darkGrey;
            optionText1.font = Global.hp;
            optionText2.color = Color.yellow;
            optionText2.font = Global.hpYellow;
        }

        UpdateTexts();
    }

    public void UpdateTexts()
    {
        if(saved == false)
        {
            place.SetText(Global.GetSpacing() + "Place: ");
            time.SetText(Global.GetSpacing() + "Time: ");
            gold.SetText(Global.GetSpacing() + "Gold: " + PlayerPrefs.GetInt("PlayerGoldSave").ToString());
            level.SetText(Global.GetSpacing() + "Level: " + Global.statsManager.GetXPToLevel(PlayerPrefs.GetInt("PlayerXPSave")).levelID.ToString());
            xp.SetText(Global.GetSpacing() + "XP: " + PlayerPrefs.GetInt("PlayerXPSave").ToString());

            if(Global.inventory.GetItem(PlayerPrefs.GetInt("WeaponIDSave")).itemID == 0)
            {
                weapon.color = Global.darkGrey;
                weapon.SetText(Global.GetSpacing() + "<color=white><font=hpwhite>Weapon: </color><font=hp>Empty");
            }
            else if(Global.inventory.GetItem(PlayerPrefs.GetInt("WeaponIDSave")).itemID != 0)
            {
                weapon.color = Color.white;
                weapon.SetText(Global.GetSpacing() + "<color=white><font=hpwhite>Weapon: " + Global.inventory.GetItem(PlayerPrefs.GetInt("WeaponIDSave")).itemName);
            }

            if(Global.inventory.GetItem(PlayerPrefs.GetInt("ArmorIDSave")).itemID == 0)
            {
                armor.color = Global.darkGrey;
                armor.SetText(Global.GetSpacing() + "<color=white><font=hpwhite>Armor: </color><font=hp>Empty");
            }
            else if(Global.inventory.GetItem(PlayerPrefs.GetInt("ArmorIDSave")).itemID != 0)
            {
                armor.color = Color.white;
                armor.SetText(Global.GetSpacing() + "<color=white><font=hpwhite>Armor: " + Global.inventory.GetItem(PlayerPrefs.GetInt("ArmorIDSave")).itemName);
            }

            if(Global.inventory.GetItem(PlayerPrefs.GetInt("BootsIDSave")).itemID == 0)
            {
                boots.color = Global.darkGrey;
                boots.SetText(Global.GetSpacing() + "<color=white><font=hpwhite>Boots: </color><font=hp>Empty");
            }
            else if(Global.inventory.GetItem(PlayerPrefs.GetInt("BootsIDSave")).itemID != 0)
            {
                boots.color = Color.white;
                boots.SetText(Global.GetSpacing() + "<color=white><font=hpwhite>Boots: " + Global.inventory.GetItem(PlayerPrefs.GetInt("BootsIDSave")).itemName);
            }

            for(int i = 0; i < itemTexts.Length; i += 1)
            {
                if(Global.inventory.GetItem(PlayerPrefs.GetInt("ItemIDSave" + i.ToString())).itemID == 0)
                {
                    itemTexts[i].color = Global.darkGrey;
                    itemTexts[i].SetText("<cspace=0.20><color=white><font=hpwhite>Item " + i.ToString() + ": </color><font=hp>Empty");
                }
                else if(Global.inventory.GetItem(PlayerPrefs.GetInt("ItemIDSave" + i.ToString())).itemID != 0)
                {
                    itemTexts[i].color = Color.white;
                    itemTexts[i].SetText("<cspace=0.20><color=white><font=hpwhite>Item " + i.ToString() + ": " + Global.inventory.GetItem(PlayerPrefs.GetInt("ItemIDSave" + i.ToString())).itemName);
                }
            }
        }
        else if(saved == true)
        {
            place.SetText(Global.GetSpacing() + "Place: <color=yellow><font=hpyellow>");
            time.SetText(Global.GetSpacing() + "Time: <color=yellow><font=hpyellow>");
            gold.SetText(Global.GetSpacing() + "Gold: <color=yellow><font=hpyellow>" + Global.statsManager.gold);
            level.SetText(Global.GetSpacing() + "Level: <color=yellow><font=hpyellow>" + Global.statsManager.GetCurrentLevel().levelID);
            xp.SetText(Global.GetSpacing() + "XP: <color=yellow><font=hpyellow>" + Global.statsManager.xp);

            if(Global.inventory.currentWeapon.itemID == 0)
            {
                weapon.color = Global.darkGrey;
                weapon.SetText(Global.GetSpacing() + "<color=white><font=hpwhite>Weapon: </color><font=hp>" + Global.inventory.currentWeapon.itemName);
            }
            else if(Global.inventory.currentWeapon.itemID != 0)
            {
                weapon.color = Color.white;
                weapon.SetText(Global.GetSpacing() + "<color=white><font=hpwhite>Weapon: <color=yellow><font=hpyellow>" + Global.inventory.currentWeapon.itemName);
            }

            if(Global.inventory.currentArmor.itemID == 0)
            {
                armor.color = Global.darkGrey;
                armor.SetText(Global.GetSpacing() + "<color=white><font=hpwhite>Armor: </color><font=hp>" + Global.inventory.currentArmor.itemName);
            }
            else if(Global.inventory.currentArmor.itemID != 0)
            {
                armor.color = Color.white;
                armor.SetText(Global.GetSpacing() + "<color=white><font=hpwhite>Armor: <color=yellow><font=hpyellow>" + Global.inventory.currentArmor.itemName);
            }

            if(Global.inventory.currentBoots.itemID == 0)
            {
                boots.color = Global.darkGrey;
                boots.SetText(Global.GetSpacing() + "<color=white><font=hpwhite>Boots: </color><font=hp>" + Global.inventory.currentBoots.itemName);
            }
            else if(Global.inventory.currentBoots.itemID != 0)
            {
                boots.color = Color.white;
                boots.SetText(Global.GetSpacing() + "<color=white><font=hpwhite>Boots: <color=yellow><font=hpyellow>" + Global.inventory.currentBoots.itemName);
            }

            for(int i = 0; i < itemTexts.Length; i += 1)
            {
                if(Global.inventory.GetCurrentItem(i).itemID == 0)
                {
                    itemTexts[i].color = Global.darkGrey;
                    itemTexts[i].SetText("<cspace=0.20><color=white><font=hpwhite>Item <color=yellow><font=hpyellow>" + i.ToString() + "<color=white><font=hpwhite>: </color></color></color><font=hp>" + Global.inventory.GetCurrentItem(i).itemName);
                }
                else if(Global.inventory.GetCurrentItem(i).itemID != 0)
                {
                    itemTexts[i].color = Color.white;
                    itemTexts[i].SetText("<cspace=0.20><color=white><font=hpwhite>Item <color=yellow><font=hpyellow>" + i.ToString() + "<color=white><font=hpwhite>: <color=yellow><font=hpyellow>" + Global.inventory.GetCurrentItem(i).itemName);
                }
            }
        }
    }
}