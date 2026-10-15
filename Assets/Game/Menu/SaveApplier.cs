using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering.Universal;

public class SettingsApplier : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private ScriptableRendererData rendererData;
    [SerializeField] private string vhsFeatureName = "Vhs";

    private static SettingsApplier instance;

    private void Awake()
    {
        if (instance != null) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // Volume
        float volume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f);

        // V-Sync
        QualitySettings.vSyncCount = PlayerPrefs.GetInt("VSync", 1) == 1 ? 1 : 0;

        // Fullscreen + resolution
        bool fullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        var mode = fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        if (PlayerPrefs.HasKey("ResWidth"))
            Screen.SetResolution(PlayerPrefs.GetInt("ResWidth"), PlayerPrefs.GetInt("ResHeight"), mode);
        else
            Screen.fullScreenMode = mode;

        // VHS
        bool vhs = PlayerPrefs.GetInt("VHS", 1) == 1;
        foreach (var f in rendererData.rendererFeatures)
            if (f != null && f.name == vhsFeatureName) { f.SetActive(vhs); break; }
    }
}