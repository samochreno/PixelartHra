using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Febucci.UI;
using System;

public class Inventory : MonoBehaviour
{
    #region Variables
    [SerializeField] private GameObject box, statsBox, inventoryBox, quitGameBox, controlsBox, usingItemObject, infoBox;
    [SerializeField] private Item emptyItem;

    [System.Serializable]
    private class PlaceAndItem
    {
        public Item item;
        public int placeInList;
    }

    public Item currentWeapon, currentArmor, currentBoots;
    public Item[] globalItems;
    [SerializeField] private PlaceAndItem[] currentItems;
    private int addItemInt;
    private int emptySlotCounter;

    public int currentEmptySlots()
    {
        emptySlotCounter = 0;
        foreach(PlaceAndItem thisItem in currentItems) if(thisItem.item.itemID == 0) emptySlotCounter += 1;
        return emptySlotCounter;
    }

    [System.Serializable]
    private class UIItem
    {
        public Item item;
        public int ID;
        public int itemLeft, itemRight, itemUp, itemDown;
        public TMPro.TextMeshPro text;
    }

    [SerializeField] private UIItem defaultUIItem;
    private UIItem currentUIItem;
    [SerializeField] private UIItem[] uiItems;
    private bool isAxisXInUse, isAxisYInUse, isAxisXInUseController, isAxisYInUseController, isAxisXInUseController2, isAxisYInUseController2;
    private bool isInBox, isInStatsBox, isInInventoryBox, isInQuitGameBox, isInControlsBox;

    [System.Serializable]
    private class BoxButton
    {
        public string buttonName;
        public string buttonUp, buttonDown;
        public TMPro.TextMeshPro text;
    }

    [SerializeField] private BoxButton defaultBoxButton;
    private BoxButton currentBoxButton;
    [SerializeField] private BoxButton[] boxButtons;
    public int quitChoiceInt;
    [SerializeField] private TMPro.TextMeshPro quitChoice1, quitChoice2;
    private bool isInUsingItem;
    [SerializeField] private TMPro.TextMeshPro usingItem1, usingItem2, usingItem3;
    private int usingItemInt;
    private bool isInInfoBox;
    private bool infoIsTyping;
    [SerializeField] private TextAnimator infoAnimator;
    [SerializeField] private TextAnimatorPlayer infoAnimatorPlayer;
    [SerializeField] private TMPro.TextMeshPro infoText;
    private bool droppedItem;
    [SerializeField] private TMPro.TextMeshPro weaponText, damageText, armorText, bootsText, runspeedText, defenseText, maxHpText, currentHpText, currentLvText, nextLvText, goldText, xpText;
    
    [System.Serializable]
    private class KeybindButton
    {
        public string keyName;
        public KeyCode keyCode;
        public string keybindLeft, keybindRight, keybindUp, keybindDown;
        public TMPro.TextMeshPro text;
    }

    private KeybindButton currentKeybindButton;
    [SerializeField] private KeybindButton[] keybindButtons;
    [HideInInspector] public bool isBindingButton;
    [SerializeField] private KeyCode[] keyCodes;

    [System.Serializable]
    private class KeybindText
    {
        public int placeInList;
        public TMPro.TextMeshPro text;
    }

    [SerializeField] private KeybindText[] keybindTexts;
    [SerializeField] private HealthBar hpBar, lvBar;

    private void Awake()
    {
        infoAnimator.textSpacing = Global.defaultTextSpacing;
        infoBox.SetActive(false);
        usingItemObject.SetActive(false);
        box.SetActive(false);
        statsBox.SetActive(false);
        inventoryBox.SetActive(false);
        quitGameBox.SetActive(false);
        controlsBox.SetActive(false);
        defaultUIItem.item = currentItems[0].item;
    }

    private void OnEnable()
    {
        InputManager.OnControllerLeft += ControllerLeft;
        InputManager.OnControllerRight += ControllerRight;
        InputManager.OnControllerUp += ControllerUp;
        InputManager.OnControllerDown += ControllerDown;
    }

    private void OnDisable()
    {
        InputManager.OnControllerLeft -= ControllerLeft;
        InputManager.OnControllerRight -= ControllerRight;
        InputManager.OnControllerUp -= ControllerUp;
        InputManager.OnControllerDown -= ControllerDown;
    }
    
    private void ControllerLeft(object sender, EventArgs e)
    {
        Left();
    }

    private void ControllerRight(object sender, EventArgs e)
    {
        Right();
    }

    private void ControllerUp(object sender, EventArgs e)
    {
        Up();
    }

    private void ControllerDown(object sender, EventArgs e)
    {
        Down();
    }

    private void Update()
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
    private void UpdateUI()
    {
        if(Global.inputManager.GetKeyDown("Inventory") && isBindingButton == false) ToggleTab();
        if(Input.GetButtonDown("Inventory") && isBindingButton == false) ToggleTab();

        if(Global.inputManager.GetKeyDown("Left") == true) Left();
        if(Global.inputManager.GetKeyDown("Right") == true) Right();
        if(Global.inputManager.GetKeyDown("Up") == true) Up();
        if(Global.inputManager.GetKeyDown("Down") == true) Down();

        if(Global.gameState == GameState.Inventory)
        {
            ColorLetters();

            if(isBindingButton == true)
            {
                foreach(KeyCode key in keyCodes) 
                if(Input.GetKeyDown(key))
                {
                    Global.audioManager.Play("confirm");

                    if(Global.inputManager.keybindings.Up == key) Global.inputManager.keybindings.Up = currentKeybindButton.keyCode;
                    if(Global.inputManager.keybindings.Down == key) Global.inputManager.keybindings.Down = currentKeybindButton.keyCode;
                    if(Global.inputManager.keybindings.Left == key) Global.inputManager.keybindings.Left = currentKeybindButton.keyCode;
                    if(Global.inputManager.keybindings.Right == key) Global.inputManager.keybindings.Right = currentKeybindButton.keyCode;
                    if(Global.inputManager.keybindings.Interact == key) Global.inputManager.keybindings.Interact = currentKeybindButton.keyCode;
                    if(Global.inputManager.keybindings.Cancel == key) Global.inputManager.keybindings.Cancel = currentKeybindButton.keyCode;
                    if(Global.inputManager.keybindings.Inventory == key) Global.inputManager.keybindings.Inventory = currentKeybindButton.keyCode;
                    if(Global.inputManager.keybindings.Fullscreen == key) Global.inputManager.keybindings.Fullscreen = currentKeybindButton.keyCode;
                    if(Global.inputManager.keybindings.Attack1 == key) Global.inputManager.keybindings.Attack1 = currentKeybindButton.keyCode;
                    if(Global.inputManager.keybindings.Attack2 == key) Global.inputManager.keybindings.Attack2 = currentKeybindButton.keyCode;
                    if(Global.inputManager.keybindings.Quit == key) Global.inputManager.keybindings.Quit = currentKeybindButton.keyCode;
                    if(Global.inputManager.keybindings.Block == key) Global.inputManager.keybindings.Block = currentKeybindButton.keyCode;

                    switch(currentKeybindButton.keyName)
                    {
                        case "Up":
                            Global.inputManager.keybindings.Up = key;
                            break;
                        case "Down":
                            Global.inputManager.keybindings.Down = key;
                            break;
                        case "Left":
                            Global.inputManager.keybindings.Left = key;
                            break;
                        case "Right":
                            Global.inputManager.keybindings.Right = key;
                            break;
                        case "Interact":
                            Global.inputManager.keybindings.Interact = key;
                            break;
                        case "Cancel":
                            Global.inputManager.keybindings.Cancel = key;
                            break;
                        case "Inventory":
                            Global.inputManager.keybindings.Inventory = key;
                            break;
                        case "Fullscreen":
                            Global.inputManager.keybindings.Fullscreen = key;
                            break;
                        case "Attack1":
                            Global.inputManager.keybindings.Attack1 = key;
                            break;
                        case "Attack2":
                            Global.inputManager.keybindings.Attack2 = key;
                            break;
                        case "Quit":
                            Global.inputManager.keybindings.Quit = key;
                            break;
                        case "Block":
                            Global.inputManager.keybindings.Block = key;
                            break;
                        default:
                            break;
                    }

                    BackToControls();
                }
            }
            else if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact"))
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
                    if(isBindingButton == false)
                    {
                        Global.audioManager.Play("confirm");
                        OpenBindingKey();
                    }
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
            else if(Global.inputManager.GetKeyDown("Cancel") || Input.GetButtonDown("Cancel"))
            {
                if(isInInventoryBox == true && isInUsingItem == false && isInInfoBox == false || isInStatsBox == true || isInQuitGameBox == true)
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
                else if(isInControlsBox == true && isBindingButton == false)
                {
                    BackToBox();
                    Global.audioManager.Play("confirm");
                }
            }
        }
    }

    private void ColorLetters()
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
                            thisItem.text.font = Global.hpYellow;
                        }
                        else if(currentUIItem.ID != thisItem.ID)
                        {
                            thisItem.text.color = Color.white;
                            thisItem.text.font = Global.hpWhite;
                        }
                    }
                    else if(thisItem.item.itemID == 0)
                    {
                        if(currentUIItem.ID == thisItem.ID)
                        {
                            thisItem.text.color = Color.yellow;
                            thisItem.text.font = Global.hp;
                        }
                        else if(currentUIItem.ID != thisItem.ID)
                        {
                            thisItem.text.color = new Color32(100, 100, 100, 255);
                            thisItem.text.font = Global.hp;
                        }
                    }
                }
            }
            else if(isInUsingItem == true && isInInfoBox == false)
            {
                if(usingItemInt == 1)
                {
                    usingItem1.color = Color.yellow;
                    usingItem1.font = Global.hpYellow;

                    usingItem2.color = Color.white;
                    usingItem2.font = Global.hpWhite;
                    
                    usingItem3.color = Color.white;
                    usingItem3.font = Global.hpWhite;
                }
                else if(usingItemInt == 2)
                {
                    usingItem1.color = Color.white;
                    usingItem1.font = Global.hpWhite;

                    usingItem2.color = Color.yellow;
                    usingItem2.font = Global.hpYellow;
                    
                    usingItem3.color = Color.white;
                    usingItem3.font = Global.hpWhite;
                }
                else if(usingItemInt == 3)
                {
                    usingItem1.color = Color.white;
                    usingItem1.font = Global.hpWhite;

                    usingItem2.color = Color.white;
                    usingItem2.font = Global.hpWhite;
                    
                    usingItem3.color = Color.yellow;
                    usingItem3.font = Global.hpYellow;
                }

                foreach(UIItem thisItem in uiItems)
                {
                    if(currentUIItem.ID == thisItem.ID)
                    {
                        thisItem.text.color = Color.yellow;
                        thisItem.text.font = Global.hp;
                    }
                }
            }
            else if(isInUsingItem == true && isInInfoBox == true)
            {
                usingItem1.color = Color.white;
                usingItem1.font = Global.hpWhite;

                usingItem2.color = Color.white;
                usingItem2.font = Global.hpWhite;
                    
                usingItem3.color = Color.white;
                usingItem3.font = Global.hpWhite;

                foreach(UIItem thisItem in uiItems)
                {
                    if(currentUIItem.ID == thisItem.ID)
                    {
                        thisItem.text.color = Color.yellow;
                        thisItem.text.font = Global.hp;
                    }
                }
            }

            foreach(BoxButton thisButton in boxButtons)
            {
                thisButton.text.color = Color.white;
                thisButton.text.font = Global.hpWhite;
            }

        }

        if(isInBox == true)
        {
            foreach(BoxButton thisButton in boxButtons)
            {
                if(currentBoxButton.buttonName == thisButton.buttonName)
                {
                    thisButton.text.color = Color.yellow;
                    thisButton.text.font = Global.hpYellow;
                }
                else if(currentBoxButton.buttonName != thisButton.buttonName)
                {
                    thisButton.text.color = Color.white;
                    thisButton.text.font = Global.hpWhite;
                }
            }
        }
        
        if(isInStatsBox == true)
        {
            foreach(BoxButton thisButton in boxButtons)
            {
                thisButton.text.color = Color.white;
                thisButton.text.font = Global.hpWhite;
            }
        }

        if(isInControlsBox == true)
        {
            foreach(BoxButton thisButton in boxButtons)
            {
                thisButton.text.color = Color.white;
                thisButton.text.font = Global.hpWhite;
            }

            if(isBindingButton == false)
            {
                foreach(KeybindButton thisButton in keybindButtons)
                {
                    if(thisButton.keyName != currentKeybindButton.keyName)
                    {
                        thisButton.text.color = Color.white;
                        thisButton.text.font = Global.hpWhite;
                    }
                    else if(thisButton.keyName == currentKeybindButton.keyName)
                    {
                        thisButton.text.color = Color.yellow;
                        thisButton.text.font = Global.hpYellow;
                    }
                }
            }
            else if(isBindingButton == true)
            {
                foreach(KeybindButton thisButton in keybindButtons)
                {
                    if(thisButton.keyName != currentKeybindButton.keyName)
                    {
                        thisButton.text.color = Color.white;
                        thisButton.text.font = Global.hpWhite;
                    }
                    else if(thisButton.keyName == currentKeybindButton.keyName)
                    {
                        thisButton.text.color = Color.red;
                        thisButton.text.font = Global.hpRed;
                    }
                }
            }
        }

        if(isInQuitGameBox == true)
        {
            if(quitChoiceInt == 1)
            {
                quitChoice1.color = Color.yellow;
                quitChoice1.font = Global.hpYellow;

                quitChoice2.color = Color.white;
                quitChoice2.font = Global.hpWhite;
            }
            else
            {
                quitChoice1.color = Color.white;
                quitChoice1.font = Global.hpWhite;

                quitChoice2.color = Color.yellow;
                quitChoice2.font = Global.hpYellow;
            }

            foreach(BoxButton thisButton in boxButtons)
            {
                thisButton.text.color = Color.white;
                thisButton.text.font = Global.hpWhite;
            }
        }
    }

    private void ToggleTab()
    {
        if(Global.gameState == GameState.Overworld) TabOn();
        else if(Global.gameState == GameState.Inventory) TabOff();
    }

    private void TabOn()
    {
        Global.audioManager.Play("confirm");
        Global.gameState = GameState.Inventory;
        RefreshInventory();
        currentBoxButton = defaultBoxButton;

        box.SetActive(true);
        isInBox = true;
    }

    private void TabOff()
    {
        Global.audioManager.Play("confirm");
        Global.gameState = GameState.Overworld;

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

    private void RefreshInventory()
    {
        foreach(PlaceAndItem thisItem in currentItems)
        {
            uiItems[thisItem.placeInList].text.text = $"<cspace={Global.defaultTextSpacing}>{currentItems[thisItem.placeInList].item.itemName}";
            uiItems[thisItem.placeInList].item = thisItem.item;
        }
    }

    private void OpenInventory()
    {
        isInBox = false;
        isInInventoryBox = true;
        currentUIItem = defaultUIItem;
        inventoryBox.SetActive(true);

        defaultUIItem.item = currentItems[0].item;
    }

    private void OpenQuitGame()
    {
        isInBox = false;
        isInQuitGameBox = true;
        quitGameBox.SetActive(true);
        quitChoiceInt = 1;
    }

    private void OpenControls()
    {
        currentKeybindButton = keybindButtons[0];
        isInBox = false;
        isInControlsBox = true;
        controlsBox.SetActive(true);
        RefreshControls();
    }

    private void OpenBindingKey()
    {
        isBindingButton = true;
    }

    private void BackToControls()
    {
        isBindingButton = false;
        RefreshControls();
    }

    private void RefreshControls()
    {
        keybindTexts[0].text.text = $"<cspace={Global.defaultTextSpacing}>{Global.inputManager.keybindings.Up.ToString()}";
        keybindTexts[1].text.text = $"<cspace={Global.defaultTextSpacing}>{Global.inputManager.keybindings.Down.ToString()}";
        keybindTexts[2].text.text = $"<cspace={Global.defaultTextSpacing}>{Global.inputManager.keybindings.Left.ToString()}";
        keybindTexts[3].text.text = $"<cspace={Global.defaultTextSpacing}>{Global.inputManager.keybindings.Right.ToString()}";
        keybindTexts[4].text.text = $"<cspace={Global.defaultTextSpacing}>{Global.inputManager.keybindings.Interact.ToString()}";
        keybindTexts[5].text.text = $"<cspace={Global.defaultTextSpacing}>{Global.inputManager.keybindings.Cancel.ToString()}";
        keybindTexts[6].text.text = $"<cspace={Global.defaultTextSpacing}>{Global.inputManager.keybindings.Inventory.ToString()}";
        keybindTexts[7].text.text = $"<cspace={Global.defaultTextSpacing}>{Global.inputManager.keybindings.Fullscreen.ToString()}";
        keybindTexts[8].text.text = $"<cspace={Global.defaultTextSpacing}>{Global.inputManager.keybindings.Attack1.ToString()}";
        keybindTexts[9].text.text = $"<cspace={Global.defaultTextSpacing}>{Global.inputManager.keybindings.Attack2.ToString()}";
        keybindTexts[10].text.text = $"<cspace={Global.defaultTextSpacing}>{Global.inputManager.keybindings.Quit.ToString()}";
        keybindTexts[11].text.text = $"<cspace={Global.defaultTextSpacing}>{Global.inputManager.keybindings.Block.ToString()}";

        keybindButtons[0].keyCode = Global.inputManager.keybindings.Up;
        keybindButtons[1].keyCode = Global.inputManager.keybindings.Down;
        keybindButtons[2].keyCode = Global.inputManager.keybindings.Left;
        keybindButtons[3].keyCode = Global.inputManager.keybindings.Right;
        keybindButtons[4].keyCode = Global.inputManager.keybindings.Interact;
        keybindButtons[5].keyCode = Global.inputManager.keybindings.Cancel;
        keybindButtons[6].keyCode = Global.inputManager.keybindings.Inventory;
        keybindButtons[7].keyCode = Global.inputManager.keybindings.Fullscreen;
        keybindButtons[8].keyCode = Global.inputManager.keybindings.Attack1;
        keybindButtons[9].keyCode = Global.inputManager.keybindings.Attack2;
        keybindButtons[10].keyCode = Global.inputManager.keybindings.Quit;
        keybindButtons[11].keyCode = Global.inputManager.keybindings.Block;

        InputManager.Save();
    }

    private void OpenStats()
    {
        isInBox = false;
        isInStatsBox = true;
        statsBox.SetActive(true);

        if(currentArmor.itemID == 0)
        {
            armorText.font = Global.hp;
            armorText.color = new Color32(100, 100, 100, 255);
        }
        else
        {
            armorText.font = Global.hpYellow;
            armorText.color = Color.yellow;
        }

        if(currentBoots.itemID == 0)
        {
            bootsText.font = Global.hp;
            bootsText.color = new Color32(100, 100, 100, 255);
        }
        else
        {
            bootsText.font = Global.hpYellow;
            bootsText.color = Color.yellow;
        }

        if(currentWeapon.itemID == 0)
        {
            weaponText.font = Global.hp;
            weaponText.color = new Color32(100, 100, 100, 255);
        }
        else
        {
            weaponText.font = Global.hpYellow;
            weaponText.color = Color.yellow;
        }

        weaponText.text = $"<cspace={Global.defaultTextSpacing}>{currentWeapon.itemName}";

        if(currentWeapon.itemID != 0)
        {
            damageText.text = $"<cspace={Global.defaultTextSpacing}>{Global.statsManager.baseDamage().ToString()} (+{currentWeapon.damage.ToString()})";
        }
        else if(currentWeapon.itemID == 0) 
        {
            damageText.text = $"<color=yellow><cspace={Global.defaultTextSpacing}>{Global.statsManager.baseDamage().ToString()}";
        }

        armorText.text = $"<cspace={Global.defaultTextSpacing}>{currentArmor.itemName}";

        bootsText.text = $"<cspace={Global.defaultTextSpacing}>{currentBoots.itemName}";

        if(currentBoots.itemID != 0)
        {
            runspeedText.text = $"<color=yellow><cspace={Global.defaultTextSpacing}>{Global.statsManager.defaultRunSpeed.ToString()}(+{currentBoots.bonusRunSpeed.ToString()})";
        }
        else if(currentBoots.itemID == 0) 
        {
            runspeedText.text = $"<color=yellow><cspace={Global.defaultTextSpacing}>{Global.statsManager.defaultRunSpeed.ToString()}";
        }

        defenseText.text = $"<color=yellow><cspace={Global.defaultTextSpacing}>{Global.statsManager.defense().ToString()}<size=7>%";
        currentHpText.text = $"<cspace={Global.defaultTextSpacing}>{Global.statsManager.currentHP.ToString()}";
        maxHpText.text = $"<cspace={Global.defaultTextSpacing}>{Global.statsManager.maxHP().ToString()}";
        hpBar.SetHealth(Global.statsManager.maxHP(), Global.statsManager.currentHP);
        currentLvText.text = $"<cspace={Global.defaultTextSpacing}>{Global.statsManager.currentLevel().levelID.ToString()}";
        nextLvText.text = $"<cspace={Global.defaultTextSpacing}>{(Global.statsManager.currentLevel().levelID + 1).ToString()}";
        lvBar.SetHealth(Global.statsManager.Levels[Global.statsManager.currentLevel().levelID + 1].xpRequired - Global.statsManager.currentLevel().xpRequired, Global.statsManager.xp - Global.statsManager.currentLevel().xpRequired);
        goldText.text = $"<color=yellow><cspace={Global.defaultTextSpacing}>{Global.statsManager.gold}";
        xpText.text = $"<color=yellow><cspace={Global.defaultTextSpacing}>{Global.statsManager.xp}";
    }

    private void OpenUsingItem()
    {
        usingItemObject.SetActive(true);
        isInUsingItem = true;
        usingItemInt = 1;
    }

    private void OpenInfoBox()
    {
        isInInfoBox = true;
        infoBox.SetActive(true);
        infoText.text = currentUIItem.item.description;
    }

    private void DropItem(int placeInInventoryInput)
    {
        isInInfoBox = true;
        infoBox.SetActive(true);
        infoText.text = $"You dropped {currentItems[placeInInventoryInput].item.itemName}.";
        currentItems[placeInInventoryInput].item = emptyItem;
        RefreshInventory();
        droppedItem = true;
    }

    private Item storageItem;

    private void UseItem(int placeInInventoryInput)
    {
        if(currentUIItem.item.itemType == ItemType.Armor)
        {
            if(currentArmor.itemID == 0) droppedItem = true;
            infoText.text = $"You eqiupped {currentItems[placeInInventoryInput].item.itemName}.";
            storageItem = currentArmor;
            currentArmor = currentItems[placeInInventoryInput].item;
            currentItems[placeInInventoryInput].item = storageItem;
            if(Global.statsManager.currentHP > Global.statsManager.maxHP()) Global.statsManager.currentHP = Global.statsManager.maxHP();
        }
        else if(currentUIItem.item.itemType == ItemType.Boots)
        {
            if(currentBoots.itemID == 0) droppedItem = true;
            infoText.text = $"You eqiupped {currentItems[placeInInventoryInput].item.itemName}.";
            storageItem = currentBoots;
            currentBoots = currentItems[placeInInventoryInput].item;
            currentItems[placeInInventoryInput].item = storageItem;
        }
        else if(currentUIItem.item.itemType == ItemType.Weapon)
        {
            if(currentWeapon.itemID == 0) droppedItem = true;
            infoText.text = $"You eqiupped {currentItems[placeInInventoryInput].item.itemName}.";
            storageItem = currentWeapon;
            currentWeapon = currentItems[placeInInventoryInput].item;
            currentItems[placeInInventoryInput].item = storageItem;
        }
        else if(currentUIItem.item.itemType == ItemType.Consumable)
        {
            droppedItem = true;
            infoText.text = $"You consumed {currentItems[placeInInventoryInput].item.itemName}.";
            if(Global.statsManager.currentHP + currentItems[placeInInventoryInput].item.hpHeal < Global.statsManager.maxHP())
            Global.statsManager.currentHP = Global.statsManager.currentHP + currentItems[placeInInventoryInput].item.hpHeal;
            else Global.statsManager.MaxOutHP();
            currentItems[placeInInventoryInput].item = emptyItem;
        }

        isInInfoBox = true;
        infoBox.SetActive(true);
        RefreshInventory();
    }

    private void BackToBox()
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

    private void Left()
    {
        if(Global.gameState != GameState.Inventory) return;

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

        if(isInControlsBox == true && isBindingButton == false)
        {
            Global.audioManager.Play("switch");
            foreach(KeybindButton thisButton in keybindButtons)
            {
                if(thisButton.keyName == currentKeybindButton.keybindLeft)
                {
                    currentKeybindButton = thisButton;
                    break;
                }
            }
        }
    }

    private void Right()
    {
        if(Global.gameState != GameState.Inventory) return;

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

        if(isInControlsBox == true && isBindingButton == false)
        {
            Global.audioManager.Play("switch");
            foreach(KeybindButton thisButton in keybindButtons)
            {
                if(thisButton.keyName == currentKeybindButton.keybindRight)
                {
                    currentKeybindButton = thisButton;
                    break;
                }
            }
        }
    }

    private void Up()
    {
        if(Global.gameState != GameState.Inventory) return;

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

        if(isInControlsBox == true && isBindingButton == false)
        {
            Global.audioManager.Play("switch");
            foreach(KeybindButton thisButton in keybindButtons)
            {
                if(thisButton.keyName == currentKeybindButton.keybindUp)
                {
                    currentKeybindButton = thisButton;
                    break;
                }
            }
        }
    }

    private void Down()
    {
        if(Global.gameState != GameState.Inventory) return;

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

        if(isInControlsBox == true && isBindingButton == false)
        {
            Global.audioManager.Play("switch");
            foreach(KeybindButton thisButton in keybindButtons)
            {
                if(thisButton.keyName == currentKeybindButton.keybindDown)
                {
                    currentKeybindButton = thisButton;
                    break;
                }
            }
        }
    }
    #endregion
}