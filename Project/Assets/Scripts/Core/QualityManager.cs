using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class QualityManager : MonoBehaviour
{
    int fpsLock, vSyncCountLock;
    [SerializeField] Vector2Int[] resolutions;

    void Awake()
    {
        fpsLock = 30;
        vSyncCountLock = 0;
        QualitySettings.vSyncCount = vSyncCountLock;
        Application.targetFrameRate = fpsLock;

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
        if(Application.targetFrameRate != fpsLock) Application.targetFrameRate = fpsLock;
        if(QualitySettings.vSyncCount != vSyncCountLock) QualitySettings.vSyncCount = vSyncCountLock;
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
        QualitySettings.vSyncCount = vSyncCountLock;
        Application.targetFrameRate = fpsLock;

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
    }
    void FullscreenNO()
    {
        PlayerPrefs.SetInt("Fullscreen", 0);
        QualitySettings.vSyncCount = vSyncCountLock;
        Application.targetFrameRate = fpsLock;

        Screen.SetResolution(576, 432, false);
    }
}
