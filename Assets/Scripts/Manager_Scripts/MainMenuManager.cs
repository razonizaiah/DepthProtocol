///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     MainMenuManager.cs
//
//  Author:     Izaiah Razon
//  Created:    12/02/2026
//  Updated:    12/04/2026
//
//  Description:
//  Manages main menu navigation, save file selection,
//  and transitions into gameplay.
//
//  Notes:
//  - Attach to the MainMenuManager object in the MainMenu scene.
//  - Menu buttons invoke public methods through UnityEvents.
//  - Continue loads the most recent valid save file.
//  - New Game starts fresh without deleting existing saves.
//  - Uses SaveSlotPanelUI for save file selection.
//  - Supports cancellation of confirmation dialogs using Escape.
//
///////////////////////////////////////////////////////////////////////////////

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string gameplayScene = "Prototype_01";

    [Header("UI References")]
    [SerializeField] private SettingsPanelUI settingsPanel;
    [SerializeField] private ConfirmationDialogUI confirmationDialog;
    [SerializeField] private SaveSlotPanelUI saveSlotPanel;

    [Header("Navigation References")]
    [SerializeField] private Button continueButton;

    private void Start()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (settingsPanel != null)
        {
            settingsPanel.gameObject.SetActive(false);
        }

        if (confirmationDialog != null)
        {
            confirmationDialog.CloseDialog();
        }

        if (saveSlotPanel != null)
        {
            saveSlotPanel.gameObject.SetActive(false);
        }

        RefreshContinueButton();
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
        {
            return;
        }

        if (SaveManager.Instance != null &&
            SaveManager.Instance.IsLoading)
        {
            return;
        }

        if (confirmationDialog != null &&
            confirmationDialog.IsOpen)
        {
            confirmationDialog.Cancel();
            return;
        }

        if (saveSlotPanel != null &&
            saveSlotPanel.IsOpen)
        {
            saveSlotPanel.Close();
            return;
        }

        if (settingsPanel != null &&
            settingsPanel.gameObject.activeSelf)
        {
            settingsPanel.Close();
        }
    }

    public void NewGame()
    {
        if (IsNavigationBlocked())
        {
            return;
        }

        if (string.IsNullOrEmpty(gameplayScene))
        {
            Debug.LogWarning(
                "Gameplay scene has not been assigned.");

            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(gameplayScene))
        {
            Debug.LogWarning(
                $"Scene cannot be loaded: {gameplayScene}");

            return;
        }

        CloseSaveSlotPanel();

        Time.timeScale = 1f;

        SceneManager.LoadScene(gameplayScene);
    }

    public void ContinueGame()
    {
        if (IsNavigationBlocked() ||
            SaveManager.Instance == null)
        {
            return;
        }

        int latestSlot =
            SaveManager.Instance.GetLatestSaveSlot();

        if (latestSlot == 0)
        {
            RefreshContinueButton();
            return;
        }

        CloseSaveSlotPanel();

        if (!SaveManager.Instance.LoadSavedScene(latestSlot))
        {
            if (confirmationDialog != null)
            {
                confirmationDialog.OpenDialog(
                    "LOAD FAILED",
                    "The most recent save could not be loaded.",
                    null
                );
            }
        }
    }

    public void OpenLoadGame()
    {
        if (IsNavigationBlocked() ||
            saveSlotPanel == null ||
            confirmationDialog == null ||
            SaveManager.Instance == null)
        {
            return;
        }

        saveSlotPanel.Open(
            SaveSlotPanelUI.PanelMode.Load,
            confirmationDialog,
            RefreshContinueButton
        );
    }

    public void RefreshContinueButton()
    {
        if (continueButton == null)
        {
            return;
        }

        continueButton.interactable =
            SaveManager.Instance != null &&
            SaveManager.Instance.GetLatestSaveSlot() > 0;
    }

    private void CloseSaveSlotPanel()
    {
        if (saveSlotPanel != null &&
            saveSlotPanel.IsOpen)
        {
            saveSlotPanel.Close();
        }
    }

    public void OpenSettings()
    {
        if (IsNavigationBlocked())
        {
            return;
        }

        if (settingsPanel == null)
        {
            Debug.LogWarning(
                "Settings Panel has not been assigned.");

            return;
        }

        CloseSaveSlotPanel();

        settingsPanel.Open();
    }

    private bool IsNavigationBlocked()
    {
        return
            (SaveManager.Instance != null &&
             SaveManager.Instance.IsLoading) ||

            (confirmationDialog != null &&
             confirmationDialog.IsOpen) ||

            (settingsPanel != null &&
             settingsPanel.gameObject.activeSelf);
    }

    public void QuitGame()
    {
        if (IsNavigationBlocked())
        {
            return;
        }

        if (confirmationDialog == null)
        {
            Debug.LogWarning(
                "Confirmation Dialog has not been assigned.");

            return;
        }

        CloseSaveSlotPanel();

        confirmationDialog.OpenDialog(
            "QUIT GAME?",
            "Are you sure you want to quit the game?",
            ConfirmQuitGame
        );
    }

    private void ConfirmQuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}