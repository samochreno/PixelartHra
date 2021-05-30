using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Febucci.UI;

public class Inventory : MonoBehaviour
{
    #region Variables
    [SerializeField] GameObject box, statsBox, inventoryBox, quitGameBox, controlsBox;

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

    void Awake()
    {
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

        if(Global.isInTab == true)
        {
            ColorLetters();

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
                        BackToBox();
                        Global.audioManager.Play("confirm");
                    }
                }
                else if(isInStatsBox == true)
                {
                    BackToBox();
                    Global.audioManager.Play("confirm");
                }
                else if(isInControlsBox == true)
                {
                    BackToBox();
                    Global.audioManager.Play("confirm");
                }
            }

            if(Input.GetButtonDown("Cancel"))
            {
                if(isInInventoryBox == true || isInStatsBox == true || isInQuitGameBox == true || isInControlsBox == true)
                {
                    BackToBox();
                    Global.audioManager.Play("confirm");
                }
                else if(isInBox == true)
                {
                    TabOff();
                }
            }
        }
    }

    void ColorLetters()
    {
        if(isInInventoryBox == true)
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
    }

    void BackToBox()
    {
        isInBox = true;
        isInInventoryBox = false;
        isInStatsBox = false;
        isInQuitGameBox = false;
        isInControlsBox = false;
        inventoryBox.SetActive(false);
        statsBox.SetActive(false);
        quitGameBox.SetActive(false);
        controlsBox.SetActive(false);
    }

    void Left()
    {
        if(isInInventoryBox == true)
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
    }

    void Right()
    {
        if(isInInventoryBox == true)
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
    }

    void Up()
    {
        if(isInInventoryBox == true)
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
        if(isInInventoryBox == true)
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