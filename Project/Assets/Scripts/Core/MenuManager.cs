using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [SerializeField] int fpsLock;
    void Awake()
    {
        PlayerPrefs.SetInt("Reset", 0);

        // Fps lock
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = fpsLock;
    }

    public void SetReset()
    {
        PlayerPrefs.SetInt("Reset", 1);
    }
}
