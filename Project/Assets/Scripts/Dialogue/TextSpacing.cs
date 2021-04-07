using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TextSpacing : MonoBehaviour
{
    TMPro.TextMeshProUGUI textComponent;
    string spacing;
    [SerializeField] GameManager gameManager;

    void Awake()
    {
        textComponent = GetComponent<TMPro.TextMeshProUGUI>();
        spacing = gameManager.spacing;
    }

    public void Updating()
    {
        textComponent.text = "<cspace=" + spacing + ">" + textComponent.text;
    }
}
