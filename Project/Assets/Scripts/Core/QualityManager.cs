using UnityEngine;

public class QualityManager : MonoBehaviour
{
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

        foreach(Vector2Int res in Global.appResolutions)
        {
            if(Screen.currentResolution.height >= res.y && Screen.currentResolution.height < res.y + Global.appResolutions[0].y)
            {
                Screen.SetResolution(res.x, res.y, true);
                break;
            }   
        }

        if(Screen.currentResolution.height >= Global.appResolutions[19].y)
        {
            Screen.SetResolution(Global.appResolutions[19].x, Global.appResolutions[19].y, true);
        }

        RefreshFPS();
    }

    private void FullscreenNO()
    {
        PlayerPrefs.SetInt("Fullscreen", 0);
        
        if(Global.DEBUGMODE == true) Screen.SetResolution(Global.appResolutions[0].x, Global.appResolutions[0].y, false);
        else if(Global.DEBUGMODE == false) Screen.SetResolution(Global.appResolutions[1].x, Global.appResolutions[1].y, false);

        RefreshFPS();
    }

    public void FPSLockToggle()
    {
        if(Global.appTargetFPS == 30)
        {
            Global.appTargetFPS = 0;
            RefreshFPS();
        }
        else if(Global.appTargetFPS == 0)
        {
            Global.appTargetFPS = 30;
            RefreshFPS();
        }
    }

    private void RefreshFPS()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = Global.appTargetFPS;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if(hasFocus == true) // On focus
        {
            RefreshFPS();

            if(PlayerPrefs.GetInt("Fullscreen") == 1)
            {
                FullscreenYES();
            }
            else if(PlayerPrefs.GetInt("Fullscreen") == 0)
            {
                FullscreenNO();
            }
        }
        else if(hasFocus == false) // On unfocus
        {
            RefreshFPS();
        }
    }
}
