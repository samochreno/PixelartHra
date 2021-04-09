using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OptionsDots : MonoBehaviour
{
    [SerializeField] Sprite NotSelected, Selected;

    public void SpriteSelected()
    {
        GetComponent<SpriteRenderer>().sprite = Selected;
    }

    public void SpriteNotSelected()
    {
        GetComponent<SpriteRenderer>().sprite = NotSelected;
    }
}
