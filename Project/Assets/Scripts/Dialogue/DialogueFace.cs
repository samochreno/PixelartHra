using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using Yarn.Unity;

[RequireComponent (typeof (SpriteRenderer))]

public class DialogueFace : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    [SerializeField] private TextSize textSize;
    [SerializeField] private Sprite dialogueOptionsSprite;
    [System.Serializable]
    public struct SpriteInfo {
        public string name;
        public Sprite sprite;
        public string TextSize;
    }

    public SpriteInfo[] sprites;

    [YarnCommand("setsprite")]
    public void UseSprite(string spriteName) 
    {
        Sprite s = null;
        foreach(var info in sprites)
        {
            if(info.TextSize == "normal")
            {
                textSize.Normal();
            }
            else if(info.TextSize == "portrait")
            {
                textSize.Portrait();
            }

            if(info.name == spriteName)
            {
                s = info.sprite;
                break;
            }
        }

        if(s == null) {
            Debug.LogErrorFormat("Can't find sprite named {0}!", spriteName);
            return;
        }

        spriteRenderer.sprite = s;
    }

    public void InvisibleDialogueFace()
    {
        UseSprite("invis");
    }
}