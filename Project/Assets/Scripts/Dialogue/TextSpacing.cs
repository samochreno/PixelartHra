using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TextSpacing : MonoBehaviour
{
    TextMeshPro text;
    [SerializeField] GameManager gameManager;

    void Awake()
    {
        text = GetComponent<TextMeshPro>();
    }

    public void Refresh()
    {
        text.text = "<cspace=" + gameManager.npcTextSpacing + ">" + text.text;
    }
}
