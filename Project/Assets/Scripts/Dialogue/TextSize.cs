using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class TextSize : MonoBehaviour
{
    RectTransform text;
    [HideInInspector]
    public bool isOnTop;
    
    void Awake()
    {
        text = gameObject.GetComponent<RectTransform>();
    }

    [YarnCommand("size")]
    public void TextResizing(string textSizeString)
    {
        if(textSizeString == "normal")
        {
            Normal();
        }
        if(textSizeString == "portrait")
        {
            Portrait();
        }
    }

    // Prve cislo v text.sizeDelta Vector2 je 1375 - prve cislo v text.position Vector2

    public void Normal()
    {
        if(isOnTop == false)
        {
            text.position = new Vector2(65, 65);
            text.sizeDelta = new Vector2(1310, 248);
        }
        if(isOnTop == true)
        {
            text.position = new Vector2(65, 765);
            text.sizeDelta = new Vector2(1310, 248);
        }
    }

    public void Portrait()
    {
        if(isOnTop == false)
        {
            text.position = new Vector2(340, 65);
            text.sizeDelta = new Vector2(1035, 248);
        }
        if(isOnTop == true)
        {
            text.position = new Vector2(340, 765);
            text.sizeDelta = new Vector2(1035, 248);
        }
    }

    public void OptionsStartSize()
    {
        if(isOnTop == false)
        {
            text.position = new Vector2(160, 65);
            text.sizeDelta = new Vector2(1215, 248);
        }
        if(isOnTop == true)
        {
            text.position = new Vector2(160, 765);
            text.sizeDelta = new Vector2(1215, 248);
        }
    }
}
