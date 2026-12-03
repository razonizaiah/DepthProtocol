
///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     PauseMenuManager.cs
//
//  Author:     Izaiah Razon
//  Created:    12/03/2026
//  Updated:    12/03/2026
//
//  Description:
//  Manages the in-game pause menu, gameplay suspension,
//  cursor state, and menu navigation.
//
//  Notes:
//  - Uses UIManager to control gameplay input and HUD visibility.
//  - Prevents pausing while an interaction panel is open.
//  - Requires confirmation before leaving gameplay.
//  - Restores the time scale before leaving gameplay.
//  - Supports cancellation of confirmation dialogs using Escape.
//  - Settings integration will be handled separately.
//
///////////////////////////////////////////////////////////////////////////////

using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class PauseMenuManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIManager uiManager;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private ConfirmationDialogUI confirmationDialog;
    [SerializeField] private SettingsPanelUI settingsPanel;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    private bool isPaused = false;
    private float previousTimeScale = 1f;

    public bool IsPaused => isPaused;

    private void Start()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        if (confirmationDialog != null)
        {
            confirmationDialog.CloseDialog();
        }

        if (settingsPanel != null)
        {
            settingsPanel.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
        {
            return;
        }

        if (confirmationDialog != null && confirmationDialog.IsOpen)
        {
            confirmationDialog.Cancel();
            return;
        }

        if (settingsPanel != null &&
            settingsPanel.gameObject.activeSelf)
        {
            settingsPanel.Close();
            return;
        }

        if (uiManager == null || uiManager.IsModalUIOpen)
        {
            return;
        }

        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        if (isPaused || uiManager == null || pausePanel == null)
        {
            return;
        }

        if (uiManager.IsModalUIOpen)
        {
            return;
        }

        isPaused = true;
        previousTimeScale = Time.timeScale;

        uiManager.SetPaused(true);
        pausePanel.SetActive(true);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        if (!isPaused)
        {
            return;
        }

        if (confirmationDialog != null && confirmationDialog.IsOpen)
        {
            return;
        }

        isPaused = false;

        pausePanel.SetActive(false);
        Time.timeScale = previousTimeScale;

        uiManager.SetPaused(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OpenSettings()
    {
        if (!isPaused || settingsPanel == null)
        {
            return;
        }

        if (confirmationDialog != null && confirmationDialog.IsOpen)
        {
            return;
        }

        settingsPanel.Open();
    }

    public void ReturnToMainMenu()
    {
        if (!isPaused || confirmationDialog == null)
        {
            return;
        }

        confirmationDialog.OpenDialog(
            "RETURN TO MAIN MENU?",
            "Are you sure you want to return to the main menu? " +
            "Any unsaved progress will be lost.",
            ConfirmReturnToMainMenu
        );
    }

    private void ConfirmReturnToMainMenu()
    {
        if (!Application.CanStreamedLevelBeLoaded(mainMenuScene))
        {
            Debug.LogWarning($"Scene cannot be loaded: {mainMenuScene}");
            return;
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuScene);
    }

    public void QuitGame()
    {
        if (!isPaused || confirmationDialog == null)
        {
            return;
        }

        confirmationDialog.OpenDialog(
            "QUIT GAME?",
            "Are you sure you want to quit the game? " +
            "Any unsaved progress will be lost.",
            ConfirmQuitGame
        );
    }

    private void ConfirmQuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Time.timeScale = 1f;

        Application.Quit();
#endif
    }
}
