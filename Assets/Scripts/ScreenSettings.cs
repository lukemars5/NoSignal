using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScreenSettings : MonoBehaviour
{
    public TMP_Dropdown resolutionDropdown;

    Resolution[] resolutions;
    List<Resolution> filteredResolutions;

    float currentRefreshRate;
    int currentResolutionIndex = 0;

    private static bool isFullscreen;
    private int isFullscreenInt;

    public Toggle fullscreenToggle;

    private void Start()
    {
        //fullscreenToggle.isOn = isFullscreen;
        if (PlayerPrefs.HasKey("fullscreenToggle"))
        {
            loadFullscreenToggle();
        }
        else
        {
            setFullscreenToggle();
        }

        resolutions = Screen.resolutions;
        filteredResolutions = new List<Resolution>();

        resolutionDropdown.ClearOptions();
        currentRefreshRate = (float)Screen.currentResolution.refreshRateRatio.value;

        for (int i = 0; i < resolutions.Length; i++)
        {
            if ((float)resolutions[i].refreshRateRatio.value == currentRefreshRate)
            {
                filteredResolutions.Add(resolutions[i]);
            }
        }

        filteredResolutions.Sort((b, a) => { if (a.width != b.width) return b.width.CompareTo(a.width); else return b.height.CompareTo(a.height); });

        List<string> options = new List<string>();
        for (int i = 0; i < filteredResolutions.Count; i++)
        {
            string resolutionOption = filteredResolutions[i].width + "x" + filteredResolutions[i].height; ;
            options.Add(resolutionOption);
            if (filteredResolutions[i].width == Screen.currentResolution.width && filteredResolutions[i].height == Screen.currentResolution.height)
            {
                //currentResolutionIndex = i;
                if (PlayerPrefs.HasKey("resolutionOption"))
                {
                    loadResolution();
                }
                else
                {
                    currentResolutionIndex = i;
                    PlayerPrefs.SetInt("resolutionOption", currentResolutionIndex);
                }
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();
        SetResolution(currentResolutionIndex);
    }

    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = filteredResolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, isFullscreen);
        PlayerPrefs.SetInt("resolutionOption", resolutionIndex);
    }

    public void setFullscreen(int isFullscreenInt)
    {
        if (isFullscreenInt == 1)
        {
            Screen.fullScreen = true;
        }
        else
            if (isFullscreenInt == 0)
        {
            Screen.fullScreen = false;
        }
    }

    public void setFullscreenToggle()
    {
        if (fullscreenToggle.isOn == true)
        {
            isFullscreenInt = 1;
            isFullscreen = true;
        }
        else
            if (fullscreenToggle.isOn == false)
        {
            isFullscreenInt = 0;
            isFullscreen = false;
        }
        PlayerPrefs.SetInt("fullscreenToggle", isFullscreenInt);
        Screen.fullScreen = isFullscreen;
    }

    public void loadFullscreenToggle()
    {
        isFullscreenInt = PlayerPrefs.GetInt("fullscreenToggle");
        if (isFullscreenInt == 1)
        {
            fullscreenToggle.isOn = true;
            isFullscreen = true;
        }
        else
            if (isFullscreenInt == 0)
        {
            fullscreenToggle.isOn= false;
            isFullscreen = false;
        }    
    }

    public void loadResolution()
    {
        currentResolutionIndex = PlayerPrefs.GetInt("resolutionOption");
    }
}
