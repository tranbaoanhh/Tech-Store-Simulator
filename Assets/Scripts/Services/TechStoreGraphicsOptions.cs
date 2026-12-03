using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>Persistent PC graphics options shared by the main menu and pause settings.</summary>
public static class TechStoreGraphicsOptions
{
    const string QualityKey = "Graphics.Quality";
    const string AaKey = "Graphics.AA";
    const string VsyncKey = "Graphics.VSync";
    const string FpsKey = "Graphics.FPS";
    const string WidthKey = "Graphics.Width";
    const string HeightKey = "Graphics.Height";
    const string DisplayKey = "Graphics.DisplayMode";

    static readonly Vector2Int[] CommonResolutions =
    {
        new Vector2Int(1280, 720), new Vector2Int(1600, 900),
        new Vector2Int(1920, 1080), new Vector2Int(2560, 1440),
        new Vector2Int(3840, 2160)
    };
    static readonly int[] FrameRateOptions = { 30, 60, 90, 120, 144, -1 };
    static readonly string[] FrameRateLabels = { "30 FPS", "60 FPS", "90 FPS", "120 FPS", "144 FPS", "Unlimited" };

    public static int Quality => Mathf.Clamp(PlayerPrefs.GetInt(QualityKey, Mathf.Max(0, QualitySettings.names.Length - 1)), 0, 2);
    public static int AntiAliasing => Mathf.Clamp(PlayerPrefs.GetInt(AaKey, Quality == 0 ? 1 : 2), 0, 3);
    public static int VSync => PlayerPrefs.GetInt(VsyncKey, 1) == 0 ? 0 : 1;
    public static int FrameRate => Mathf.Clamp(PlayerPrefs.GetInt(FpsKey, 1), 0, FrameRateOptions.Length - 1);
    public static int DisplayMode => Mathf.Clamp(PlayerPrefs.GetInt(DisplayKey, (int)FullScreenMode.FullScreenWindow), 0, 2);

    public static void ApplySaved()
    {
        ApplyQuality(Quality, false);
        QualitySettings.vSyncCount = VSync;
        Application.targetFrameRate = FrameRateOptions[FrameRate];
        ApplyAntiAliasing(AntiAliasing);
        if (PlayerPrefs.HasKey(WidthKey) && PlayerPrefs.HasKey(HeightKey))
            Screen.SetResolution(PlayerPrefs.GetInt(WidthKey), PlayerPrefs.GetInt(HeightKey), ToFullScreenMode(DisplayMode));
        else
            Screen.fullScreenMode = ToFullScreenMode(DisplayMode);
    }

    public static void ApplyQuality(int preset, bool save = true)
    {
        preset = Mathf.Clamp(preset, 0, 2);
        if (QualitySettings.names.Length > preset) QualitySettings.SetQualityLevel(preset, true);
        // Quality-level overrides keep shadow cost and LOD work bounded on lower presets.
        QualitySettings.shadowDistance = preset == 0 ? 25f : preset == 1 ? 40f : 55f;
        QualitySettings.shadowResolution = preset == 0 ? UnityEngine.ShadowResolution.Low : preset == 1 ? UnityEngine.ShadowResolution.Medium : UnityEngine.ShadowResolution.High;
        QualitySettings.lodBias = preset == 0 ? 1f : preset == 1 ? 1.5f : 2f;
        if (save) { PlayerPrefs.SetInt(QualityKey, preset); PlayerPrefs.Save(); }
        ApplyAntiAliasing(AntiAliasing, false);
    }

    public static void ApplyAntiAliasing(int mode, bool save = true)
    {
        mode = Mathf.Clamp(mode, 0, 3);
        var aa = (AntialiasingMode)mode;
        foreach (var camera in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            var data = camera.GetUniversalAdditionalCameraData();
            data.antialiasing = aa;
            if (aa == AntialiasingMode.SubpixelMorphologicalAntiAliasing)
                data.antialiasingQuality = Quality < 2 ? AntialiasingQuality.Medium : AntialiasingQuality.High;
            data.stopNaN = true;
        }
        if (save) { PlayerPrefs.SetInt(AaKey, mode); PlayerPrefs.Save(); }
    }

    public static void ApplyVSync(int enabled)
    {
        PlayerPrefs.SetInt(VsyncKey, enabled == 0 ? 0 : 1);
        QualitySettings.vSyncCount = VSync;
        PlayerPrefs.Save();
    }

    public static void ApplyFrameRate(int index)
    {
        PlayerPrefs.SetInt(FpsKey, Mathf.Clamp(index, 0, FrameRateOptions.Length - 1));
        Application.targetFrameRate = FrameRateOptions[FrameRate];
        PlayerPrefs.Save();
    }

    public static void ApplyResolution(Vector2Int size)
    {
        PlayerPrefs.SetInt(WidthKey, size.x);
        PlayerPrefs.SetInt(HeightKey, size.y);
        Screen.SetResolution(size.x, size.y, ToFullScreenMode(DisplayMode));
        PlayerPrefs.Save();
    }

    public static void ApplyDisplayMode(int mode)
    {
        mode = Mathf.Clamp(mode, 0, 2);
        PlayerPrefs.SetInt(DisplayKey, mode);
        Screen.fullScreenMode = ToFullScreenMode(mode);
        if (PlayerPrefs.HasKey(WidthKey) && PlayerPrefs.HasKey(HeightKey))
            Screen.SetResolution(PlayerPrefs.GetInt(WidthKey), PlayerPrefs.GetInt(HeightKey), ToFullScreenMode(mode));
        PlayerPrefs.Save();
    }

    static FullScreenMode ToFullScreenMode(int mode) => mode == 0 ? FullScreenMode.Windowed : mode == 1 ? FullScreenMode.FullScreenWindow : FullScreenMode.ExclusiveFullScreen;

    public static string QualityLabel(int preset) => preset == 0 ? "Low" : preset == 1 ? "Medium" : "High";
    public static string AntiAliasingLabel(int mode) => mode == 0 ? "Off" : mode == 1 ? "FXAA" : mode == 2 ? (Quality == 2 ? "SMAA High" : "SMAA Medium") : "TAA";
    public static string DisplayModeLabel(int mode) => mode == 0 ? "Windowed" : mode == 1 ? "Borderless" : "Fullscreen";
    public static string FrameRateLabel(int index) => FrameRateLabels[Mathf.Clamp(index, 0, FrameRateLabels.Length - 1)];

    public static Vector2Int[] AvailableResolutions()
    {
        var supported = Screen.resolutions.Select(r => new Vector2Int(r.width, r.height)).ToArray();
        return CommonResolutions.Where(r => supported.Contains(r)).Distinct().ToArray();
    }
}
