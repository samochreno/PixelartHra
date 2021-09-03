using UnityEngine;
using Febucci.UI;
using System;
using TMPro;
using Yarn.Unity;

public class Inventory : MonoBehaviour
{
    #region Variables
    [System.Serializable]
    private class DataItem
    {
        public TextAsset data;
        public Item item;
    }
    [SerializeField] private DataItem[] globalItems;
    [SerializeField] private GameObject[] hitParticles;
    public Item currentWeapon { get; private set; }
    public Item currentArmor { get; private set; }
    public Item currentBoots { get; private set; }

    [System.Serializable]
    private class PlaceAndItem
    {
        public Item item;
        [HideInInspector] public int placeInList;
    }

    [SerializeField] private PlaceAndItem[] currentItems;
    [SerializeField] private GameObject box;
    [SerializeField] private GameObject statsBox;
    [SerializeField] private GameObject inventoryBox;
    [SerializeField] private GameObject quitGameBox;
    [SerializeField] private GameObject controlsBox;
    [SerializeField] private GameObject usingItemObject;
    [SerializeField] private GameObject infoBox;

    [System.Serializable]
    private class UIItem
    {
        public Item item;
        public int ID;
        public TextMeshPro text;
        public int itemLeft;
        public int itemRight;
        public int itemUp;
        public int itemDown;
    }

    private UIItem defaultUIItem;
    private UIItem currentUIItem;
    [SerializeField] private UIItem[] uiItems;

    private enum InventoryState
    {
        None,
        Box,
        Stats,
        Inventory,
        Quit,
        Controls
    }

    private InventoryState state = InventoryState.None;

    [System.Serializable]
    private class BoxButton
    {
        public string buttonName;
        public TextMeshPro text;
        public string buttonUp;
        public string buttonDown;
    }

    private BoxButton defaultBoxButton;
    private BoxButton currentBoxButton;
    [SerializeField] private BoxButton[] boxButtons;
    private int quitChoiceInt;
    [SerializeField] private TextMeshPro quitChoice1;
    [SerializeField] private TextMeshPro quitChoice2;
    private bool isInUsingItem;
    private bool isInInfoBox;
    [SerializeField] private TextMeshPro usingItem1;
    [SerializeField] private TextMeshPro usingItem2;
    [SerializeField] private TextMeshPro usingItem3;
    private int usingItemInt;
    public bool infoIsTyping { private get; set; }
    [SerializeField] private TextAnimator infoAnimator;
    [SerializeField] private TextAnimatorPlayer infoAnimatorPlayer;
    [SerializeField] private TextMeshPro infoText;
    [SerializeField] private TextMeshPro weaponText;
    [SerializeField] private TextMeshPro damageText;
    [SerializeField] private TextMeshPro armorText;
    [SerializeField] private TextMeshPro bootsText;
    [SerializeField] private TextMeshPro runspeedText;
    [SerializeField] private TextMeshPro defenseText;
    [SerializeField] private TextMeshPro maxHpText;
    [SerializeField] private TextMeshPro currentHpText;
    [SerializeField] private TextMeshPro currentLvText;
    [SerializeField] private TextMeshPro nextLvText;
    [SerializeField] private TextMeshPro goldText;
    [SerializeField] private TextMeshPro xpText;


    [System.Serializable]
    private class KeybindButton
    {
        public string keyName;
        public KeyCode keyCode;
        public TextMeshPro text;
        public string keybindLeft;
        public string keybindRight;
        public string keybindUp;
        public string keybindDown;
    }

    private KeybindButton currentKeybindButton;
    [SerializeField] private KeybindButton[] keybindButtons;
    [HideInInspector] public bool isBindingButton;

    [System.Serializable]
    private class KeyCodeName
    {
        public string customName;
        public KeyCode keyCode;
    }

    [SerializeField] private KeyCodeName[] keyCodes;
    [SerializeField] private TextMeshPro[] keybindTexts;
    [SerializeField] private HealthBar hpBar;
    [SerializeField] private HealthBar lvBar;
    private int itemCount;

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
        defaultUIItem = uiItems[0];
        defaultUIItem.item = currentItems[0].item;
        defaultBoxButton = boxButtons[0];

        for(int i = 0; i < currentItems.Length; i += 1)
        {
            currentItems[i].placeInList = i;
        }

        foreach(DataItem thisItem in globalItems)
        {
            thisItem.item = DataToItem(thisItem.data);
        }
    }

    private void Update()
    {
        UpdateUI();
    }
    #endregion
    
    #region Core code
    private Item DataToItem(TextAsset inputData) // Parser
    {
            var cleanText = inputData.text;
            cleanText = cleanText.Replace("Type:", string.Empty);
            cleanText = cleanText.Replace("Name:", string.Empty);
            cleanText = cleanText.Replace("Description:", string.Empty);
            cleanText = cleanText.Replace("Damage:", string.Empty);
            cleanText = cleanText.Replace("Attack range:", string.Empty);
            cleanText = cleanText.Replace("Shake intensity:", string.Empty);
            cleanText = cleanText.Replace("Shake time:", string.Empty);
            cleanText = cleanText.Replace("Hit particle:", string.Empty);
            cleanText = cleanText.Replace("Defense:", string.Empty);
            cleanText = cleanText.Replace("Can dash:", string.Empty);
            cleanText = cleanText.Replace("Bonus run speed:", string.Empty);
            cleanText = cleanText.Replace("Can double jump:", string.Empty);
            cleanText = cleanText.Replace("HP heal:", string.Empty);

            var lines = cleanText.Split(char.Parse("\n"));

            ItemType type;                                                                               

            switch(lines[0].Trim())
            {
                case "Weapon":
                    type = ItemType.Weapon;
                    break;
                case "Armor":
                    type = ItemType.Armor;
                    break;
                case "Boots":
                    type = ItemType.Boots;
                    break;
                case "Consumable":
                    type = ItemType.Consumable;
                    break;
                default:
                    throw new System.Exception();
            }

            var itemName = lines[1].Trim();

            var description = lines[2].Trim();

            var dash = false;

            if(lines[11].Trim() == "true") dash = true;

            var doubleJump = false;

            if(lines[14].Trim() == "true") doubleJump = true;


            var damage = 0;

            if(string.IsNullOrWhiteSpace(lines[4]) == false) damage = int.Parse(lines[4]);

            var range = 0f;
            
            if(string.IsNullOrWhiteSpace(lines[5]) == false) range = float.Parse(lines[5]);
            
            var intensity = 0f;

            if(string.IsNullOrWhiteSpace(lines[6]) == false) intensity = float.Parse(lines[6]);

            var shakeTime = 0f;

            if(string.IsNullOrWhiteSpace(lines[7]) == false) shakeTime = float.Parse(lines[7]);

            var hitParticle = 0;

            if(string.IsNullOrWhiteSpace(lines[8]) == false) hitParticle = int.Parse(lines[8]);

            var defense = 0;

            if(string.IsNullOrWhiteSpace(lines[10]) == false) defense = int.Parse(lines[10]);

            var runspeed = 0f;

            if(string.IsNullOrWhiteSpace(lines[13]) == false) runspeed = float.Parse(lines[13]);

            var heal = 0;

            if(string.IsNullOrWhiteSpace(lines[16]) == false) heal = int.Parse(lines[16]);

            itemCount += 1;

            return new Item(itemCount - 1, type, itemName, description, damage, range, hitParticle, intensity, shakeTime, defense, dash, runspeed, doubleJump, heal);
    }

    [YarnCommand("additem")]
    public void YarnAddItem(string inputItemID)
    {
        AddItem(int.Parse(inputItemID), 1);
    }

    public void AddItem(int inputItemID, int inputItemCount)
    {
        if(GetCurrentEmptySlots() >= inputItemCount)
        {
            var addItemInt = 0;

            foreach(PlaceAndItem thisItem in currentItems)
            {
                if(thisItem.item.itemID == 0 && addItemInt < inputItemCount)
                {
                    thisItem.item = GetItem(inputItemID);
                    addItemInt += 1;
                }
            }

            RefreshInventory();
        }
        else
        {
            Debug.LogError("Not enough inventory space");
        }

        Global.variableStorage.TempSave("InventoryEmptySlots_" + GetCurrentEmptySlots().ToString());
    }

    public Item GetItem(int inputID)
    {
        return globalItems[inputID].item;
    }

    public Item GetCurrentItem(int inputSlot)
    {
        return currentItems[inputSlot].item;
    }

    private string GetItemDescription(int inputID)
    {
        return globalItems[inputID].item.description;
    }

    public int GetCurrentEmptySlots()
    {
        var emptySlotCounter = 0;

        foreach(PlaceAndItem thisItem in currentItems)
        {
            if(thisItem.item.itemID == 0) emptySlotCounter += 1;
        }

        return emptySlotCounter;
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
            thisItem.item = GetItem(PlayerPrefs.GetInt("ItemIDSave" + thisItem.placeInList.ToString()));
        }

        currentWeapon = GetItem(PlayerPrefs.GetInt("WeaponIDSave"));
        currentArmor = GetItem(PlayerPrefs.GetInt("ArmorIDSave"));
        currentBoots = GetItem(PlayerPrefs.GetInt("BootsIDSave"));

        Global.variableStorage.TempSave("InventoryEmptySlots_" + GetCurrentEmptySlots().ToString());
    }

    public void Reset()
    {
        foreach(PlaceAndItem thisItem in currentItems)
        {
            PlayerPrefs.SetInt("ItemIDSave" + thisItem.placeInList.ToString(), 0);
        }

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
                foreach(KeyCodeName key in keyCodes)
                {
                    if(Input.GetKeyDown(key.keyCode))
                    {
                        Global.audioManager.Play("confirm");

                        if(Global.inputManager.keybindings.Up == key.keyCode) Global.inputManager.keybindings.Up = currentKeybindButton.keyCode;
                        if(Global.inputManager.keybindings.Down == key.keyCode) Global.inputManager.keybindings.Down = currentKeybindButton.keyCode;
                        if(Global.inputManager.keybindings.Left == key.keyCode) Global.inputManager.keybindings.Left = currentKeybindButton.keyCode;
                        if(Global.inputManager.keybindings.Right == key.keyCode) Global.inputManager.keybindings.Right = currentKeybindButton.keyCode;
                        if(Global.inputManager.keybindings.Interact == key.keyCode) Global.inputManager.keybindings.Interact = currentKeybindButton.keyCode;
                        if(Global.inputManager.keybindings.Cancel == key.keyCode) Global.inputManager.keybindings.Cancel = currentKeybindButton.keyCode;
                        if(Global.inputManager.keybindings.Inventory == key.keyCode) Global.inputManager.keybindings.Inventory = currentKeybindButton.keyCode;
                        if(Global.inputManager.keybindings.Fullscreen == key.keyCode) Global.inputManager.keybindings.Fullscreen = currentKeybindButton.keyCode;
                        if(Global.inputManager.keybindings.Attack1 == key.keyCode) Global.inputManager.keybindings.Attack1 = currentKeybindButton.keyCode;
                        if(Global.inputManager.keybindings.Attack2 == key.keyCode) Global.inputManager.keybindings.Attack2 = currentKeybindButton.keyCode;
                        if(Global.inputManager.keybindings.Quit == key.keyCode) Global.inputManager.keybindings.Quit = currentKeybindButton.keyCode;
                        if(Global.inputManager.keybindings.Block == key.keyCode) Global.inputManager.keybindings.Block = currentKeybindButton.keyCode;

                        switch(currentKeybindButton.keyName)
                        {
                            case "Up":
                                Global.inputManager.keybindings.Up = key.keyCode;
                                break;
                            case "Down":
                                Global.inputManager.keybindings.Down = key.keyCode;
                                break;
                            case "Left":
                                Global.inputManager.keybindings.Left = key.keyCode;
                                break;
                            case "Right":
                                Global.inputManager.keybindings.Right = key.keyCode;
                                break;
                            case "Interact":
                                Global.inputManager.keybindings.Interact = key.keyCode;
                                break;
                            case "Cancel":
                                Global.inputManager.keybindings.Cancel = key.keyCode;
                                break;
                            case "Inventory":
                                Global.inputManager.keybindings.Inventory = key.keyCode;
                                break;
                            case "Fullscreen":
                                Global.inputManager.keybindings.Fullscreen = key.keyCode;
                                break;
                            case "Attack1":
                                Global.inputManager.keybindings.Attack1 = key.keyCode;
                                break;
                            case "Attack2":
                                Global.inputManager.keybindings.Attack2 = key.keyCode;
                                break;
                            case "Quit":
                                Global.inputManager.keybindings.Quit = key.keyCode;
                                break;
                            case "Block":
                                Global.inputManager.keybindings.Block = key.keyCode;
                                break;
                        }

                        BackToControls();
                    }
                }
            }
            else if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact"))
            {
                if(state == InventoryState.Box)
                {
                    Global.audioManager.Play("confirm");

                    if(currentBoxButton.buttonName == "Items")
                    {
                        OpenInventory();
                    }
                    else if(currentBoxButton.buttonName == "Stats")
                    {
                        OpenStats();
                    }
                    else if(currentBoxButton.buttonName == "Controls")
                    {
                        OpenControls();
                    }
                    else if(currentBoxButton.buttonName == "Quit app")
                    {
                        OpenQuitGame();
                    }
                }
                else if(state == InventoryState.Quit)
                {
                    Global.audioManager.Play("confirm");

                    if(quitChoiceInt == 1)
                    {
                        Application.Quit();
                        print("App was quit.");
                    }
                    else if(quitChoiceInt == 2)
                    {
                        BackToBox();
                    }
                }
                else if(state == InventoryState.Stats)
                {
                    Global.audioManager.Play("confirm");

                    BackToBox();
                }
                else if(state == InventoryState.Controls)
                {
                    if(isBindingButton == false)
                    {
                        Global.audioManager.Play("confirm");

                        OpenBindingKey();
                    }
                }
                else if(state == InventoryState.Inventory)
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
                        Global.audioManager.Play("confirm");

                        infoText.ClearMesh(true);
                        infoBox.SetActive(false);
                        isInInfoBox = false;

                        isInUsingItem = false;
                        usingItemObject.SetActive(false);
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
                if(state == InventoryState.Inventory && isInUsingItem == false && isInInfoBox == false || state == InventoryState.Stats || state == InventoryState.Quit)
                {
                    Global.audioManager.Play("confirm");

                    BackToBox();
                }
                else if(state == InventoryState.Box)
                {
                    TabOff();
                }
                else if(isInUsingItem == true && isInInfoBox == false)
                {
                    Global.audioManager.Play("confirm");

                    isInUsingItem = false;
                    usingItemObject.SetActive(false);
                }
                else if(isInUsingItem == true && isInInfoBox == true && infoIsTyping == false)
                {
                    Global.audioManager.Play("confirm");

                    infoText.ClearMesh(true);
                    infoBox.SetActive(false);
                    isInInfoBox = false;

                    isInUsingItem = false;
                    usingItemObject.SetActive(false);
                }
                else if(isInUsingItem == true && isInInfoBox == true && infoIsTyping == true)
                {
                    infoAnimatorPlayer.SkipTypewriter();
                    infoIsTyping = false;
                }
                else if(state == InventoryState.Controls && isBindingButton == false)
                {
                    Global.audioManager.Play("confirm");

                    BackToBox();
                }
            }
        }
    }

    private void ColorLetters()
    {
        if(state == InventoryState.Inventory)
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
                            thisItem.text.color = Global.darkGrey;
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

        if(state == InventoryState.Box)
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
        
        if(state == InventoryState.Stats)
        {
            foreach(BoxButton thisButton in boxButtons)
            {
                thisButton.text.color = Color.white;
                thisButton.text.font = Global.hpWhite;
            }
        }

        if(state == InventoryState.Controls)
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

        if(state == InventoryState.Quit)
        {
            if(quitChoiceInt == 1)
            {
                quitChoice1.color = Color.yellow;
                quitChoice1.font = Global.hpYellow;

                quitChoice2.color = Color.white;
                quitChoice2.font = Global.hpWhite;
            }
            else if(quitChoiceInt == 2)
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
        state = InventoryState.Box;
        BackToBox();
    }

    private void TabOff()
    {
        Global.audioManager.Play("confirm");

        Global.gameState = GameState.Overworld;

        box.SetActive(false);
        statsBox.SetActive(false);
        inventoryBox.SetActive(false);
        quitGameBox.SetActive(false);
        controlsBox.SetActive(false);
        usingItemObject.SetActive(false);
        isInUsingItem = false;
        infoText.ClearMesh(true);
        infoBox.SetActive(false);
        isInInfoBox = false;

        state = InventoryState.None;
    }

    public void PlayDefaultLetterSound()
    {
        Global.audioManager.Play(Global.defaultLetterSound);
    }

    private void RefreshInventory()
    {
        foreach(PlaceAndItem thisItem in currentItems)
        {
            uiItems[thisItem.placeInList].text.SetText(Global.GetSpacing() + currentItems[thisItem.placeInList].item.itemName);
            uiItems[thisItem.placeInList].item = thisItem.item;
        }
    }

    private void OpenInventory()
    {
        state = InventoryState.Inventory;
        currentUIItem = defaultUIItem;
        inventoryBox.SetActive(true);
        defaultUIItem.item = currentItems[0].item;
    }

    private void OpenQuitGame()
    {
        state = InventoryState.Quit;
        quitGameBox.SetActive(true);
        quitChoiceInt = 1;
    }

    private void OpenControls()
    {
        currentKeybindButton = keybindButtons[0];
        state = InventoryState.Controls;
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
        keybindTexts[0].SetText(Global.GetSpacing() + GetKeyName(Global.inputManager.keybindings.Up));
        keybindTexts[1].SetText(Global.GetSpacing() + GetKeyName(Global.inputManager.keybindings.Down));
        keybindTexts[2].SetText(Global.GetSpacing() + GetKeyName(Global.inputManager.keybindings.Left));
        keybindTexts[3].SetText(Global.GetSpacing() + GetKeyName(Global.inputManager.keybindings.Right));
        keybindTexts[4].SetText(Global.GetSpacing() + GetKeyName(Global.inputManager.keybindings.Interact));
        keybindTexts[5].SetText(Global.GetSpacing() + GetKeyName(Global.inputManager.keybindings.Cancel));
        keybindTexts[6].SetText(Global.GetSpacing() + GetKeyName(Global.inputManager.keybindings.Inventory));
        keybindTexts[7].SetText(Global.GetSpacing() + GetKeyName(Global.inputManager.keybindings.Fullscreen));
        keybindTexts[8].SetText(Global.GetSpacing() + GetKeyName(Global.inputManager.keybindings.Attack1));
        keybindTexts[9].SetText(Global.GetSpacing() + GetKeyName(Global.inputManager.keybindings.Attack2));
        keybindTexts[10].SetText(Global.GetSpacing() + GetKeyName(Global.inputManager.keybindings.Quit));
        keybindTexts[11].SetText(Global.GetSpacing() + GetKeyName(Global.inputManager.keybindings.Block));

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

    private string GetKeyName(KeyCode inputKey)
    {
        foreach(KeyCodeName key in keyCodes)
        {
            if(key.keyCode == inputKey)
            {
                if(key.customName == string.Empty) return key.keyCode.ToString();
                else if(key.customName != string.Empty) return key.customName;
            }
            else continue;
        }

        return null;
    }

    private void OpenStats()
    {
        state = InventoryState.Stats;
        statsBox.SetActive(true);

        if(currentArmor.itemID == 0)
        {
            armorText.font = Global.hp;
            armorText.color = Global.darkGrey;
        }
        else
        {
            armorText.font = Global.hpYellow;
            armorText.color = Color.yellow;
        }

        if(currentBoots.itemID == 0)
        {
            bootsText.font = Global.hp;
            bootsText.color = Global.darkGrey;
        }
        else
        {
            bootsText.font = Global.hpYellow;
            bootsText.color = Color.yellow;
        }

        if(currentWeapon.itemID == 0)
        {
            weaponText.font = Global.hp;
            weaponText.color = Global.darkGrey;
        }
        else
        {
            weaponText.font = Global.hpYellow;
            weaponText.color = Color.yellow;
        }

        weaponText.SetText(Global.GetSpacing() + currentWeapon.itemName);

        if(currentWeapon.itemID != 0)
        {
            damageText.SetText(Global.GetSpacing() + Global.statsManager.GetBaseDamage().ToString() + " (+" + currentWeapon.damage.ToString() + ")");
        }
        else if(currentWeapon.itemID == 0) 
        {
            damageText.SetText(Global.GetSpacing() + Global.statsManager.GetBaseDamage().ToString());
        }

        armorText.SetText(Global.GetSpacing() + currentArmor.itemName);

        bootsText.SetText(Global.GetSpacing() + currentBoots.itemName);

        if(currentBoots.itemID != 0)
        {
            runspeedText.SetText(Global.GetSpacing() + Global.statsManager.defaultRunSpeed.ToString() + "(+" + currentBoots.bonusRunSpeed.ToString() + ")");
        }
        else if(currentBoots.itemID == 0)
        {
            runspeedText.SetText(Global.GetSpacing() + Global.statsManager.defaultRunSpeed.ToString());
        }

        defenseText.SetText(Global.GetSpacing() + Global.statsManager.GetDefense().ToString() + "<size=7>%");
        currentHpText.SetText(Global.GetSpacing() + Global.statsManager.currentHP.ToString());
        maxHpText.SetText(Global.GetSpacing() + Global.statsManager.GetMaxHP().ToString());
        goldText.SetText(Global.GetSpacing() + Global.statsManager.gold);
        xpText.SetText(Global.GetSpacing() + Global.statsManager.xp);

        hpBar.SetHealth(Global.statsManager.GetMaxHP(), Global.statsManager.currentHP);
        
        try
        {
            lvBar.SetHealth(Global.statsManager.Levels[Global.statsManager.GetCurrentLevel().levelID + 1].xpRequired - Global.statsManager.GetCurrentLevel().xpRequired, Global.statsManager.xp - Global.statsManager.GetCurrentLevel().xpRequired);
            currentLvText.SetText(Global.GetSpacing() + Global.statsManager.GetCurrentLevel().levelID.ToString());
            nextLvText.SetText(Global.GetSpacing() + (Global.statsManager.GetCurrentLevel().levelID + 1).ToString());
        }
        catch 
        {
            lvBar.SetHealth(1, 1);
            currentLvText.SetText(Global.GetSpacing() + Global.statsManager.GetCurrentLevel().levelID.ToString());
            nextLvText.SetText(Global.GetSpacing() + "MAX");
        }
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
        infoText.SetText(GetItemDescription(currentUIItem.item.itemID));
    }

    private void DropItem(int placeInInventoryInput)
    {
        isInInfoBox = true;
        infoBox.SetActive(true);
        infoText.SetText("You dropped " + Global.q + "<y>" + currentItems[placeInInventoryInput].item.itemName + "</fc>" + Global.q + ".");
        currentItems[placeInInventoryInput].item = GetItem(0);
        RefreshInventory();
    }

    private void UseItem(int placeInInventoryInput)
    {
        Item storageItem;

        if(currentUIItem.item.itemType == ItemType.Armor)
        {
            infoText.SetText("You equipped " + Global.q + "<y>" + currentItems[placeInInventoryInput].item.itemName + "</fc>" + Global.q + ".");
            storageItem = currentArmor;
            currentArmor = currentItems[placeInInventoryInput].item;
            currentItems[placeInInventoryInput].item = storageItem;
        }
        else if(currentUIItem.item.itemType == ItemType.Boots)
        {
            infoText.SetText("You equipped " + Global.q + "<y>" + currentItems[placeInInventoryInput].item.itemName + "</fc>" + Global.q + ".");
            storageItem = currentBoots;
            currentBoots = currentItems[placeInInventoryInput].item;
            currentItems[placeInInventoryInput].item = storageItem;
        }
        else if(currentUIItem.item.itemType == ItemType.Weapon)
        {
            infoText.SetText("You equipped " + Global.q + "<y>" + currentItems[placeInInventoryInput].item.itemName + "</fc>" + Global.q + ".");
            storageItem = currentWeapon;
            currentWeapon = currentItems[placeInInventoryInput].item;
            currentItems[placeInInventoryInput].item = storageItem;
        }
        else if(currentUIItem.item.itemType == ItemType.Consumable)
        {
            infoText.SetText("You consumed " + Global.q + "<y>" + currentItems[placeInInventoryInput].item.itemName + "</fc>" + Global.q + ".");
            if(Global.statsManager.currentHP + currentItems[placeInInventoryInput].item.hpHeal < Global.statsManager.GetMaxHP())
            Global.statsManager.AddHP(currentItems[placeInInventoryInput].item.hpHeal);
            else Global.statsManager.MaxOutHP();
            currentItems[placeInInventoryInput].item = GetItem(0);
        }

        isInInfoBox = true;
        infoBox.SetActive(true);
        RefreshInventory();
    }

    private void BackToBox()
    {
        state = InventoryState.Box;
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

    private void Left()
    {
        if(Global.gameState != GameState.Inventory) return;

        if(state == InventoryState.Stats || isInInfoBox == true || state == InventoryState.Box || isBindingButton == true) return;

        Global.audioManager.Play("switch");

        if(state == InventoryState.Inventory && isInUsingItem == false)
        {
            foreach(UIItem thisItem in uiItems)
            {
                if(thisItem.ID == currentUIItem.itemLeft)
                {
                    currentUIItem = thisItem;
                    break;
                }
            }
        }
        
        if(state == InventoryState.Quit)
        {
            if(quitChoiceInt == 1)
            {
                quitChoiceInt = 2;
            }
            else
            {
                quitChoiceInt = 1;
            }
        }

        if(isInUsingItem == true && isInInfoBox == false)
        {
            if(usingItemInt == 1)
            {
                usingItemInt = 3;
            }
            else if(usingItemInt == 2)
            {
                usingItemInt = 1;
            }
            else if(usingItemInt == 3)
            {
                usingItemInt = 2;
            }
        }

        if(state == InventoryState.Controls && isBindingButton == false)
        {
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

        if(state == InventoryState.Stats || isInInfoBox == true || state == InventoryState.Box || isBindingButton == true) return;

        Global.audioManager.Play("switch");

        if(state == InventoryState.Inventory && isInUsingItem == false)
        {
            foreach(UIItem thisItem in uiItems)
            {
                if(thisItem.ID == currentUIItem.itemRight)
                {
                    currentUIItem = thisItem;
                    break;
                }
            }
        }

        if(state == InventoryState.Quit)
        {
            if(quitChoiceInt == 1)
            {
                quitChoiceInt = 2;
            }
            else
            {
                quitChoiceInt = 1;
            }
        }

        if(isInUsingItem == true && isInInfoBox == false)
        {
            if(usingItemInt == 1)
            {
                usingItemInt = 2;
            }
            else if(usingItemInt == 2)
            {
                usingItemInt = 3;
            }
            else if(usingItemInt == 3)
            {
                usingItemInt = 1;
            }
        }

        if(state == InventoryState.Controls && isBindingButton == false)
        {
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

        if(state == InventoryState.Stats || isInInfoBox == true || isInUsingItem == true || state == InventoryState.Quit || isBindingButton == true) return;

        Global.audioManager.Play("switch");

        if(state == InventoryState.Inventory && isInUsingItem == false)
        {
            foreach(UIItem thisItem in uiItems)
            {
                if(thisItem.ID == currentUIItem.itemUp)
                {
                    currentUIItem = thisItem;
                    break;
                }
            }
        }

        if(state == InventoryState.Box)
        {
            foreach(BoxButton thisButton in boxButtons)
            {
                if(thisButton.buttonName == currentBoxButton.buttonUp)
                {
                    currentBoxButton = thisButton;
                    break;
                }
            }
        }

        if(state == InventoryState.Controls && isBindingButton == false)
        {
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

        if(state == InventoryState.Stats || isInInfoBox == true || isInUsingItem == true || state == InventoryState.Quit || isBindingButton == true) return;

        Global.audioManager.Play("switch");

        if(state == InventoryState.Inventory && isInUsingItem == false)
        {
            foreach(UIItem thisItem in uiItems)
            {
                if(thisItem.ID == currentUIItem.itemDown)
                {
                    currentUIItem = thisItem;
                    break;
                }
            }
        }

        if(state == InventoryState.Box)
        {
            foreach(BoxButton thisButton in boxButtons)
            {
                if(thisButton.buttonName == currentBoxButton.buttonDown)
                {
                    currentBoxButton = thisButton;
                    break;
                }
            }
        }

        if(state == InventoryState.Controls && isBindingButton == false)
        {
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