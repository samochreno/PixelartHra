using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OptionsDots : MonoBehaviour
{
    [SerializeField] Sprite NotSelected, Selected;

    public void SpriteSelected()
    {
        GetComponent<Image>().sprite = Selected;
    }

    public void SpriteNotSelected()
    {
        GetComponent<Image>().sprite = NotSelected;
    }
}
