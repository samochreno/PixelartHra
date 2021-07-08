using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Febucci.UI;

public class TutorialText : MonoBehaviour
{
    private TextMeshPro text;
    [SerializeField] private GameObject darkscreen;

    private void Awake()
    {
        text = GetComponent<TextMeshPro>();
        GetComponent<TextAnimator>().textSpacing = Global.defaultTextSpacing;
    }

    private void TypeText(string inputText)
    {
        text.SetText(inputText);
    }

    private void PauseTime()
    {
        Time.timeScale = 0f;
        darkscreen.SetActive(true);
    }

    private void ResumeTime()
    {
        Time.timeScale = 1f;
        darkscreen.SetActive(false);
    }
}
