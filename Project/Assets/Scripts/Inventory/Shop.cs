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

    [SerializeField] private RectTransform textTransform;
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private TMPro.TextMeshPro dialogueText;
    [SerializeField] private TextAnimator dialogueTextAnimator;
    [SerializeField] private TextAnimatorPlayer dialogueTextAnimatorPlayer;
    [SerializeField] private SpriteRenderer dialogueFace;
    
    [System.Serializable]
    private class ShopInfo
    {
        public ShopType shopType;
        public string letterSound;
        public string textSpacing = "0.25";
        public string openingDialogue;
        public Sprite dialogueFace;
        public ShopUIItem[] uiItems;
    }

    private ShopInfo currentShop;
    public bool dialogueIsTyping { get; set; }

    [System.Serializable]
    public class ShopUIItem
    {
        public Item item;
        public int ID;
        public int itemLeft, itemRight, itemUp, itemDown;
        public TMPro.TextMeshPro text;
        public int itemPrice;
    }

    private ShopUIItem currentUIItem;
    [SerializeField] private GameObject shopBox;

    [SerializeField] private ShopInfo[] shops; // Toto nechat najnizsie kvoli inspectoru

    private void Awake()
    {
        dialogueText.ClearMesh(true);
        dialogueBox.SetActive(false);

        shopBox.SetActive(false);

        textTransform.position = new Vector2(dialogueBox.transform.position.x + 1.45f, dialogueBox.transform.position.y);
        textTransform.sizeDelta = new Vector2(17.1f, 5f);
    }

    private void Update()
    {
        if(InputManager.instance.GetKeyDown("Left") == true) Left();
        if(InputManager.instance.GetKeyDown("Right") == true) Right();
        if(InputManager.instance.GetKeyDown("Up") == true) Up();
        if(InputManager.instance.GetKeyDown("Down") == true) Down();

        if(Global.gameState != GameState.Shop) return;

        if(InputManager.instance.GetKeyDown("Interact") || InputManager.instance.GetKey("Cancel"))
        {
            if(dialogueIsTyping == true)
            {
                SkipDialogueTypewriter();
            }
        }

        ColorLetters();
    }

    [YarnCommand("openshop")]    
    public void OpenShop(string inputShopName)
    {
        switch(inputShopName)
        {
            case "ShopTest":
                dialogueBox.SetActive(true);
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
                dialogueBox.SetActive(true);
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
    }

    private IEnumerator CoShop()
    {
        yield return null;
        
        Global.gameState = GameState.Shop;
    }

    private void SkipDialogueTypewriter()
    {
        dialogueTextAnimatorPlayer.SkipTypewriter();
        dialogueIsTyping = false;
    }

    public void OpenShopBox()
    {
        shopBox.SetActive(true);
        currentUIItem = currentShop.uiItems[0];

        foreach(ShopUIItem thisItem in currentShop.uiItems)
        {
            thisItem.text.SetText("<cspace=0.25>" + thisItem.itemPrice.ToString() + "g - " + thisItem.item.itemName);
        }
    }

    private void ColorLetters()
    {
        if(dialogueIsTyping == false)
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
            catch 
            { 
                return; 
            }
        }
    }

    private void Left()
    {
        if(Global.gameState != GameState.Shop) return;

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
        if(Global.gameState != GameState.Shop) return;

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
        if(Global.gameState != GameState.Shop) return;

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
        if(Global.gameState != GameState.Shop) return;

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
