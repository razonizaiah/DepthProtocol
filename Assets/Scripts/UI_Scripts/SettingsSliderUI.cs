
///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     SettingsSliderUI.cs
//
//  Author:     Izaiah Razon
//  Created:    12/02/2026
//  Updated:    12/02/2026
//
//  Description:
//  Updates the displayed value of a reusable settings slider.
//
//  Notes:
//  - Supports customizable numerical formatting and suffixes.
//
///////////////////////////////////////////////////////////////////////////////

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsSliderUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text valueText;

    [Header("Display Settings")]
    [SerializeField] private string valueFormat = "0";
    [SerializeField] private string valueSuffix = "%";

    private void OnEnable()
    {
        if (slider == null)
        {
            return;
        }

        slider.onValueChanged.AddListener(UpdateValueText);
        UpdateValueText(slider.value);
    }

    private void OnDisable()
    {
        if (slider != null)
        {
            slider.onValueChanged.RemoveListener(UpdateValueText);
        }
    }

    public void SetValue(float value)
    {
        if (slider == null)
        {
            return;
        }

        slider.SetValueWithoutNotify(value);
        UpdateValueText(slider.value);
    }

    private void UpdateValueText(float value)
    {
        if (valueText != null)
        {
            valueText.text = value.ToString(valueFormat) + valueSuffix;
        }
    }
}
