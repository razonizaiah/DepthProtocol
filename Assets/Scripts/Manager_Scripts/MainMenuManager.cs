
///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     MainMenuManager.cs
//
//  Author:     Izaiah Razon
//  Created:    12/02/2026
//  Updated:    12/02/2026
//
//  Description:
//  Manages main menu navigation and handles transitions into gameplay.
//
//  Notes:
//  - Attach to the MainMenuManager object in the MainMenu scene.
//  - Menu buttons invoke public methods through UnityEvents.
//
///////////////////////////////////////////////////////////////////////////////

using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string gameplayScene = "Prototype_01";

    [Header("UI References")]
    [SerializeField] private SettingsPanelUI settingsPanel;
    [SerializeField] private ConfirmationDialogUI confirmationDialog;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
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
        }
    }

    public void NewGame()
    {
        if (string.IsNullOrEmpty(gameplayScene))
        {
            Debug.LogWarning("Gameplay scene has not been assigned.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(gameplayScene))
        {
            Debug.LogWarning($"Scene cannot be loaded: {gameplayScene}");
            return;
        }

        SceneManager.LoadScene(gameplayScene);
    }

    public void ContinueGame()
    {
        Debug.Log("Save system not implemented yet.");
    }

    public void OpenSettings()
    {
        if (settingsPanel == null)
        {
            Debug.LogWarning("Settings Panel has not been assigned.");
            return;
        }

        settingsPanel.Open();
    }

    public void QuitGame()
    {
        if (confirmationDialog == null)
        {
            Debug.LogWarning("Confirmation Dialog has not been assigned.");
            return;
        }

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
