using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class SettingsScript : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Toggle vsyncToggle;
    [SerializeField] private Slider sensitivitySlider;

    private const string SensitivityKey = "Sensitivity";
    [SerializeField] private Toggle vhsToggle;
    [SerializeField] private ScriptableRendererData rendererData; // your URP Renderer asset
    [SerializeField] private string vhsFeatureName = "Vhs";

    private const string VhsKey = "VHS";


    private Resolution[] resolutions;
    private List<Resolution> filteredResolutions = new List<Resolution>();

    private const string VolumeKey = "MasterVolume";
    private const string ResolutionKey = "ResolutionIndex";
    private const string FullscreenKey = "Fullscreen";
    private const string VSyncKey = "VSync";


    private void Start()
    {
        SetupResolutions();
        LoadSettings();
        vhsToggle.onValueChanged.AddListener(SetVhs);
        volumeSlider.onValueChanged.AddListener(SetVolume);
        resolutionDropdown.onValueChanged.AddListener(SetResolution);
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
        vsyncToggle.onValueChanged.AddListener(SetVSync);

        sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
    }
    public void SetSensitivity(float value)
    {
        PlayerPrefs.SetFloat(SensitivityKey, value);

        SimpleController player = FindFirstObjectByType<SimpleController>();
        if (player != null)
            player.ReloadSensitivity();
    }

    private void SetupResolutions()
    {
        resolutions = Screen.resolutions;
        filteredResolutions.Clear();
        resolutionDropdown.ClearOptions();

        var options = new List<string>();
        int currentIndex = 0;

        // Keep only one entry per width/height (skip duplicate refresh rates)
        for (int i = 0; i < resolutions.Length; i++)
        {
            Resolution r = resolutions[i];
            string label = r.width + " x " + r.height;

            if (options.Contains(label)) continue;

            options.Add(label);
            filteredResolutions.Add(r);

            if (r.width == Screen.currentResolution.width &&
                r.height == Screen.currentResolution.height)
            {
                currentIndex = filteredResolutions.Count - 1;
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentIndex;
        resolutionDropdown.RefreshShownValue();
    }

    private void LoadSettings()
    {
        // VHS effect
        bool vhs = PlayerPrefs.GetInt(VhsKey, 1) == 1; // default on
        vhsToggle.SetIsOnWithoutNotify(vhs);
        ApplyVhs(vhs);

        float sens = PlayerPrefs.GetFloat(SensitivityKey, 100f);
        sensitivitySlider.SetValueWithoutNotify(sens);
        // Volume
        float volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        volumeSlider.SetValueWithoutNotify(volume);
        ApplyVolume(volume);

        // Fullscreen
        bool fullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
        fullscreenToggle.SetIsOnWithoutNotify(fullscreen);

        // Resolution
        // Resolution
        int savedW = PlayerPrefs.GetInt("ResWidth", Screen.width);
        int savedH = PlayerPrefs.GetInt("ResHeight", Screen.height);

        int resIndex = filteredResolutions.FindIndex(r => r.width == savedW && r.height == savedH);
        if (resIndex < 0) resIndex = resolutionDropdown.value; // fallback: current resolution

        resolutionDropdown.SetValueWithoutNotify(resIndex);
        resolutionDropdown.RefreshShownValue();

        Resolution res = filteredResolutions[resIndex];
        Screen.SetResolution(res.width, res.height,
            fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);

        // VSync
        bool vsync = PlayerPrefs.GetInt(VSyncKey, QualitySettings.vSyncCount > 0 ? 1 : 0) == 1;
        vsyncToggle.SetIsOnWithoutNotify(vsync);
        QualitySettings.vSyncCount = vsync ? 1 : 0;
    }

    public void SetVolume(float value)
    {
        ApplyVolume(value);
        PlayerPrefs.SetFloat(VolumeKey, value);
    }

    private void ApplyVolume(float value)
    {
        // Slider is linear (0-1), mixer wants decibels (logarithmic)
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f);
    }

    public void SetResolution(int index)
    {
        Resolution res = filteredResolutions[index];
        Screen.SetResolution(res.width, res.height, Screen.fullScreenMode);

        PlayerPrefs.SetInt("ResWidth", res.width);
        PlayerPrefs.SetInt("ResHeight", res.height);
        PlayerPrefs.Save();
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreenMode = isFullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        PlayerPrefs.SetInt(FullscreenKey, isFullscreen ? 1 : 0);
    }

    public void SetVSync(bool enabled)
    {
        QualitySettings.vSyncCount = enabled ? 1 : 0;
        PlayerPrefs.SetInt(VSyncKey, enabled ? 1 : 0);
    }
    public void SetVhs(bool enabled)
    {
        ApplyVhs(enabled);
        PlayerPrefs.SetInt(VhsKey, enabled ? 1 : 0);
    }

    private void ApplyVhs(bool enabled)
    {
        foreach (var feature in rendererData.rendererFeatures)
        {
            if (feature != null && feature.name == vhsFeatureName)
            {
                feature.SetActive(enabled);
                break;
            }
        }
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }
}