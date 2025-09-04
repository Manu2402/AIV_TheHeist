using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    private const int savingTime = 2;

    [SerializeField]
    private CinemachineVirtualCamera settingsCamera;
    [SerializeField]
    private CinemachineVirtualCamera cameraBase;
    [SerializeField]
    private TMP_Text volumeTextValue;
    [SerializeField]
    private Slider volumeSlider;
    [SerializeField]
    private GameObject confirmationPrompt;

    //Graphic Settings
    private int _qualityLevel;
    private bool _isFullScreen;

    //resolution Dropdown
    [SerializeField]
    private TMP_Dropdown resolutionDropdown;

    private Resolution[] resolutions;

    [SerializeField]
    private TMP_Dropdown qualityDropdown;
    [SerializeField] 
    private Toggle toggle;

    private void Start()
    {
        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();

        List<string> options = new();

        for (int i = 0; i < resolutions.Length; i++)
        {
            float currentRefreshRate = (float)resolutions[i].refreshRateRatio.value;
            int roundedRefreshRate = (int)Mathf.Round(currentRefreshRate);
            string option = resolutions[i].width + " x " + resolutions[i].height + " | " + roundedRefreshRate;

            options.Add(option);
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = PlayerPrefs.GetInt("resolutionIndex");
        resolutionDropdown.RefreshShownValue();

        ApplyBack();
    }

    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
        resolutionDropdown.value = resolutionIndex;
        PlayerPrefs.SetInt("resolutionIndex", resolutionIndex);

        PlayerPrefs.Save();
    }

    public void PlayGame()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        SceneManager.LoadScene("LobbyScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        volumeSlider.value = volume;
        volumeTextValue.text = volume.ToString("0.0");
    }

    public void Apply()
    {
        PlayerPrefs.SetFloat("mastersettings", AudioListener.volume);
        StartCoroutine(ConfirmationBox());

        PlayerPrefs.SetInt("masterquality", _qualityLevel);
        QualitySettings.SetQualityLevel(_qualityLevel);

        PlayerPrefs.SetInt("FullScreen", (_isFullScreen ? 1 : 0));
        Screen.fullScreen = _isFullScreen;

        PlayerPrefs.Save();
    }

    public void ApplyBack()
    {
        SetVolume(PlayerPrefs.GetFloat("mastersettings"));
        SetQuality(PlayerPrefs.GetInt("masterquality"));
        SetFullScreen(PlayerPrefs.GetInt("FullScreen") != 0);
        
        toggle.isOn = _isFullScreen;
    }

    public IEnumerator ConfirmationBox()
    {
        confirmationPrompt.SetActive(true);
        yield return new WaitForSeconds(savingTime);
        confirmationPrompt.SetActive(false);
    }

    public void SetFullScreen(bool isFullScreen)
    {
        _isFullScreen = isFullScreen;
    }

    public void SetQuality(int qualityIndex)
    {
        _qualityLevel = qualityIndex;
        qualityDropdown.value = _qualityLevel;
    }
    
}
