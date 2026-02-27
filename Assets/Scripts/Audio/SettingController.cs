using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingController : MonoBehaviour
{
    public Slider _themeSlider, _sfxSlider;
    public Toggle _themeToggle, _sfxToggle;
    bool valueChanged;

    Resolution[] resolutions;
    public Dropdown resolutionDropdown;
    private void Awake()
    {
        _themeSlider.value = AudioManager.Instance.themeSource.volume / .3f;
        _sfxSlider.value = AudioManager.Instance.sfxSource.volume / .3f;
        valueChanged = false;
        _themeToggle.isOn = !AudioManager.Instance.themeSource.mute;
        _sfxToggle.isOn = !AudioManager.Instance.sfxSource.mute;
        valueChanged = true;
    }

    private void Start()
    {
        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();

        int currentResolutionIndex = 0;
        for (int i = 0; i< resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height;
            options.Add(option);
            Debug.Log(option);
            if (resolutions[i].width == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height) 
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();
    }
    public void ToggleTheme()
    {
        if (!valueChanged) { return; }
        AudioManager.Instance.ToggleTheme();
    }

    public void ToggleSound()
    {
        if (!valueChanged) { return; }
        AudioManager.Instance.ToggleSound();
    }

    public void ThemeVolume()
    {
        AudioManager.Instance.ThemeVolume(_themeSlider.value * 0.3f);
    }

    public void SoundVolume()
    {
        AudioManager.Instance.CombatVolume(_sfxSlider.value * .3f);
        AudioManager.Instance.SoundVolume(_sfxSlider.value * .3f);
        AudioManager.Instance.GunVolume(_sfxSlider.value * .3f);
    }

    public void SetFullScreen(bool isFullScreen)
    {
        Screen.fullScreen = isFullScreen;
    }

    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }
}
