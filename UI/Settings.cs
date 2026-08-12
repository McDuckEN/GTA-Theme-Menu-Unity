using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class Settings : MonoBehaviour
{
    [Header("UI Components")]
    public Dropdown comGraphic;      // کیفیت گرافیک
    public Dropdown comResolution;   // رزولوشن
    public Toggle chkFullScreen;     // تمام صفحه
    public Slider trMasterVolume, trMusicVolume, trSFXVolume, trNPCVolume;  // ولوم‌ها
    public AudioMixer mainAudioMixer;

    private Resolution[] resolutions;

    void Awake()
    {
        // گرفتن رزولوشن‌ها
        resolutions = Screen.resolutions;
        List<string> options = new List<string>();

        if (resolutions.Length == 0)
        {
            // اگر رزولوشن‌ها خالی بود، چند رزولوشن پیش‌فرض اضافه کن
            options.Add("1920 x 1080");
            options.Add("1280 x 720");
            options.Add("1600 x 900");
        }
        else
        {
            for (int i = 0; i < resolutions.Length; i++)
            {
                string option = resolutions[i].width + " x " + resolutions[i].height;
                options.Add(option);
            }
        }

        // پر کردن Dropdown رزولوشن
        if (comResolution != null)
        {
            comResolution.ClearOptions();
            comResolution.AddOptions(options);
            comResolution.onValueChanged.AddListener(delegate { ChangeResolution(); });
        }

        // Listener کیفیت
        if (comGraphic != null)
            comGraphic.onValueChanged.AddListener(delegate { ChangeGraphic(); });

        // Listener Toggle FullScreen
        if (chkFullScreen != null)
            chkFullScreen.onValueChanged.AddListener(delegate { ChangeResolution(); });

        // Listener Sliderها
        if (trMasterVolume != null) trMasterVolume.onValueChanged.AddListener(delegate { ChangeMasterVolume(); });
        if (trMusicVolume != null) trMusicVolume.onValueChanged.AddListener(delegate { ChangeMusicVolume(); });
        if (trSFXVolume != null) trSFXVolume.onValueChanged.AddListener(delegate { ChangeSFXVolume(); });
        if (trNPCVolume != null) trNPCVolume.onValueChanged.AddListener(delegate { ChangeNPCVolume(); });

        LoadSettings();
    }

    // 🎧 Volume
    public void ChangeMasterVolume()
    {
        if (trMasterVolume == null) return;
        mainAudioMixer.SetFloat("MasterMix", trMasterVolume.value);
        PlayerPrefs.SetFloat("MasterVolume", trMasterVolume.value);
    }

    public void ChangeMusicVolume()
    {
        if (trMusicVolume == null) return;
        mainAudioMixer.SetFloat("MusicMix", trMusicVolume.value);
        PlayerPrefs.SetFloat("MusicVolume", trMusicVolume.value);
    }

    public void ChangeSFXVolume()
    {
        if (trSFXVolume == null) return;
        mainAudioMixer.SetFloat("SFXMix", trSFXVolume.value);
        PlayerPrefs.SetFloat("SFXVolume", trSFXVolume.value);
    }

    public void ChangeNPCVolume()
    {
        if (trNPCVolume == null) return;
        mainAudioMixer.SetFloat("NPCMix", trNPCVolume.value);
        PlayerPrefs.SetFloat("NPCVolume", trNPCVolume.value);
    }

    // 💡 Quality
    public void ChangeGraphic()
    {
        if (comGraphic == null) return;

        QualitySettings.SetQualityLevel(comGraphic.value);
        PlayerPrefs.SetInt("GraphicQuality", comGraphic.value);
    }

    // 🖥️ Resolution & FullScreen
    public void ChangeResolution()
    {
        if (comResolution == null || chkFullScreen == null) return;

        int resIndex = comResolution.value;
        Resolution resolution;
        if (resolutions.Length > 0 && resIndex < resolutions.Length)
            resolution = resolutions[resIndex];
        else
        {
            // اگر resolutions خالی بود، از پیش‌فرض‌ها استفاده کن
            switch (resIndex)
            {
                case 0: resolution = new Resolution { width = 1920, height = 1080 }; break;
                case 1: resolution = new Resolution { width = 1280, height = 720 }; break;
                default: resolution = new Resolution { width = 1600, height = 900 }; break;
            }
        }

        bool isFullScreen = chkFullScreen.isOn;

        Screen.SetResolution(resolution.width, resolution.height, isFullScreen);

        PlayerPrefs.SetInt("ResolutionIndex", resIndex);
        PlayerPrefs.SetInt("FullScreen", isFullScreen ? 1 : 0);
    }

    // 💾 Load Settings
    private void LoadSettings()
    {
        // Volume
        if (trMasterVolume != null) trMasterVolume.value = PlayerPrefs.GetFloat("MasterVolume", 0f);
        if (trMusicVolume != null) trMusicVolume.value = PlayerPrefs.GetFloat("MusicVolume", 0f);
        if (trSFXVolume != null) trSFXVolume.value = PlayerPrefs.GetFloat("SFXVolume", 0f);
        if (trNPCVolume != null) trNPCVolume.value = PlayerPrefs.GetFloat("NPCVolume", 0f);

        mainAudioMixer.SetFloat("MasterMix", trMasterVolume.value);
        mainAudioMixer.SetFloat("MusicMix", trMusicVolume.value);
        mainAudioMixer.SetFloat("SFXMix", trSFXVolume.value);
        mainAudioMixer.SetFloat("NPCMix", trNPCVolume.value);

        // Quality
        int quality = PlayerPrefs.GetInt("GraphicQuality", QualitySettings.names.Length - 1);
        if (comGraphic != null)
        {
            comGraphic.value = quality;
            QualitySettings.SetQualityLevel(quality);
        }

        // Resolution & FullScreen
        int resIndex = PlayerPrefs.GetInt("ResolutionIndex", 0);
        bool isFullScreen = PlayerPrefs.GetInt("FullScreen", 1) == 1;

        if (chkFullScreen != null) chkFullScreen.isOn = isFullScreen;

        if (comResolution != null)
        {
            comResolution.value = resIndex;
        }

        // اعمال رزولوشن واقعی
        ChangeResolution();
    }

    // 🖱️ Buttons
    public void btnSaveSettings_Clicked()
    {
        PlayerPrefs.Save();
        Debug.Log("✅ Settings Saved!");
        SceneManager.LoadScene("Level_00");
    }

    public void btnResetSettings_Clicked()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("⚙️ Settings Reset to Default");
        SceneManager.LoadScene("Level_00");
    }
}
