using UnityEngine;
using Yarn.Unity;

[RequireComponent (typeof (SpriteRenderer))]

public class DialogueFace : MonoBehaviour
{
    [System.Serializable]
    public struct SpriteInfo {
        public string name;
        public Sprite sprite;
        public string TextSize;
    }

    private SpriteRenderer spriteRenderer;
    [SerializeField] private TextSize textSize;
    [SerializeField] private Sprite dialogueOptionsSprite;
    public SpriteInfo[] sprites;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    [YarnCommand("setsprite")]
    public void UseSprite(string spriteName) 
    {
        Sprite s = null;
        foreach(var info in sprites)
        {
            if(info.TextSize == "normal") textSize.Normal();
            else if(info.TextSize == "portrait") textSize.Portrait();

            if(info.name == spriteName)
            {
                s = info.sprite;
                break;
            }
        }

        if(s == null) 
        {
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