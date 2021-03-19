using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class TextSize : MonoBehaviour
{
    RectTransform text;

    void Awake()
    {
        text = gameObject.GetComponent<RectTransform>();
    }

    [YarnCommand("size")]
    public void TextResizing(string textSizeString)
    {
        if(textSizeString == "normal")
        {
            text.position = new Vector2(65, 65);
            text.sizeDelta = new Vector2(1310, 248);
        }
        if(textSizeString == "portrait")
        {
            text.position = new Vector2(350, 65);
            text.sizeDelta = new Vector2(1020, 248);
        }
    }
}
