using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;
using Febucci.UI;

public class Shop : MonoBehaviour
{
    private enum ShopType
    {
        ShopTest,
        ShopSex,
    }

    private enum ShopState
    {
        StartDialogue,
        Box,
        Buying,
        Bought,
        ConfirmClose,
        Closing
    }

    [SerializeField] private RectTransform textTransform;
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private TMPro.TextMeshPro dialogueText;
    [SerializeField] private TextAnimator dialogueTextAnimator, buyTextAnimator;
    [SerializeField] private TextAnimatorPlayer dialogueTextAnimatorPlayer, buyTextAnimatorPlayer;
    [SerializeField] private SpriteRenderer dialogueFace;
    [SerializeField] private TMPro.TextMeshPro choiceText;
    [SerializeField] private TMPro.TextMeshPro buyText;
    [SerializeField] private TMPro.TextMeshPro descriptionText;
    [SerializeField] private GameObject descriptionBox;
    [SerializeField] private TMPro.TextMeshPro goldText, slotsText;
    
    [System.Serializable]
    private class ShopInfo
    {
        public ShopType shopType;
        public string letterSound;
        public string textSpacing = "0.25";
        public string openingDialogue;
        public string closingDialogue;
        public Sprite dialogueFace;
        public ShopUIItem[] uiItems;
    }

    private ShopInfo currentShop;
    public bool dialogueIsTyping { get; set; }
    public bool buyTextIsTyping { get; set; }

    [System.Serializable]
    public class ShopUIItem
    {
        public Item item;
        public int ID;
        public int itemLeft, itemRight, itemUp, itemDown;
        public TMPro.TextMeshPro text;
        public int itemPrice;
        public string description;
    }

    private ShopUIItem currentUIItem;
    [SerializeField] private GameObject shopBox;
    private ShopState shopState;
    private int exitInt;
    private int buyInt;

    [SerializeField] private ShopInfo[] shops; // Toto nechat najnizsie kvoli inspectoru

    private void Awake()
    {
        dialogueText.ClearMesh(true);
        dialogueBox.SetActive(false);

        shopBox.SetActive(false);

        textTransform.position = new Vector2(dialogueBox.transform.position.x + 1.45f, dialogueBox.transform.position.y);
        textTransform.sizeDelta = new Vector2(17.1f, 5f);

        buyTextAnimator.textSpacing = Global.defaultTextSpacing;

        descriptionText.ClearMesh(true);
        descriptionBox.SetActive(false);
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
        Switch();
    }

    private void ControllerRight(object sender, EventArgs e)
    {
        Right();
        Switch();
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
        if(Global.inputManager.GetKeyDown("Left") == true) Left();
        if(Global.inputManager.GetKeyDown("Right") == true) Right();
        if(Global.inputManager.GetKeyDown("Up") == true) Up();
        if(Global.inputManager.GetKeyDown("Down") == true) Down();

        if(Global.inputManager.GetKeyDown("Left") || Global.inputManager.GetKeyDown("Right"))
        {
            Switch();
        }

        if(Global.gameState != GameState.Shop) return;

        if(Global.inputManager.GetKeyDown("Interact") || Global.inputManager.GetKey("Cancel") || Input.GetButtonDown("Interact") || Input.GetButton("Cancel"))
        {
            if(shopState == ShopState.StartDialogue)
            {
                if(dialogueIsTyping == true) dialogueTextAnimatorPlayer.SkipTypewriter();
                else if(dialogueIsTyping == false) OpenShopBox();
            }
            else if(shopState == ShopState.Closing)
            {
                if(dialogueIsTyping == true)
                {
                    if(Global.inputManager.GetKeyDown("Interact") || Global.inputManager.GetKeyDown("Cancel") || Input.GetButtonDown("Interact") || Input.GetButtonDown("Cancel")) dialogueTextAnimatorPlayer.SkipTypewriter();
                }
                else if(dialogueIsTyping == false)
                {
                    if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact")) CloseShop();
                }
            }
            else if(shopState == ShopState.Box)
            {
                if(Global.inputManager.GetKeyDown("Cancel") || Input.GetButtonDown("Cancel")) ConfirmClose();
                if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact")) OpenBuying();
            }
            else if(shopState == ShopState.ConfirmClose)
            {
                if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact"))
                {
                    if(exitInt == 0) ClosingShop();
                    else if(exitInt == 1) OpenShopBox();
                }
            }
            else if(shopState == ShopState.Buying)
            {
                if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact"))
                {
                    if(buyInt == 0) BuyItem();
                    else if(buyInt == 1) OpenShopBox();
                }

                if(Global.inputManager.GetKeyDown("Cancel") || Input.GetButtonDown("Cancel"))
                {
                    OpenShopBox();
                }
            }
            else if(shopState == ShopState.Bought)
            {
                if(buyTextIsTyping == true)
                {
                    if(Global.inputManager.GetKeyDown("Interact") || Global.inputManager.GetKeyDown("Cancel") || Input.GetButtonDown("Interact") || Input.GetButtonDown("Cancel")) buyTextAnimatorPlayer.SkipTypewriter();
                }
                else if(buyTextIsTyping == false)
                {
                    if(Global.inputManager.GetKeyDown("Interact") || Input.GetButtonDown("Interact")) OpenShopBox();
                }
            }
        }

        ColorLetters();
    }

    private void Switch()
    {
        if(shopState == ShopState.ConfirmClose)
        {
            if(exitInt == 0) 
            {
                exitInt = 1;
                choiceText.SetText("<cspace=" + Global.defaultTextSpacing + ">Exit           <color=yellow><font=hpyellow>Don't exit");
                Global.audioManager.Play("switch");
                
            }
            else if(exitInt == 1)
            {
                exitInt = 0;
                choiceText.SetText("<cspace=" + Global.defaultTextSpacing + "><color=yellow><font=hpyellow>Exit</color></font>           Don't exit");
                Global.audioManager.Play("switch");
            }
        }
        else if(shopState == ShopState.Buying)
        {
            if(buyInt == 0) 
            {
                buyInt = 1;
                choiceText.SetText("<cspace=" + Global.defaultTextSpacing + ">Buy           <color=yellow><font=hpyellow>Don't buy");
                Global.audioManager.Play("switch");
            }
            else if(buyInt == 1)
            {
                buyInt = 0;
                choiceText.SetText("<cspace=" + Global.defaultTextSpacing + "><color=yellow><font=hpyellow>Buy</color></font>           Don't buy");
                Global.audioManager.Play("switch");
            }
        }
    }

    [YarnCommand("openshop")]    
    public void OpenShop(string inputShopName)
    {
        switch(inputShopName)
        {
            case "ShopTest":
                foreach(ShopInfo thisShop in shops)
                {
                    if(thisShop.shopType == ShopType.ShopTest)
                    {
                        Setup(thisShop);
                        break;
                    }
                }
                break;

            case "ShopSex":
                foreach(ShopInfo thisShop in shops)
                {
                    if(thisShop.shopType == ShopType.ShopSex)
                    {
                        Setup(thisShop);
                        break;
                    }
                }
                break;

            default: return;
        }
    }

    private void Setup(ShopInfo inputShop)
    {
        StartCoroutine(CoShop());
        currentShop = inputShop;
        dialogueText.SetText(currentShop.openingDialogue);
        dialogueTextAnimator.textSpacing = currentShop.textSpacing;
        dialogueFace.sprite = currentShop.dialogueFace;
        Global.currentLetterSound = currentShop.letterSound;
        shopState = ShopState.StartDialogue;
        dialogueBox.SetActive(true);
        Global.audioManager.Play("confirm");
        currentUIItem = currentShop.uiItems[0];
        RefreshStats();
    }

    private IEnumerator CoShop()
    {
        yield return null;
        
        Global.gameState = GameState.Shop;
    }

    public void OpenShopBox()
    {
        RefreshStats();
        shopBox.SetActive(true);
        shopState = ShopState.Box;

        foreach(ShopUIItem thisItem in currentShop.uiItems)
        {
            thisItem.text.SetText("<cspace=" + Global.defaultTextSpacing + ">" + thisItem.itemPrice.ToString() + "G - " + thisItem.item.itemName);
        }

        Global.audioManager.Play("confirm");

        choiceText.SetText("");
        dialogueFace.enabled = true;
        dialogueText.gameObject.SetActive(true);
        buyText.SetText("");
        descriptionText.ClearMesh(true);
        descriptionBox.SetActive(false);
    }

    void BuyItem()
    {
        choiceText.SetText("");
        Global.audioManager.Play("confirm");
        shopState = ShopState.Bought;
        descriptionText.ClearMesh(true);
        descriptionBox.SetActive(false);

        if(Global.inventory.currentEmptySlots() != 0)
        {
            if(Global.statsManager.gold >= currentUIItem.itemPrice)
            {
                buyText.SetText("You bought " + currentUIItem.item.itemName + ".");
                Global.inventory.AddItem(currentUIItem.item.itemID, 1);
                Global.statsManager.gold -= currentUIItem.itemPrice;
            } 
            else if(Global.statsManager.gold < currentUIItem.itemPrice)
            {
                buyText.SetText("You don't have enough gold.");
            }
        }
        else if(Global.inventory.currentEmptySlots() == 0)
        {
            buyText.SetText("You don't have enough inventory space.");
        }

        RefreshStats();
    }

    private void OpenBuying()
    {
        RefreshStats();
        shopState = ShopState.Buying;
        Global.audioManager.Play("confirm");
        buyInt = 0;
        choiceText.SetText("<cspace=" + Global.defaultTextSpacing + "><color=yellow><font=hpyellow>Buy</color></font>           Don't buy");
        dialogueText.ClearMesh(true);
        dialogueFace.enabled = false;
        dialogueText.gameObject.SetActive(false);
        descriptionBox.SetActive(true);
        descriptionText.SetText("<cspace=" + Global.defaultTextSpacing + ">" + currentUIItem.description);
    }

    private void ConfirmClose()
    {
        shopBox.SetActive(false);
        exitInt = 0;
        Global.audioManager.Play("confirm");
        shopState = ShopState.ConfirmClose;
        choiceText.SetText("<cspace=" + Global.defaultTextSpacing + "><color=yellow><font=hpyellow>Exit</color></font>           Don't exit");
        dialogueText.ClearMesh(true);
        dialogueFace.enabled = false;
        dialogueText.gameObject.SetActive(false);
    }

    private void ClosingShop()
    {
        Global.audioManager.Play("confirm");
        shopState = ShopState.Closing;
        dialogueText.SetText(currentShop.closingDialogue);

        choiceText.SetText("");
        dialogueFace.enabled = true;
        dialogueText.gameObject.SetActive(true);
    }

    private void CloseShop()
    {
        dialogueText.ClearMesh(true);
        dialogueBox.SetActive(false);
        Global.gameState = GameState.Overworld;
    }

    private void RefreshStats()
    {
        slotsText.SetText("<cspace=" + Global.defaultTextSpacing + ">" + (10 - Global.inventory.currentEmptySlots()).ToString() + "/10");
        goldText.SetText("<cspace=" + Global.defaultTextSpacing + ">" + Global.statsManager.gold.ToString() + "G");
    }

    private void ColorLetters()
    {
        if(shopState == ShopState.Buying || shopState == ShopState.Bought)
        {
            try
            {
                foreach(ShopUIItem thisItem in currentShop.uiItems)
                {
                    if(thisItem.ID != currentUIItem.ID)
                    {
                        thisItem.text.color = Color.white;
                        thisItem.text.font = Global.hpWhite;
                    }
                    else if(thisItem.ID == currentUIItem.ID)
                    {
                        thisItem.text.color = Color.yellow;
                        thisItem.text.font = Global.hp;
                    }
                }
            }
            catch {}
        }
        else if(shopState == ShopState.Box)
        {
            try
            {
                foreach(ShopUIItem thisItem in currentShop.uiItems)
                {
                    if(thisItem.ID != currentUIItem.ID)
                    {
                        thisItem.text.color = Color.white;
                        thisItem.text.font = Global.hpWhite;
                    }
                    else if(thisItem.ID == currentUIItem.ID)
                    {
                        thisItem.text.color = Color.yellow;
                        thisItem.text.font = Global.hpYellow;
                    }
                }
            }
            catch {}
        }
        else if(shopState != ShopState.Box)
        {
            try
            {
                foreach(ShopUIItem thisItem in currentShop.uiItems)
                {
                    thisItem.text.color = Color.white;
                    thisItem.text.font = Global.hpWhite;
                }
            }
            catch {}
        }
    }

    private void Left()
    {
        if(shopState != ShopState.Box) return;

        if(dialogueIsTyping == false)
        {
            if(currentUIItem.itemDown == 999) return;

            foreach(ShopUIItem thisItem in currentShop.uiItems)
            {
                if(thisItem.ID == currentUIItem.itemLeft)
                {
                    Global.audioManager.Play("switch");
                    currentUIItem = thisItem;
                    break;
                }
            }
        }
    }

    private void Right()
    {
        if(shopState != ShopState.Box) return;

        if(dialogueIsTyping == false)
        {
            if(currentUIItem.itemDown == 999) return;

            foreach(ShopUIItem thisItem in currentShop.uiItems)
            {
                if(thisItem.ID == currentUIItem.itemRight)
                {
                    Global.audioManager.Play("switch");
                    currentUIItem = thisItem;
                    break;
                }
            }
        }
    }

    private void Up()
    {
        if(shopState != ShopState.Box) return;

        if(dialogueIsTyping == false)
        {
            if(currentUIItem.itemDown == 999) return;

            foreach(ShopUIItem thisItem in currentShop.uiItems)
            {
                if(thisItem.ID == currentUIItem.itemUp)
                {
                    Global.audioManager.Play("switch");
                    currentUIItem = thisItem;
                    break;
                }
            }
        }
    }

    private void Down()
    {
        if(shopState != ShopState.Box) return;

        if(dialogueIsTyping == false)
        {
            if(currentUIItem.itemDown == 999) return;

            foreach(ShopUIItem thisItem in currentShop.uiItems)
            {
                if(thisItem.ID == currentUIItem.itemDown)
                {
                    Global.audioManager.Play("switch");
                    currentUIItem = thisItem;
                    break;
                }
            }
        }
    }
}