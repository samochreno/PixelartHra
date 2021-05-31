using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Febucci.UI;

public class Inventory : MonoBehaviour
{
    #region Variables
    [SerializeField] GameObject box, statsBox, inventoryBox, quitGameBox, controlsBox, usingItemObject, infoBox;
    [SerializeField] Item emptyItem;
    [System.Serializable]
    public class PlaceAndItem
    {
        public Item item;
        public int placeInList;
    }
    public Item currentWeapon, currentArmor, currentBoots;
    public Item[] globalItems;
    public PlaceAndItem[] currentItems;
    int addItemInt;
    int emptySlotCounter;
    public int currentEmptySlots()
    {
        emptySlotCounter = 0;
        foreach(PlaceAndItem thisItem in currentItems) if(thisItem.item.itemID == 0) emptySlotCounter += 1;
        return emptySlotCounter;
    }
    [System.Serializable]
    public class UIItem
    {
        public Item item;
        public int ID;
        public int itemLeft, itemRight, itemUp, itemDown;
        public TMPro.TextMeshPro text;
    }
    public UIItem defaultUIItem;
    UIItem currentUIItem;
    public UIItem[] uiItems;
    bool isAxisXInUse, isAxisYInUse, isAxisXInUseController, isAxisYInUseController, isAxisXInUseController2, isAxisYInUseController2;
    [SerializeField] TMPro.TMP_FontAsset hpYellow, hpWhite, hp;
    bool isInBox, isInStatsBox, isInInventoryBox, isInQuitGameBox, isInControlsBox;
    [System.Serializable]
    public class BoxButton
    {
        public string buttonName;
        public string buttonUp, buttonDown;
        public TMPro.TextMeshPro text;
    }
    public BoxButton defaultBoxButton;
    BoxButton currentBoxButton;
    public BoxButton[] boxButtons;
    public int quitChoiceInt;
    [SerializeField] TMPro.TextMeshPro quitChoice1, quitChoice2;
    bool isInUsingItem;
    [SerializeField] TMPro.TextMeshPro usingItem1, usingItem2, usingItem3;
    int usingItemInt;
    bool isInInfoBox;
    bool infoIsTyping;
    [SerializeField] TextAnimator infoAnimator;
    [SerializeField] TextAnimatorPlayer infoAnimatorPlayer;
    [SerializeField] TMPro.TextMeshPro infoText;
    bool droppedItem;
    [SerializeField] TMPro.TextMeshPro weaponText, damageText, armorText, healthText, bootsText, runspeedText, levelText, xpText;

    void Awake()
    {
        infoAnimator.textSpacing = Global.defaultTextSpacing;
        infoBox.SetActive(false);
        usingItemObject.SetActive(false);
        box.SetActive(false);
        statsBox.SetActive(false);
        inventoryBox.SetActive(false);
        quitGameBox.SetActive(false);
        defaultUIItem.item = currentItems[0].item;
    }

    void Update()
    {
        UpdateUI();
    }
    #endregion
    
    #region Core code
    public void CallAddItem() // Debug funkcia
    {
        AddItem(2, 3);
    }

    public void AddItem(int inputItemID, int inputItemCount)
    {
        if(currentEmptySlots() >= inputItemCount)
        {
            foreach(PlaceAndItem thisItem in currentItems)
            {
                if(thisItem.item.itemID == 0 && addItemInt < inputItemCount)
                {
                    foreach(Item thisGlobalItem in globalItems)
                    {
                        if(thisGlobalItem.itemID == inputItemID)
                        {
                            thisItem.item = thisGlobalItem;
                        }
                    }
                    addItemInt = addItemInt + 1;
                }
            }
            addItemInt = 0;
            RefreshInventory();
        }
        else
        {
            Debug.LogError("Not enough inventory space");
        }
    }
    #endregion
    
    #region Saving
    public void Save()
    {
        foreach(PlaceAndItem thisItem in currentItems)
        {
            PlayerPrefs.SetInt("ItemIDSave" + thisItem.placeInList.ToString(), thisItem.item.itemID);
        }

        PlayerPrefs.SetInt("WeaponIDSave", currentWeapon.itemID);
        PlayerPrefs.SetInt("ArmorIDSave", currentArmor.itemID);
        PlayerPrefs.SetInt("BootsIDSave", currentBoots.itemID);
    }

    public void Load()
    {
        foreach(PlaceAndItem thisItem in currentItems)
        {
            foreach(Item thisGlobalItem in globalItems)
            {
                if(thisGlobalItem.itemID == PlayerPrefs.GetInt("ItemIDSave" + thisItem.placeInList.ToString()))
                {
                    thisItem.item = thisGlobalItem;
                }
            }
        }

        foreach(Item thisGlobalItem in globalItems) if(thisGlobalItem.itemID == PlayerPrefs.GetInt("WeaponIDSave")) currentWeapon = thisGlobalItem;
        foreach(Item thisGlobalItem in globalItems) if(thisGlobalItem.itemID == PlayerPrefs.GetInt("ArmorIDSave")) currentArmor = thisGlobalItem;
        foreach(Item thisGlobalItem in globalItems) if(thisGlobalItem.itemID == PlayerPrefs.GetInt("BootsIDSave")) currentBoots = thisGlobalItem;
    }

    public void Reset()
    {
        foreach(PlaceAndItem thisItem in currentItems) PlayerPrefs.SetInt("ItemIDSave" + thisItem.placeInList.ToString(), 0);

        PlayerPrefs.SetInt("WeaponIDSave", 0);
        PlayerPrefs.SetInt("ArmorIDSave", 0);
        PlayerPrefs.SetInt("BootsIDSave", 0);
    }
    #endregion

    #region UI
    void UpdateUI()
    {
        if(Input.GetButtonDown("Inventory")) ToggleTab();

        #region PC Input
        if(Input.GetAxisRaw("Horizontal") > 0)
        {
            if(isAxisXInUse == false)
            {
                Right();
                isAxisXInUse = true;
            }
        }
        if(Input.GetAxisRaw("Horizontal") < 0)
        {
            if(isAxisXInUse == false)
            {
                Left();
                isAxisXInUse = true;
            }
        }
        if(Input.GetAxisRaw("Horizontal") == 0)
        {
            isAxisXInUse = false;
        }

        if(Input.GetAxisRaw("Vertical") > 0)
        {
            if(isAxisYInUse == false)
            {
                Up();
                isAxisYInUse = true;
            }
        }
        if(Input.GetAxisRaw("Vertical") < 0)
        {
            if(isAxisYInUse == false)
            {
                Down();
                isAxisYInUse = true;
            }
        }
        if(Input.GetAxisRaw("Vertical") == 0)
        {
            isAxisYInUse = false;
        }
        #endregion

        #region Controller Input
        if(Input.GetAxisRaw("DpadX") > 0)
        {
            if(isAxisXInUseController2 == false)
            {
                Right();
                isAxisXInUseController2 = true;
            }
        }
        if(Input.GetAxisRaw("DpadX") < 0)
        {
            if(isAxisXInUseController2 == false)
            {
                Left();
                isAxisXInUseController2 = true;
            }
        }
        if(Input.GetAxisRaw("DpadX") == 0)
        {
            isAxisXInUseController2 = false;
        }

        if(Input.GetAxisRaw("DpadY") > 0)
        {
            if(isAxisYInUseController2 == false)
            {
                Up();
                isAxisYInUseController2 = true;
            }
        }
        if(Input.GetAxisRaw("DpadY") < 0)
        {
            if(isAxisYInUseController2 == false)
            {
                Down();
                isAxisYInUseController2 = true;
            }
        }
        if(Input.GetAxisRaw("DpadY") == 0)
        {
            isAxisYInUseController2 = false;
        }
        #endregion

        if(Global.isInTab == true)
        {
            ColorLetters();
        
            if(Input.GetButtonDown("Interact"))
            {
                if(isInBox == true)
                {
                    if(currentBoxButton.buttonName == "Items")
                    {
                        OpenInventory();
                        Global.audioManager.Play("confirm");
                    }
                    else if(currentBoxButton.buttonName == "Stats")
                    {
                        OpenStats();
                        Global.audioManager.Play("confirm");
                    }
                    else if(currentBoxButton.buttonName == "Controls")
                    {
                        OpenControls();
                        Global.audioManager.Play("confirm");
                    }
                    else if(currentBoxButton.buttonName == "Quit app")
                    {
                        OpenQuitGame();
                        Global.audioManager.Play("confirm");
                    }
                }
                else if(isInQuitGameBox == true)
                {
                    if(quitChoiceInt == 1)
                    {
                        Application.Quit();
                        Global.audioManager.Play("confirm");
                        print("App was quit.");
                    }
                    else
                    {
                        Global.audioManager.Play("confirm");
                        BackToBox();
                    }
                }
                else if(isInStatsBox == true)
                {
                    Global.audioManager.Play("confirm");
                    BackToBox();
                }
                else if(isInControlsBox == true)
                {
                    Global.audioManager.Play("confirm");
                    BackToBox();
                }
                else if(isInInventoryBox == true)
                {
                    if(currentUIItem.item.itemID != 0 && isInUsingItem == false)
                    {
                        Global.audioManager.Play("confirm");
                        OpenUsingItem();
                    }
                    else if(isInUsingItem == true && isInInfoBox == false)
                    {
                        Global.audioManager.Play("confirm");

                        if(usingItemInt == 1)
                        {
                            OpenInfoBox();
                        }
                        else if(usingItemInt == 2)
                        {
                            UseItem(currentUIItem.ID);
                        }
                        else if(usingItemInt == 3)
                        {
                            DropItem(currentUIItem.ID);
                        }
                    }
                    else if(isInUsingItem == true && isInInfoBox == true && infoIsTyping == false)
                    {
                        infoText.ClearMesh(true);
                        infoBox.SetActive(false);
                        isInInfoBox = false;
                        Global.audioManager.Play("confirm");

                        if(droppedItem == true)
                        {
                            droppedItem = false;
                            isInUsingItem = false;
                            usingItemObject.SetActive(false);
                            Global.audioManager.Play("confirm");
                        }
                    }
                    else if(isInUsingItem == true && isInInfoBox == true && infoIsTyping == true)
                    {
                        infoAnimatorPlayer.SkipTypewriter();
                        infoIsTyping = false;
                    }
                }
            }

            if(Input.GetButtonDown("Cancel"))
            {
                if(isInInventoryBox == true && isInUsingItem == false && isInInfoBox == false || isInStatsBox == true || isInQuitGameBox == true || isInControlsBox == true)
                {
                    BackToBox();
                    Global.audioManager.Play("confirm");
                }
                else if(isInBox == true)
                {
                    TabOff();
                }
                else if(isInUsingItem == true && isInInfoBox == false)
                {
                    isInUsingItem = false;
                    usingItemObject.SetActive(false);
                    Global.audioManager.Play("confirm");
                }
                else if(isInUsingItem == true && isInInfoBox == true && infoIsTyping == false)
                {
                    infoText.ClearMesh(true);
                    infoBox.SetActive(false);
                    isInInfoBox = false;
                    Global.audioManager.Play("confirm");

                    if(droppedItem == true)
                    {
                        droppedItem = false;
                        isInUsingItem = false;
                        usingItemObject.SetActive(false);
                        Global.audioManager.Play("confirm");
                    }
                }
                else if(isInUsingItem == true && isInInfoBox == true && infoIsTyping == true)
                {
                    infoAnimatorPlayer.SkipTypewriter();
                    infoIsTyping = false;
                }
            }
        }
    }

    void ColorLetters()
    {
        if(isInInventoryBox == true)
        {
            if(isInUsingItem == false)
            {
                foreach(UIItem thisItem in uiItems)
                {
                    if(thisItem.item.itemID != 0)
                    {
                        if(currentUIItem.ID == thisItem.ID)
                        {
                            thisItem.text.color = Color.yellow;
                            thisItem.text.font = hpYellow;
                        }
                        else if(currentUIItem.ID != thisItem.ID)
                        {
                            thisItem.text.color = Color.white;
                            thisItem.text.font = hpWhite;
                        }
                    }
                    else if(thisItem.item.itemID == 0)
                    {
                        if(currentUIItem.ID == thisItem.ID)
                        {
                            thisItem.text.color = Color.yellow;
                            thisItem.text.font = hp;
                        }
                        else if(currentUIItem.ID != thisItem.ID)
                        {
                            thisItem.text.color = new Color32(168, 168, 168, 255);
                            thisItem.text.font = hp;
                        }
                    }
                }
            }
            else if(isInUsingItem == true && isInInfoBox == false)
            {
                if(usingItemInt == 1)
                {
                    usingItem1.color = Color.yellow;
                    usingItem1.font = hpYellow;

                    usingItem2.color = Color.white;
                    usingItem2.font = hpWhite;
                    
                    usingItem3.color = Color.white;
                    usingItem3.font = hpWhite;
                }
                else if(usingItemInt == 2)
                {
                    usingItem1.color = Color.white;
                    usingItem1.font = hpWhite;

                    usingItem2.color = Color.yellow;
                    usingItem2.font = hpYellow;
                    
                    usingItem3.color = Color.white;
                    usingItem3.font = hpWhite;
                }
                else if(usingItemInt == 3)
                {
                    usingItem1.color = Color.white;
                    usingItem1.font = hpWhite;

                    usingItem2.color = Color.white;
                    usingItem2.font = hpWhite;
                    
                    usingItem3.color = Color.yellow;
                    usingItem3.font = hpYellow;
                }

                foreach(UIItem thisItem in uiItems)
                {
                    if(currentUIItem.ID == thisItem.ID)
                    {
                        thisItem.text.color = Color.yellow;
                        thisItem.text.font = hp;
                    }
                }
            }
            else if(isInUsingItem == true && isInInfoBox == true)
            {
                usingItem1.color = Color.white;
                usingItem1.font = hpWhite;

                usingItem2.color = Color.white;
                usingItem2.font = hpWhite;
                    
                usingItem3.color = Color.white;
                usingItem3.font = hpWhite;

                foreach(UIItem thisItem in uiItems)
                {
                    if(currentUIItem.ID == thisItem.ID)
                    {
                        thisItem.text.color = Color.yellow;
                        thisItem.text.font = hp;
                    }
                }
            }

            foreach(BoxButton thisButton in boxButtons)
            {
                thisButton.text.color = Color.white;
                thisButton.text.font = hpWhite;
            }

        }

        if(isInBox == true)
        {
            foreach(BoxButton thisButton in boxButtons)
            {
                if(currentBoxButton.buttonName == thisButton.buttonName)
                {
                    thisButton.text.color = Color.yellow;
                    thisButton.text.font = hpYellow;
                }
                else if(currentBoxButton.buttonName != thisButton.buttonName)
                {
                    thisButton.text.color = Color.white;
                    thisButton.text.font = hpWhite;
                }
            }
        }
        
        if(isInStatsBox == true)
        {
            foreach(BoxButton thisButton in boxButtons)
            {
                thisButton.text.color = Color.white;
                thisButton.text.font = hpWhite;
            }
        }

        if(isInControlsBox == true)
        {
            foreach(BoxButton thisButton in boxButtons)
            {
                thisButton.text.color = Color.white;
                thisButton.text.font = hpWhite;
            }
        }

        if(isInQuitGameBox == true)
        {
            if(quitChoiceInt == 1)
            {
                quitChoice1.color = Color.yellow;
                quitChoice1.font = hpYellow;

                quitChoice2.color = Color.white;
                quitChoice2.font = hpWhite;
            }
            else
            {
                quitChoice1.color = Color.white;
                quitChoice1.font = hpWhite;

                quitChoice2.color = Color.yellow;
                quitChoice2.font = hpYellow;
            }

            foreach(BoxButton thisButton in boxButtons)
            {
                thisButton.text.color = Color.white;
                thisButton.text.font = hpWhite;
            }
        }
    }

    void ToggleTab()
    {
        if(Global.isInCutscene == false && Global.isInFight == false && Global.isInTransition == false && Global.isInDialogue == false && Global.isInKeyboardRoom == false)
        {
            if(Global.isInTab == false) // Open tab
            {
                TabOn();
            }
            else if(Global.isInTab == true) // Close tab
            {
                TabOff();
            }
        }
    }

    void TabOn()
    {
        Global.audioManager.Play("confirm");
        Global.isInTab = true;
        Global.playerController.StopMovement();
        RefreshInventory();
        currentBoxButton = defaultBoxButton;

        box.SetActive(true);
        isInBox = true;
    }

    void TabOff()
    {
        Global.audioManager.Play("confirm");
        Global.isInTab = false;
        Global.playerController.StartMovement();

        box.SetActive(false);
        isInBox = false;
        statsBox.SetActive(false);
        isInStatsBox = false;
        inventoryBox.SetActive(false);
        isInInventoryBox = false;
        quitGameBox.SetActive(false);
        isInQuitGameBox = false;
        controlsBox.SetActive(false);
        isInControlsBox = false;
        usingItemObject.SetActive(false);
        isInUsingItem = false;
        infoText.ClearMesh(true);
        infoBox.SetActive(false);
        isInInfoBox = false;
    }

    public void PlayDefaultLetterSound()
    {
        Global.audioManager.Play(Global.defaultLetterSound);
    }

    void RefreshInventory()
    {
        foreach(PlaceAndItem thisItem in currentItems)
        {
            uiItems[thisItem.placeInList].text.text = "<cspace=" + Global.defaultTextSpacing + ">" + currentItems[thisItem.placeInList].item.itemName;
            uiItems[thisItem.placeInList].item = thisItem.item;
        }
    }

    void OpenInventory()
    {
        isInBox = false;
        isInInventoryBox = true;
        currentUIItem = defaultUIItem;
        inventoryBox.SetActive(true);

        defaultUIItem.item = currentItems[0].item;
    }

    void OpenQuitGame()
    {
        isInBox = false;
        isInQuitGameBox = true;
        quitGameBox.SetActive(true);
        quitChoiceInt = 1;
    }

    void OpenControls()
    {
        isInBox = false;
        isInControlsBox = true;
        controlsBox.SetActive(true);
    }

    void OpenStats()
    {
        isInBox = false;
        isInStatsBox = true;
        statsBox.SetActive(true);
        // weaponText, damageText, armorText, defenseText, bootsText, runspeedText;
        weaponText.text = "<color=yellow><cspace=" + Global.defaultTextSpacing + ">" + currentWeapon.itemName;
        damageText.text = "<color=yellow><cspace=" + Global.defaultTextSpacing + ">" + Global.statsManager.baseDamage().ToString() + "(+" + currentWeapon.damage.ToString() + ")";
        armorText.text = "<color=yellow><cspace=" + Global.defaultTextSpacing + ">" + currentArmor.itemName;
        healthText.text = "<color=yellow><cspace=" + Global.defaultTextSpacing + ">" + Global.statsManager.currentHP + "/" + Global.statsManager.maxHP();
        bootsText.text = "<color=yellow><cspace=" + Global.defaultTextSpacing + ">" + currentBoots.itemName;
        runspeedText.text = "<color=yellow><cspace=" + Global.defaultTextSpacing + ">" + Global.statsManager.defaultRunSpeed.ToString() + "(+" + currentBoots.bonusRunSpeed.ToString() + ")";
        levelText.text = "<color=yellow><cspace=" + Global.defaultTextSpacing + ">" + Global.statsManager.level().ToString();
        xpText.text = "<color=yellow><cspace=" + Global.defaultTextSpacing + ">" + Global.statsManager.xp.ToString() + "/" + Global.statsManager.nextLevel();
    }

    void OpenUsingItem()
    {
        usingItemObject.SetActive(true);
        isInUsingItem = true;
        usingItemInt = 1;
    }

    void OpenInfoBox()
    {
        isInInfoBox = true;
        infoBox.SetActive(true);
        infoText.text = currentUIItem.item.description;
    }

    void DropItem(int placeInInventoryInput)
    {
        isInInfoBox = true;
        infoBox.SetActive(true);
        infoText.text = "You dropped " + currentItems[placeInInventoryInput].item.itemName + ".";
        currentItems[placeInInventoryInput].item = emptyItem;
        RefreshInventory();
        droppedItem = true;
    }

    Item storageItem;

    void UseItem(int placeInInventoryInput)
    {
        if(currentUIItem.item.isArmor == true)
        {
            if(currentArmor.itemID == 0) droppedItem = true;
            infoText.text = "You eqiupped " + currentItems[placeInInventoryInput].item.itemName + ".";
            storageItem = currentArmor;
            currentArmor = currentItems[placeInInventoryInput].item;
            currentItems[placeInInventoryInput].item = storageItem;
            if(Global.statsManager.currentHP > Global.statsManager.maxHP()) Global.statsManager.currentHP = Global.statsManager.maxHP();
        }
        else if(currentUIItem.item.isBoots)
        {
            if(currentBoots.itemID == 0) droppedItem = true;
            infoText.text = "You eqiupped " + currentItems[placeInInventoryInput].item.itemName + ".";
            storageItem = currentBoots;
            currentBoots = currentItems[placeInInventoryInput].item;
            currentItems[placeInInventoryInput].item = storageItem;
        }
        else if(currentUIItem.item.isWeapon == true)
        {
            if(currentWeapon.itemID == 0) droppedItem = true;
            infoText.text = "You eqiupped " + currentItems[placeInInventoryInput].item.itemName + ".";
            storageItem = currentWeapon;
            currentWeapon = currentItems[placeInInventoryInput].item;
            currentItems[placeInInventoryInput].item = storageItem;
        }
        else if(currentUIItem.item.isConsumable == true)
        {
            droppedItem = true;
            infoText.text = "You consumed " + currentItems[placeInInventoryInput].item.itemName + ".";
            if(Global.statsManager.currentHP + currentItems[placeInInventoryInput].item.hpHeal < Global.statsManager.maxHP())
            Global.statsManager.currentHP = Global.statsManager.currentHP + currentItems[placeInInventoryInput].item.hpHeal;
            else Global.statsManager.MaxOutHP();
            currentItems[placeInInventoryInput].item = emptyItem;
        }

        isInInfoBox = true;
        infoBox.SetActive(true);
        RefreshInventory();
    }

    void BackToBox()
    {
        isInBox = true;
        isInInventoryBox = false;
        isInStatsBox = false;
        isInQuitGameBox = false;
        isInControlsBox = false;
        isInUsingItem = false;
        isInInfoBox = false;
        inventoryBox.SetActive(false);
        statsBox.SetActive(false);
        quitGameBox.SetActive(false);
        controlsBox.SetActive(false);
        usingItemObject.SetActive(false);
        infoText.ClearMesh(true);
        infoBox.SetActive(false);
    }

    public void InfoTypingTrue()
    {
        infoIsTyping = true;
    }

    public void InfoTypingFalse()
    {
        infoIsTyping = false;
    }

    void Left()
    {
        if(Global.isInTab == false) return;

        if(isInInventoryBox == true && isInUsingItem == false)
        {
            Global.audioManager.Play("switch");
            foreach(UIItem thisItem in uiItems)
            {
                if(thisItem.ID == currentUIItem.itemLeft)
                {
                    currentUIItem = thisItem;
                    break;
                }
            }
        }
        
        if(isInQuitGameBox == true)
        {
            if(quitChoiceInt == 1)
            {
                Global.audioManager.Play("switch");
                quitChoiceInt = 2;
            }
            else
            {
                Global.audioManager.Play("switch");
                quitChoiceInt = 1;
            }
        }

        if(isInUsingItem == true && isInInfoBox == false)
        {
            if(usingItemInt == 1)
            {
                Global.audioManager.Play("switch");
                usingItemInt = 3;
            }
            else if(usingItemInt == 2)
            {
                Global.audioManager.Play("switch");
                usingItemInt = 1;
            }
            else if(usingItemInt == 3)
            {
                Global.audioManager.Play("switch");
                usingItemInt = 2;
            }
        }
    }

    void Right()
    {
        if(Global.isInTab == false) return;

        if(isInInventoryBox == true && isInUsingItem == false)
        {
            Global.audioManager.Play("switch");
            foreach(UIItem thisItem in uiItems)
            {
                if(thisItem.ID == currentUIItem.itemRight)
                {
                    currentUIItem = thisItem;
                    break;
                }
            }
        }

        if(isInQuitGameBox == true)
        {
            if(quitChoiceInt == 1)
            {
                Global.audioManager.Play("switch");
                quitChoiceInt = 2;
            }
            else
            {
                Global.audioManager.Play("switch");
                quitChoiceInt = 1;
            }
        }

        if(isInUsingItem == true && isInInfoBox == false)
        {
            if(usingItemInt == 1)
            {
                Global.audioManager.Play("switch");
                usingItemInt = 2;
            }
            else if(usingItemInt == 2)
            {
                Global.audioManager.Play("switch");
                usingItemInt = 3;
            }
            else if(usingItemInt == 3)
            {
                Global.audioManager.Play("switch");
                usingItemInt = 1;
            }
        }
    }

    void Up()
    {
        if(Global.isInTab == false) return;

        if(isInInventoryBox == true && isInUsingItem == false)
        {
            Global.audioManager.Play("switch");
            foreach(UIItem thisItem in uiItems)
            {
                if(thisItem.ID == currentUIItem.itemUp)
                {
                    currentUIItem = thisItem;
                    break;
                }
            }
        }

        if(isInBox == true)
        {
            Global.audioManager.Play("switch");
            foreach(BoxButton thisButton in boxButtons)
            {
                if(thisButton.buttonName == currentBoxButton.buttonUp)
                {
                    currentBoxButton = thisButton;
                    break;
                }
            }
        }
    }

    void Down()
    {
        if(Global.isInTab == false) return;

        if(isInInventoryBox == true && isInUsingItem == false)
        {
            Global.audioManager.Play("switch");
            foreach(UIItem thisItem in uiItems)
            {
                if(thisItem.ID == currentUIItem.itemDown)
                {
                    currentUIItem = thisItem;
                    break;
                }
            }
        }

        if(isInBox == true)
        {
            Global.audioManager.Play("switch");
            foreach(BoxButton thisButton in boxButtons)
            {
                if(thisButton.buttonName == currentBoxButton.buttonDown)
                {
                    currentBoxButton = thisButton;
                    break;
                }
            }
        }
    }
    #endregion
}