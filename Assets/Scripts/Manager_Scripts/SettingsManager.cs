
///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     SettingsManager.cs
//
//  Author:     Izaiah Razon
//  Created:    12/02/2026
//  Updated:    12/02/2026
//
//  Description:
//  Manages global game settings and persistent player preferences.
//
//  Notes:
//  - Persists between scene transitions.
//  - Uses PlayerPrefs to store settings.
//  - Converts volume percentages to mixer attenuation.
//  - Applies display changes separately from audio previews.
//
///////////////////////////////////////////////////////////////////////////////

using UnityEngine;
using UnityEngine.Audio;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    [Header("Audio References")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Default Audio Settings")]
    [SerializeField] private float defaultMasterVolume = 100f;
    [SerializeField] private float defaultMusicVolume = 100f;
    [SerializeField] private float defaultSFXVolume = 100f;

    [Header("Default Control Settings")]
    [SerializeField] private float defaultMouseSensitivity = 1f;
    [SerializeField] private bool defaultInvertYAxis = false;

    [Header("Default Display Settings")]
    [SerializeField] private bool defaultVSync = false;
    [SerializeField] private int defaultFPSLimit = 60;

    public int DisplayMode { get; private set; } = 1;
    public int ResolutionWidth { get; private set; }
    public int ResolutionHeight { get; private set; }
    public bool VSync { get; private set; }
    public int FPSLimit { get; private set; }

    public float MouseSensitivity { get; private set; } = 1f;
    public bool InvertYAxis { get; private set; }

    public float MasterVolume { get; private set; }
    public float MusicVolume { get; private set; }
    public float SFXVolume { get; private set; }

    private const string MasterVolumeKey = "MasterVolume";
    private const string MusicVolumeKey = "MusicVolume";
    private const string SFXVolumeKey = "SFXVolume";

    private const string MouseSensitivityKey = "MouseSensitivity";
    private const string InvertYAxisKey = "InvertYAxis";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        LoadSettings();
        ApplyDisplaySettings();
    }

    public void LoadSettings()
    {
        MasterVolume = PlayerPrefs.GetFloat(
            MasterVolumeKey, defaultMasterVolume);

        MusicVolume = PlayerPrefs.GetFloat(
            MusicVolumeKey, defaultMusicVolume);

        SFXVolume = PlayerPrefs.GetFloat(
            SFXVolumeKey, defaultSFXVolume);

        MouseSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(
            MouseSensitivityKey, defaultMouseSensitivity), 0.1f, 3f);

        InvertYAxis = PlayerPrefs.GetInt(
            InvertYAxisKey, defaultInvertYAxis ? 1 : 0) != 0;

        SetDisplaySettings(
            PlayerPrefs.GetInt("DisplayMode", 1),
            PlayerPrefs.GetInt("ResolutionWidth", Screen.currentResolution.width),
            PlayerPrefs.GetInt("ResolutionHeight", Screen.currentResolution.height),
            PlayerPrefs.GetInt("VSync", defaultVSync ? 1 : 0) != 0,
            PlayerPrefs.GetInt("FPSLimit", defaultFPSLimit));

        ApplySettings();
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetFloat(MasterVolumeKey, MasterVolume);
        PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);
        PlayerPrefs.SetFloat(SFXVolumeKey, SFXVolume);

        PlayerPrefs.SetFloat(MouseSensitivityKey, MouseSensitivity);
        PlayerPrefs.SetInt(InvertYAxisKey, InvertYAxis ? 1 : 0);

        PlayerPrefs.SetInt("DisplayMode", DisplayMode);
        PlayerPrefs.SetInt("ResolutionWidth", ResolutionWidth);
        PlayerPrefs.SetInt("ResolutionHeight", ResolutionHeight);
        PlayerPrefs.SetInt("VSync", VSync ? 1 : 0);
        PlayerPrefs.SetInt("FPSLimit", FPSLimit);

        PlayerPrefs.Save();
    }

    public void ApplySettings()
    {
        ApplyVolume("MasterVolume", MasterVolume);
        ApplyVolume("MusicVolume", MusicVolume);
        ApplyVolume("SFXVolume", SFXVolume);
    }

    public void ResetDefaults()
    {
        MasterVolume = defaultMasterVolume;
        MusicVolume = defaultMusicVolume;
        SFXVolume = defaultSFXVolume;
        MouseSensitivity = Mathf.Clamp(defaultMouseSensitivity, 0.1f, 3f);
        InvertYAxis = defaultInvertYAxis;
        SetDisplaySettings(1, Screen.currentResolution.width,
            Screen.currentResolution.height, defaultVSync, defaultFPSLimit);

        ApplySettings();
    }

    public void SetMasterVolume(float value)
    {
        MasterVolume = Mathf.Clamp(value, 0f, 100f);
        ApplyVolume("MasterVolume", MasterVolume);
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp(value, 0f, 100f);
        ApplyVolume("MusicVolume", MusicVolume);
    }

    public void SetSFXVolume(float value)
    {
        SFXVolume = Mathf.Clamp(value, 0f, 100f);
        ApplyVolume("SFXVolume", SFXVolume);
    }

    public void SetMouseSensitivity(float value)
    {
        MouseSensitivity = Mathf.Clamp(value, 0.1f, 3f);
    }

    public void SetInvertYAxis(bool value)
    {
        InvertYAxis = value;
    }

    public void SetDisplaySettings(int mode, int width, int height,
        bool vSync, int fpsLimit)
    {
        DisplayMode = Mathf.Clamp(mode, 0, 2);
        ResolutionWidth = width > 0 ? width : Screen.currentResolution.width;
        ResolutionHeight = height > 0 ? height : Screen.currentResolution.height;
        VSync = vSync;
        FPSLimit = fpsLimit == 30 || fpsLimit == 60 || fpsLimit == 120 ||
            fpsLimit == 144 || fpsLimit == -1 ? fpsLimit : 60;
    }

    public void ApplyDisplaySettings()
    {
        QualitySettings.vSyncCount = VSync ? 1 : 0;
        Application.targetFrameRate = VSync ? -1 : FPSLimit;

#if !UNITY_EDITOR
        FullScreenMode mode = FullScreenMode.FullScreenWindow;
        if (DisplayMode == 2)
            mode = FullScreenMode.Windowed;
#if UNITY_STANDALONE_WIN
        else if (DisplayMode == 0)
            mode = FullScreenMode.ExclusiveFullScreen;
#endif
        Screen.SetResolution(ResolutionWidth, ResolutionHeight, mode);
#endif
    }

    private void ApplyVolume(string parameter, float value)
    {
        if (audioMixer == null)
        {
            Debug.LogWarning("Audio Mixer has not been assigned.");
            return;
        }

        float normalizedVolume = Mathf.Clamp01(value / 100f);

        float decibels = normalizedVolume <= 0f
            ? -80f
            : Mathf.Log10(normalizedVolume) * 20f;

        if (!audioMixer.SetFloat(parameter, decibels))
        {
            Debug.LogWarning(
                $"Audio Mixer parameter not found: {parameter}");
        }
    }
}
