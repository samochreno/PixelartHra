using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class QualityManager : MonoBehaviour
{
    private Vector2Int[] resolutions = new Vector2Int[]
    {
        new Vector2Int(288, 216),
        new Vector2Int(576, 432),
        new Vector2Int(864, 648),
        new Vector2Int(1152, 764),
        new Vector2Int(1440, 1080),
        new Vector2Int(1782, 1296),
        new Vector2Int(2016, 1512),
        new Vector2Int(2304, 1728),
        new Vector2Int(2592, 1944),
        new Vector2Int(2880, 2160),
        new Vector2Int(3168, 2376),
        new Vector2Int(3456, 2592),
        new Vector2Int(3744, 2808),
        new Vector2Int(4032, 3024),
        new Vector2Int(4320, 3240),
        new Vector2Int(4608, 3456),
        new Vector2Int(4896, 3672),
        new Vector2Int(5184, 3888),
        new Vector2Int(5472, 4104),
        new Vector2Int(5760, 4320),
    };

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
        if(Global.inputManager.GetKeyDown("Fullscreen"))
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
            if(Screen.currentResolution.height >= res.y && Screen.currentResolution.height < res.y + resolutions[0].y)
            {
                Screen.SetResolution(res.x, res.y, true);
                break;
            }   
        }

        if(Screen.currentResolution.height >= resolutions[19].y)
        {
            Screen.SetResolution(resolutions[19].x, resolutions[19].y, true);
        }

        RefreshFPS();
    }

    private void FullscreenNO()
    {
        PlayerPrefs.SetInt("Fullscreen", 0);
        Screen.SetResolution(resolutions[0].x, resolutions[0].y, false);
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
