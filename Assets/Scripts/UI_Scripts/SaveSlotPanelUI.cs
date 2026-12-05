///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     SaveSlotPanelUI.cs
//
//  Author:     Izaiah Razon
//  Created:    12/04/2026
//  Updated:    12/04/2026
//
//  Description:
//  Manages the save and load interface, save slot selection,
//  and save file operations.
//
//  Notes:
//  - Generates save slots using SaveManager.SlotCount.
//  - Supports separate save and load modes.
//  - Uses SaveSlotUI to display individual save files.
//  - Requires confirmation before overwriting, loading,
//    or deleting existing save files.
//  - Reuses the existing ConfirmationDialogUI.
//
///////////////////////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SaveSlotPanelUI : MonoBehaviour
{
    public enum PanelMode
    {
        Save,
        Load
    }

    [Header("Header References")]
    [SerializeField] private TMP_Text panelTitle;
    [SerializeField] private TMP_Text panelSubtitle;

    [Header("Content References")]
    [SerializeField] private Transform slotContainer;
    [SerializeField] private SaveSlotUI slotPrefab;
    [SerializeField] private ScrollRect scrollRect;

    [Header("Footer References")]
    [SerializeField] private Button backButton;
    [SerializeField] private Button deleteButton;
    [SerializeField] private Button confirmButton;
    [SerializeField] private TMP_Text confirmButtonLabel;

    private readonly List<SaveSlotUI> saveSlots =
        new List<SaveSlotUI>();

    private readonly HashSet<int> validSaveSlots =
        new HashSet<int>();

    private readonly HashSet<int> occupiedSlots =
        new HashSet<int>();

    private ConfirmationDialogUI confirmationDialog;
    private Action onClose;

    private PanelMode currentMode;
    private int selectedSlot;

    public bool IsOpen => gameObject.activeSelf;

    private void Awake()
    {
        backButton.onClick.AddListener(Close);
        deleteButton.onClick.AddListener(DeleteSelectedSlot);
        confirmButton.onClick.AddListener(ConfirmSelectedSlot);
    }

    private void OnDestroy()
    {
        backButton.onClick.RemoveListener(Close);
        deleteButton.onClick.RemoveListener(DeleteSelectedSlot);
        confirmButton.onClick.RemoveListener(ConfirmSelectedSlot);
    }

    public void Open(
        PanelMode mode,
        ConfirmationDialogUI dialog,
        Action closeAction = null)
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogWarning(
                "SaveSlotPanelUI: SaveManager not found.");

            return;
        }

        if (SaveManager.Instance.IsLoading || dialog == null)
        {
            return;
        }

        currentMode = mode;
        confirmationDialog = dialog;
        onClose = closeAction;

        selectedSlot = 0;

        gameObject.SetActive(true);

        UpdateHeader();
        GenerateSlots();
        RefreshSlots();

        Canvas.ForceUpdateCanvases();

        scrollRect.verticalNormalizedPosition = 1f;
    }

    public void Close()
    {
        if (IsActionBlocked())
        {
            return;
        }

        Action closeAction = onClose;

        onClose = null;
        selectedSlot = 0;

        gameObject.SetActive(false);

        closeAction?.Invoke();
    }

    private void UpdateHeader()
    {
        bool isSaveMode = currentMode == PanelMode.Save;

        panelTitle.text = isSaveMode
            ? "SAVE GAME"
            : "LOAD GAME";

        panelSubtitle.text = "SELECT A SAVE SLOT";

        confirmButtonLabel.text = isSaveMode
            ? "SAVE"
            : "LOAD";
    }

    private void GenerateSlots()
    {
        int slotCount = SaveManager.Instance.SlotCount;

        if (saveSlots.Count == slotCount)
        {
            return;
        }

        foreach (SaveSlotUI slot in saveSlots)
        {
            slot.gameObject.SetActive(false);
            Destroy(slot.gameObject);
        }

        saveSlots.Clear();

        for (int slot = 1; slot <= slotCount; slot++)
        {
            SaveSlotUI slotUI = Instantiate(
                slotPrefab, slotContainer);

            slotUI.Initialize(slot, SelectSlot);

            saveSlots.Add(slotUI);
        }
    }

    private void RefreshSlots()
    {
        SaveManager saveManager = SaveManager.Instance;

        validSaveSlots.Clear();
        occupiedSlots.Clear();

        foreach (SaveSlotUI slotUI in saveSlots)
        {
            int slot = slotUI.SlotNumber;

            if (saveManager.HasSave(slot))
            {
                occupiedSlots.Add(slot);

                SaveData data = saveManager.LoadSaveData(slot);

                if (data != null)
                {
                    validSaveSlots.Add(slot);

                    slotUI.SetSaveInformation(
                        data.sceneName,
                        FormatSaveDate(data.lastSaved));
                }
                else
                {
                    slotUI.SetSaveInformation(
                        "INVALID SAVE",
                        "Unable to read save data");
                }
            }
            else
            {
                slotUI.SetEmpty();
            }

            slotUI.SetSelected(slot == selectedSlot);
        }

        UpdateFooter();
    }

    private string FormatSaveDate(string savedDate)
    {
        if (DateTimeOffset.TryParse(
            savedDate, out DateTimeOffset date))
        {
            return date.ToLocalTime()
                .ToString("MM/dd/yyyy - h:mm tt");
        }

        return "UNKNOWN DATE";
    }

    private void SelectSlot(int slot)
    {
        if (IsActionBlocked())
        {
            return;
        }

        selectedSlot = slot;

        foreach (SaveSlotUI slotUI in saveSlots)
        {
            slotUI.SetSelected(
                slotUI.SlotNumber == selectedSlot);
        }

        UpdateFooter();
    }

    private void UpdateFooter()
    {
        bool hasSelection = selectedSlot > 0;

        bool hasSave = occupiedSlots.Contains(selectedSlot);
        bool hasValidSave = validSaveSlots.Contains(selectedSlot);

        deleteButton.interactable =
            hasSelection && hasSave;

        confirmButton.interactable =
            hasSelection &&
            (currentMode == PanelMode.Save || hasValidSave);
    }

    private bool IsActionBlocked()
    {
        return SaveManager.Instance == null ||
            SaveManager.Instance.IsLoading ||
            (confirmationDialog != null &&
             confirmationDialog.IsOpen);
    }

    private void ConfirmSelectedSlot()
    {
        if (selectedSlot <= 0 || IsActionBlocked())
        {
            return;
        }

        int slot = selectedSlot;

        if (currentMode == PanelMode.Save)
        {
            if (SaveManager.Instance.HasSave(slot))
            {
                confirmationDialog.OpenDialog(
                    "OVERWRITE SAVE?",
                    $"Overwrite SLOT {slot:00}? " +
                    "The previous save will be lost.",
                    () => SaveSelectedSlot(slot)
                );
            }
            else
            {
                SaveSelectedSlot(slot);
            }
        }
        else
        {
            if (!validSaveSlots.Contains(slot))
            {
                return;
            }

            bool isMainMenu =
                SceneManager.GetActiveScene().name == "MainMenu";

            string message = isMainMenu
                ? $"Load SLOT {slot:00}?"
                : $"Load SLOT {slot:00}? " +
                  "Any unsaved progress will be lost.";

            confirmationDialog.OpenDialog(
                "LOAD GAME?",
                message,
                () => LoadSelectedSlot(slot)
            );
        }
    }

    private void SaveSelectedSlot(int slot)
    {
        if (SaveManager.Instance.SaveGame(slot))
        {
            RefreshSlots();
        }
        else
        {
            ShowOperationFailed("SAVE FAILED");
        }
    }

    private void LoadSelectedSlot(int slot)
    {
        if (!SaveManager.Instance.LoadSavedScene(slot))
        {
            ShowOperationFailed("LOAD FAILED");
        }
    }

    private void DeleteSelectedSlot()
    {
        if (selectedSlot <= 0 || IsActionBlocked())
        {
            return;
        }

        int slot = selectedSlot;

        if (!SaveManager.Instance.HasSave(slot))
        {
            return;
        }

        confirmationDialog.OpenDialog(
            "DELETE SAVE?",
            $"Permanently delete SLOT {slot:00}? " +
            "This action cannot be undone.",
            () => ConfirmDeleteSlot(slot)
        );
    }

    private void ConfirmDeleteSlot(int slot)
    {
        if (SaveManager.Instance.DeleteSave(slot))
        {
            RefreshSlots();
        }
        else
        {
            ShowOperationFailed("DELETE FAILED");
        }
    }

    private void ShowOperationFailed(string title)
    {
        confirmationDialog.OpenDialog(
            title,
            "The operation could not be completed.",
            null
        );
    }
}