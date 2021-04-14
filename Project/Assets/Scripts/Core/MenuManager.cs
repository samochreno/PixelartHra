using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    void Awake()
    {
        PlayerPrefs.SetInt("Reset", 0);
    }
    
    public void SetReset()
    {
        PlayerPrefs.SetInt("Reset", 1);
    }
}
