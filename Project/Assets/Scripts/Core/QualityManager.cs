using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class QualityManager : MonoBehaviour
{
    [SerializeField] Vector2Int[] resolutions;

    void Awake()
    {
        RefreshFPS();

        if(PlayerPrefs.GetInt("Fullscreen") == 0)
        {
            FullscreenNO();
        }
        else if(PlayerPrefs.GetInt("Fullscreen") == 1)
        {
            FullscreenYES();
        }
    }

    void Update()
    {
        FullscreenToggle();
        RefreshFPS();
    }

    void FullscreenToggle()
    {
        if(Input.GetButtonDown("Fullscreen"))
        {
            if(PlayerPrefs.GetInt("Fullscreen") == 0)
            {
                FullscreenYES();
            }
            else if(PlayerPrefs.GetInt("Fullscreen") == 1)
            {
                FullscreenNO();
            }
        }
    }

    void FullscreenYES()
    {
        PlayerPrefs.SetInt("Fullscreen", 1);

        foreach(Vector2Int res in resolutions)
        {
            if(Screen.currentResolution.height >= res.y && Screen.currentResolution.height < res.y + 240)
            {
                Screen.SetResolution(res.x, res.y, true);
                break;
            }   
        }

        if(Screen.currentResolution.height >= resolutions[7].y)
        {
            Screen.SetResolution(resolutions[7].x, resolutions[7].y, true);
        }

        RefreshFPS();
    }
    void FullscreenNO()
    {
        PlayerPrefs.SetInt("Fullscreen", 0);
        Screen.SetResolution(576, 432, false);
        RefreshFPS();
    }

    void RefreshFPS()
    {
        if(Screen.currentResolution.refreshRate == 30)
        {
            QualitySettings.vSyncCount = 1;
            Application.targetFrameRate = 0;
        }
        else if(Screen.currentResolution.refreshRate == 60)
        {
            QualitySettings.vSyncCount = 2;
            Application.targetFrameRate = 0;
        }
        else if(Screen.currentResolution.refreshRate == 120)
        {
            QualitySettings.vSyncCount = 4;
            Application.targetFrameRate = 0;
        }
        else
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 30;
        }
    }
}
