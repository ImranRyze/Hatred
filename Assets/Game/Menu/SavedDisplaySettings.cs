using UnityEngine;

public static class SavedDisplaySettings
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Apply()
    {
        bool fullscreen = PlayerPrefs.GetInt("Fullscreen", Screen.fullScreen ? 1 : 0) == 1;
        int w = PlayerPrefs.GetInt("ResWidth", Screen.currentResolution.width);
        int h = PlayerPrefs.GetInt("ResHeight", Screen.currentResolution.height);

        Screen.SetResolution(w, h,
            fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);

        QualitySettings.vSyncCount = PlayerPrefs.GetInt("VSync", QualitySettings.vSyncCount > 0 ? 1 : 0);
    }
}