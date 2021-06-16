using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class QualityManager : MonoBehaviour
{
    [SerializeField] private Vector2Int[] resolutions;
    private int targetFps = 30;

    private void Awake()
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

    private void Update()
    {
        FullscreenToggle();
    }

    private void FullscreenToggle()
    {
        if(InputManager.instance.GetKeyDown("Fullscreen"))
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

    private void FullscreenYES()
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

    private void FullscreenNO()
    {
        PlayerPrefs.SetInt("Fullscreen", 0);
        Screen.SetResolution(576, 432, false);
        RefreshFPS();
    }

    public void FPSLockToggle()
    {
        if(targetFps == 30)
        {
            targetFps = 0;
            RefreshFPS();
        }
        else if(targetFps == 0)
        {
            targetFps = 30;
            RefreshFPS();
        }
    }

    private void RefreshFPS()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = targetFps;
    }
}
