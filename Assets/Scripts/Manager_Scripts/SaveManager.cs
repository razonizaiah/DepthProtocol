///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     SaveManager.cs
//
//  Author:     Izaiah Razon
//  Created:    12/03/2026
//  Updated:    12/03/2026
//
//  Description:
//  Manages persistent gameplay data and handles saving and loading
//  game progress using JSON serialization.
//
//  Notes:
//  - Persists between scene transitions.
//  - Stores gameplay data separately from player settings.
//  - Supports a single local save file.
//  - Uses player components to capture and restore player state.
//
///////////////////////////////////////////////////////////////////////////////

using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private const string SaveFileName = "savegame.json";
    private const int SaveVersion = 1;

    private string SavePath =>
        Path.Combine(Application.persistentDataPath, SaveFileName);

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

    public bool HasSave()
    {
        return File.Exists(SavePath);
    }

    public bool SaveGame()
    {
        PlayerController player = FindAnyObjectByType<PlayerController>();

        if (player == null)
        {
            Debug.LogWarning("SaveManager: PlayerController not found.");
            return false;
        }

        MouseLook mouseLook = player.GetComponentInChildren<MouseLook>();

        if (mouseLook == null)
        {
            Debug.LogWarning("SaveManager: MouseLook not found.");
            return false;
        }

        SaveData data = new SaveData
        {
            saveVersion = SaveVersion,
            sceneName = SceneManager.GetActiveScene().name,
            lastSaved = DateTime.UtcNow.ToString("o"),

            playerData = new PlayerSaveData
            {
                position = player.GetPlayerPosition(),
                rotation = player.GetPlayerRotation(),
                cameraPitch = mouseLook.GetCameraPitch()
            }
        };

        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);

            Debug.Log($"SaveManager: Game saved to {SavePath}");
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"SaveManager: Save failed. {exception.Message}");
            return false;
        }
    }

    public SaveData LoadSaveData()
    {
        if (!HasSave())
        {
            Debug.LogWarning("SaveManager: No save file found.");
            return null;
        }

        try
        {
            string json = File.ReadAllText(SavePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            if (data == null || data.saveVersion != SaveVersion ||
                string.IsNullOrEmpty(data.sceneName) ||
                data.playerData == null)
            {
                Debug.LogWarning("SaveManager: Invalid save data.");
                return null;
            }

            return data;
        }
        catch (Exception exception)
        {
            Debug.LogError($"SaveManager: Load failed. {exception.Message}");
            return null;
        }
    }

    public bool LoadGame()
    {
        SaveData data = LoadSaveData();

        if (data == null)
            return false;

        if (SceneManager.GetActiveScene().name != data.sceneName)
        {
            Debug.LogWarning("SaveManager: Saved scene is not loaded.");
            return false;
        }

        PlayerController player = FindAnyObjectByType<PlayerController>();

        if (player == null)
        {
            Debug.LogWarning("SaveManager: PlayerController not found.");
            return false;
        }

        MouseLook mouseLook = player.GetComponentInChildren<MouseLook>();

        if (mouseLook == null)
        {
            Debug.LogWarning("SaveManager: MouseLook not found.");
            return false;
        }

        player.RestorePlayerTransform(
            data.playerData.position,
            data.playerData.rotation);

        mouseLook.RestoreCameraPitch(data.playerData.cameraPitch);

        Debug.Log("SaveManager: Game loaded successfully.");
        return true;
    }

    public bool DeleteSave()
    {
        try
        {
            if (HasSave())
            {
                File.Delete(SavePath);
                Debug.Log("SaveManager: Save file deleted.");
            }

            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"SaveManager: Delete failed. {exception.Message}");
            return false;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // Temporary testing methods

    [ContextMenu("Test Save Game")]
    private void TestSaveGame()
    {
        if (Application.isPlaying)
            SaveGame();
    }

    [ContextMenu("Test Load Game")]
    private void TestLoadGame()
    {
        if (Application.isPlaying)
            LoadGame();
    }

    [ContextMenu("Test Delete Save")]
    private void TestDeleteSave()
    {
        if (Application.isPlaying)
            DeleteSave();
    }
}