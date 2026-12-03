
///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     SettingsPanelUI.cs
//
//  Author:     Izaiah Razon
//  Created:    12/02/2026
//  Updated:    12/02/2026
//
//  Description:
//  Handles settings menu navigation and user interaction.
//
//  Notes:
//  - Communicates with SettingsManager.
//  - Supports live audio previews.
//  - Discards unapplied changes when closed.
//
///////////////////////////////////////////////////////////////////////////////

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class SettingsPanelUI : MonoBehaviour
{
    [Header("Category Panels")]
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private GameObject displayPanel;
    [SerializeField] private GameObject graphicsPanel;

    [Header("Audio Sliders")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;

    [Header("Control Settings")]
    [SerializeField] private Slider mouseSensitivitySlider;
    [SerializeField] private SettingsToggleUI invertYAxisToggle;

    [Header("Display Settings")]
    [SerializeField] private TMP_Dropdown displayModeDropdown;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private SettingsToggleUI vSyncToggle;
    [SerializeField] private TMP_Dropdown fpsLimitDropdown;

    [Header("Graphics Settings")]
    [SerializeField] private TMP_Dropdown qualityPresetDropdown;
    [SerializeField] private TMP_Dropdown textureQualityDropdown;
    [SerializeField] private TMP_Dropdown shadowQualityDropdown;
    [SerializeField] private TMP_Dropdown antiAliasingDropdown;
    [SerializeField] private Slider renderScaleSlider;

    private readonly List<Vector2Int> resolutions = new List<Vector2Int>();
    private readonly int[] fpsLimits = { 30, 60, 120, 144, -1 };
    private SettingsManager settingsManager;

    public void Open()
    {
        settingsManager = SettingsManager.Instance;

        if (settingsManager == null)
        {
            Debug.LogWarning("SettingsManager is not available.");
            return;
        }

        settingsManager.LoadSettings();
        RefreshUI();
        ShowAudio();
        gameObject.SetActive(true);
    }

    public void Close()
    {
        if (settingsManager != null)
        {
            settingsManager.LoadSettings();
        }

        gameObject.SetActive(false);
    }

    public void Apply()
    {
        if (settingsManager != null)
        {
            if (masterVolumeSlider != null)
                settingsManager.SetMasterVolume(masterVolumeSlider.value);
            if (musicVolumeSlider != null)
                settingsManager.SetMusicVolume(musicVolumeSlider.value);
            if (sfxVolumeSlider != null)
                settingsManager.SetSFXVolume(sfxVolumeSlider.value);
            if (mouseSensitivitySlider != null)
                settingsManager.SetMouseSensitivity(mouseSensitivitySlider.value);
            if (invertYAxisToggle != null)
                settingsManager.SetInvertYAxis(invertYAxisToggle.IsOn);

            if (displayModeDropdown != null && resolutionDropdown != null &&
                vSyncToggle != null && fpsLimitDropdown != null &&
                resolutions.Count > 0)
            {
                Vector2Int resolution = resolutions[resolutionDropdown.value];
                settingsManager.SetDisplaySettings(displayModeDropdown.value,
                    resolution.x, resolution.y, vSyncToggle.IsOn,
                    fpsLimits[Mathf.Clamp(fpsLimitDropdown.value, 0, fpsLimits.Length - 1)]);
                settingsManager.ApplyDisplaySettings();
            }
            else
            {
                Debug.LogWarning("Display settings references are incomplete.");
            }

            if (HasGraphicsReferences())
            {
                settingsManager.SetGraphicsSettings(textureQualityDropdown.value,
                    shadowQualityDropdown.value, antiAliasingDropdown.value,
                    Mathf.RoundToInt(renderScaleSlider.value));
                settingsManager.ApplyGraphicsSettings();
            }
            settingsManager.SaveSettings();
            RefreshUI();
        }
    }

    public void ResetDefaults()
    {
        if (settingsManager != null)
        {
            settingsManager.ResetDefaults();
            RefreshUI();
        }
    }

    public void ShowAudio()
    {
        ShowCategory(audioPanel);
    }

    public void ShowControls()
    {
        ShowCategory(controlsPanel);
    }

    public void ShowDisplay()
    {
        ShowCategory(displayPanel);
    }

    public void ShowGraphics()
    {
        ShowCategory(graphicsPanel);
    }

    public void OnMasterVolumeChanged(float value)
    {
        if (settingsManager != null)
        {
            settingsManager.SetMasterVolume(value);
        }
    }

    public void OnMusicVolumeChanged(float value)
    {
        if (settingsManager != null)
        {
            settingsManager.SetMusicVolume(value);
        }
    }

    public void OnSFXVolumeChanged(float value)
    {
        if (settingsManager != null)
        {
            settingsManager.SetSFXVolume(value);
        }
    }

    public void OnMouseSensitivityChanged(float value)
    {
        if (settingsManager != null)
        {
            settingsManager.SetMouseSensitivity(value);
        }
    }

    public void OnInvertYAxisChanged(bool value)
    {
        if (settingsManager != null)
        {
            settingsManager.SetInvertYAxis(value);
        }
    }

    public void OnVSyncChanged(bool value)
    {
        if (fpsLimitDropdown != null)
            fpsLimitDropdown.interactable = !value;
    }

    private bool HasGraphicsReferences()
    {
        return qualityPresetDropdown != null && textureQualityDropdown != null &&
            shadowQualityDropdown != null && antiAliasingDropdown != null &&
            renderScaleSlider != null;
    }

    public void OnQualityPresetChanged(int value)
    {
        if (!HasGraphicsReferences() || value < 0 || value > 3)
            return;

        Vector4 preset = SettingsManager.GetGraphicsPreset(value);
        SetGraphicsUI((int)preset.x, (int)preset.y, (int)preset.z, (int)preset.w);
    }

    public void OnGraphicsDropdownChanged(int value)
    {
        RefreshPreset();
    }

    public void OnRenderScaleChanged(float value)
    {
        RefreshPreset();
    }

    private void RefreshPreset()
    {
        if (!HasGraphicsReferences())
            return;

        int match = 4;
        for (int i = 0; i < 4; i++)
        {
            Vector4 preset = SettingsManager.GetGraphicsPreset(i);
            if (textureQualityDropdown.value == (int)preset.x &&
                shadowQualityDropdown.value == (int)preset.y &&
                antiAliasingDropdown.value == (int)preset.z &&
                Mathf.RoundToInt(renderScaleSlider.value) == (int)preset.w)
            {
                match = i;
                break;
            }
        }
        qualityPresetDropdown.SetValueWithoutNotify(match);
        qualityPresetDropdown.RefreshShownValue();
    }

    private void SetGraphicsUI(int textures, int shadows, int aa, int scale)
    {
        textureQualityDropdown.SetValueWithoutNotify(textures);
        shadowQualityDropdown.SetValueWithoutNotify(shadows);
        antiAliasingDropdown.SetValueWithoutNotify(aa);
        textureQualityDropdown.RefreshShownValue();
        shadowQualityDropdown.RefreshShownValue();
        antiAliasingDropdown.RefreshShownValue();
        RefreshSlider(renderScaleSlider, scale);
        RefreshPreset();
    }

    private void RefreshGraphicsUI()
    {
        if (!HasGraphicsReferences())
        {
            Debug.LogWarning("Graphics settings references are incomplete.");
            return;
        }
        SetGraphicsUI(settingsManager.TextureQuality, settingsManager.ShadowQuality,
            settingsManager.AntiAliasing, settingsManager.RenderScale);
    }

    private void RefreshDisplayUI()
    {
        if (displayModeDropdown == null || resolutionDropdown == null ||
            vSyncToggle == null || fpsLimitDropdown == null)
        {
            Debug.LogWarning("Display settings references are incomplete.");
            return;
        }

        displayModeDropdown.ClearOptions();
#if UNITY_STANDALONE_WIN
        displayModeDropdown.AddOptions(new List<string> { "FULLSCREEN", "BORDERLESS", "WINDOWED" });
#else
        displayModeDropdown.AddOptions(new List<string> { "FULLSCREEN*", "BORDERLESS", "WINDOWED" });
#endif
        displayModeDropdown.SetValueWithoutNotify(settingsManager.DisplayMode);
        displayModeDropdown.RefreshShownValue();

        resolutions.Clear();
        foreach (Resolution resolution in Screen.resolutions)
        {
            Vector2Int size = new Vector2Int(resolution.width, resolution.height);
            if (!resolutions.Contains(size))
                resolutions.Add(size);
        }

        Vector2Int current = new Vector2Int(Screen.currentResolution.width,
            Screen.currentResolution.height);
        if (!resolutions.Contains(current))
            resolutions.Add(current);

        resolutions.Sort((a, b) => a.x == b.x ? b.y.CompareTo(a.y) : b.x.CompareTo(a.x));
        Vector2Int saved = new Vector2Int(settingsManager.ResolutionWidth,
            settingsManager.ResolutionHeight);
        int index = resolutions.IndexOf(saved);
        if (index < 0)
            index = resolutions.IndexOf(current);

        List<string> options = new List<string>();
        foreach (Vector2Int size in resolutions)
            options.Add($"{size.x} x {size.y}");
        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.SetValueWithoutNotify(index);
        resolutionDropdown.RefreshShownValue();

        fpsLimitDropdown.ClearOptions();
        fpsLimitDropdown.AddOptions(new List<string> { "30 FPS", "60 FPS", "120 FPS", "144 FPS", "UNLIMITED" });
        int fpsIndex = System.Array.IndexOf(fpsLimits, settingsManager.FPSLimit);
        fpsLimitDropdown.SetValueWithoutNotify(fpsIndex < 0 ? 1 : fpsIndex);
        fpsLimitDropdown.RefreshShownValue();
        vSyncToggle.SetValue(settingsManager.VSync);
        OnVSyncChanged(settingsManager.VSync);
    }

    private void ShowCategory(GameObject selectedPanel)
    {
        audioPanel.SetActive(selectedPanel == audioPanel);
        controlsPanel.SetActive(selectedPanel == controlsPanel);
        displayPanel.SetActive(selectedPanel == displayPanel);
        graphicsPanel.SetActive(selectedPanel == graphicsPanel);
    }

    private void RefreshUI()
    {
        RefreshDisplayUI();
        RefreshGraphicsUI();
        RefreshSlider(masterVolumeSlider, settingsManager.MasterVolume);
        RefreshSlider(musicVolumeSlider, settingsManager.MusicVolume);
        RefreshSlider(sfxVolumeSlider, settingsManager.SFXVolume);
        RefreshSlider(mouseSensitivitySlider, settingsManager.MouseSensitivity);

        if (invertYAxisToggle != null)
        {
            invertYAxisToggle.SetValue(settingsManager.InvertYAxis);
        }
        else
        {
            Debug.LogWarning("Invert Y Axis Toggle has not been assigned.");
        }
    }

    private void RefreshSlider(Slider slider, float value)
    {
        if (slider == null)
        {
            Debug.LogWarning("A settings slider has not been assigned.");
            return;
        }

        SettingsSliderUI sliderUI = slider.GetComponentInParent<SettingsSliderUI>(true);

        if (sliderUI != null)
        {
            sliderUI.SetValue(value);
        }
        else
        {
            slider.SetValueWithoutNotify(value);
        }
    }
}
