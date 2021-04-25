using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;
using Febucci.UI;

public class TextSize : MonoBehaviour
{
    RectTransform text;
    [SerializeField] Transform dialogueBox;
    TextAnimator textAnimator;
    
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

    public void Normal()
    {
        text.position = new Vector2(dialogueBox.position.x, dialogueBox.position.y);
        text.sizeDelta = new Vector2(20f, 5f);
    }

    public void Portrait()
    {
        text.position = new Vector2(dialogueBox.position.x + 1.45f, dialogueBox.position.y);
        text.sizeDelta = new Vector2(17.1f, 5f);
    }

    public void OptionsStartSize()
    {
        text.position = new Vector2(dialogueBox.position.x + 0.5f, dialogueBox.position.y);
        text.sizeDelta = new Vector2(19f, 5f);
    }
}
