///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     SaveSlotUI.cs
//
//  Author:     Izaiah Razon
//  Created:    12/04/2026
//  Updated:    12/04/2026
//
//  Description:
//  Displays save slot information and handles slot selection.
//
//  Notes:
//  - Used by the SaveSlotPanelUI to display individual save slots.
//  - Does not directly save, load, or delete game data.
//
///////////////////////////////////////////////////////////////////////////////

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveSlotUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button slotButton;
    [SerializeField] private TMP_Text slotTitle;
    [SerializeField] private TMP_Text sceneName;
    [SerializeField] private TMP_Text saveDate;
    [SerializeField] private GameObject selectionIndicator;

    private int slotNumber;
    private Action<int> onSlotSelected;

    public int SlotNumber => slotNumber;

    private void Awake()
    {
        slotButton.onClick.AddListener(OnSlotClicked);
    }

    private void OnDestroy()
    {
        slotButton.onClick.RemoveListener(OnSlotClicked);
    }

    public void Initialize(int slot, Action<int> onSelected)
    {
        slotNumber = slot;
        onSlotSelected = onSelected;

        slotTitle.text = $"SLOT {slotNumber:00}";

        SetSelected(false);
    }

    public void SetSaveInformation(
        string scene,
        string date)
    {
        sceneName.text = scene;
        saveDate.text = date;

        saveDate.gameObject.SetActive(true);
    }

    public void SetEmpty()
    {
        sceneName.text = "EMPTY SLOT";
        saveDate.text = string.Empty;

        saveDate.gameObject.SetActive(false);
    }

    public void SetSelected(bool selected)
    {
        selectionIndicator.SetActive(selected);
    }

    private void OnSlotClicked()
    {
        onSlotSelected?.Invoke(slotNumber);
    }
}