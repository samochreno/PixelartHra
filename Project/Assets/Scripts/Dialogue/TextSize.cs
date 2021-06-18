using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;
using Febucci.UI;

public class TextSize : MonoBehaviour
{
    private RectTransform text;
    [SerializeField] private Transform dialogueBox;
    private TextAnimator textAnimator;
    
    private void Awake()
    {
        text = GetComponent<RectTransform>();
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
        text.position = new Vector2(dialogueBox.position.x, dialogueBox.position.y + 0.05f);
        text.sizeDelta = new Vector2(20f, 5f);
    }

    public void Portrait()
    {
        text.position = new Vector2(dialogueBox.position.x + 1.45f, dialogueBox.position.y + 0.05f);
        text.sizeDelta = new Vector2(17.1f, 5f);
    }
}
