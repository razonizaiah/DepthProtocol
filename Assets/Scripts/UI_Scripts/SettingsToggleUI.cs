///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     SettingsToggleUI.cs
//
//  Author:     Izaiah Razon
//  Created:    12/02/2026
//  Updated:    12/02/2026
//
//  Description:
//  Manages the visual state of a reusable settings toggle.
//
//  Notes:
//  - Updates the displayed text when the toggle changes.
//
///////////////////////////////////////////////////////////////////////////////

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsToggleUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Toggle toggle;
    [SerializeField] private TMP_Text stateText;

    [Header("Display Settings")]
    [SerializeField] private string onText = "ON";
    [SerializeField] private string offText = "OFF";

    public bool IsOn => toggle != null && toggle.isOn;

    private void OnEnable()
    {
        if (toggle == null)
            return;

        toggle.onValueChanged.AddListener(UpdateStateText);
        UpdateStateText(toggle.isOn);
    }

    private void OnDisable()
    {
        if (toggle != null)
            toggle.onValueChanged.RemoveListener(UpdateStateText);
    }

    public void SetValue(bool value)
    {
        if (toggle == null)
            return;

        toggle.SetIsOnWithoutNotify(value);
        UpdateStateText(value);
    }

    private void UpdateStateText(bool value)
    {
        if (stateText != null)
            stateText.text = value ? onText : offText;
    }
}