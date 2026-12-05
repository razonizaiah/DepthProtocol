///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     SaveManager.cs
//
//  Author:     Izaiah Razon
//  Created:    12/03/2026
//  Updated:    12/04/2026
//
//  Description:
//  Manages persistent gameplay data and handles saving and loading
//  game progress using JSON serialization.
//
//  Notes:
//  - Persists between scene transitions.
//  - Stores gameplay data separately from player settings.
//  - Supports independent local save slots and sandbox isolation.
//  - Uses player components to capture and restore player state.
//  - Uses ISaveable to capture and restore world object states.
//  - Validates persistent object IDs before saving or loading.
//  - Supports loading saved gameplay scenes.
//
///////////////////////////////////////////////////////////////////////////////

using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    [Header("Save Settings")]
    [SerializeField] [Min(1)] private int slotCount = 5;
    [SerializeField] private int testSlot = 1;

    public int SlotCount => Mathf.Max(1, slotCount);
    public bool IsLoading { get; private set; }

    private const int SaveVersion = 2;

    private string GetSavePath(int slot)
    {
        string folder = SceneManager.GetActiveScene().name == "PuzzleSandbox"
            ? "SandboxSaves" : "Saves";

        return Path.Combine(Application.persistentDataPath, folder,
            $"slot_{slot:D2}.json");
    }

    private bool IsValidSlot(int slot)
    {
        return slot >= 1 && slot <= SlotCount;
    }

    public int GetLatestSaveSlot()
    {
        int latestSlot = 0;
        DateTimeOffset latestTime = DateTimeOffset.MinValue;

        for (int slot = 1; slot <= SlotCount; slot++)
        {
            if (!HasSave(slot))
                continue;

            SaveData data = LoadSaveData(slot);

            if (data != null &&
                DateTimeOffset.TryParse(data.lastSaved, out DateTimeOffset savedTime) &&
                (latestSlot == 0 || savedTime > latestTime))
            {
                latestSlot = slot;
                latestTime = savedTime;
            }
        }

        return latestSlot;
    }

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

    public bool HasSave(int slot = 1)
    {
        return IsValidSlot(slot) && File.Exists(GetSavePath(slot));
    }

    public bool SaveGame(int slot = 1)
    {
        if (IsLoading || !IsValidSlot(slot))
            return false;

        string savePath = GetSavePath(slot);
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

        try
        {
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

            if (!CaptureWorldState(data))
            {
                return false;
            }

            string json = JsonUtility.ToJson(data, true);
            Directory.CreateDirectory(Path.GetDirectoryName(savePath));

            // Write to a temporary file before replacing the existing save
            string temporaryPath = savePath + ".tmp";
            File.WriteAllText(temporaryPath, json);

            if (File.Exists(savePath))
            {
                File.Replace(temporaryPath, savePath, null);
            }
            else
            {
                File.Move(temporaryPath, savePath);
            }

            Debug.Log($"SaveManager: Game saved to {savePath}");
            Debug.Log($"SaveManager: Saved {data.worldData.Count} world objects.");

            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"SaveManager: Save failed. {exception.Message}");
            return false;
        }
    }

    public SaveData LoadSaveData(int slot = 1)
    {
        if (!HasSave(slot))
        {
            Debug.LogWarning("SaveManager: No save file found.");
            return null;
        }

        try
        {
            string json = File.ReadAllText(GetSavePath(slot));
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            if (data == null || data.saveVersion != SaveVersion ||
                string.IsNullOrEmpty(data.sceneName) ||
                data.playerData == null || data.worldData == null)
            {
                Debug.LogWarning("SaveManager: Invalid or unsupported save data.");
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

    public bool LoadGame(int slot = 1)
    {
        if (IsLoading)
            return false;

        SaveData data = LoadSaveData(slot);

        if (data == null)
            return false;

        if (SceneManager.GetActiveScene().name == data.sceneName)
        {
            return RestoreGameState(data);
        }

        return BeginSceneLoad(data);
    }

    // Reload the saved scene even when it is already active.
    public bool LoadSavedScene(int slot = 1)
    {
        if (IsLoading)
            return false;

        SaveData data = LoadSaveData(slot);
        return data != null && BeginSceneLoad(data);
    }

    private bool BeginSceneLoad(SaveData data)
    {
        bool isSandbox = SceneManager.GetActiveScene().name == "PuzzleSandbox";

        if (data.sceneName == "MainMenu" ||
            (data.sceneName == "PuzzleSandbox") != isSandbox ||
            !Application.CanStreamedLevelBeLoaded(data.sceneName))
        {
            Debug.LogWarning($"SaveManager: Invalid destination scene: {data.sceneName}");
            return false;
        }

        float previousTimeScale = Time.timeScale;
        IsLoading = true;
        Time.timeScale = 0f;

        try
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(
                data.sceneName, LoadSceneMode.Single);

            if (operation == null)
            {
                IsLoading = false;
                Time.timeScale = previousTimeScale;
                return false;
            }

            StartCoroutine(RestoreAfterSceneLoad(operation, data));
            return true;
        }
        catch (Exception exception)
        {
            IsLoading = false;
            Time.timeScale = previousTimeScale;
            Debug.LogError($"SaveManager: Scene load failed. {exception.Message}");
            return false;
        }
    }

    private IEnumerator RestoreAfterSceneLoad(AsyncOperation operation, SaveData data)
    {
        yield return operation;

        // Allow Start methods to complete before restoring saved state.
        yield return null;

        bool restored = RestoreGameState(data);

        IsLoading = false;
        Time.timeScale = 1f;

        if (!restored)
        {
            Debug.LogError("SaveManager: Scene loaded, but restoration failed.");

            if (Application.CanStreamedLevelBeLoaded("MainMenu"))
            {
                SceneManager.LoadScene("MainMenu");
            }

            yield break;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private bool RestoreGameState(SaveData data)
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

        try
        {
            if (!RestoreWorldState(data))
            {
                return false;
            }

            player.RestorePlayerTransform(
                data.playerData.position,
                data.playerData.rotation);

            mouseLook.RestoreCameraPitch(data.playerData.cameraPitch);

            Debug.Log("SaveManager: Game loaded successfully.");
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"SaveManager: Load failed. {exception.Message}");
            return false;
        }
    }

    private bool CaptureWorldState(SaveData data)
    {
        if (!TryGetSaveableObjects(out Dictionary<string, ISaveable> saveables))
        {
            return false;
        }

        data.worldData.Clear();

        foreach (KeyValuePair<string, ISaveable> entry in saveables)
        {
            string state = entry.Value.CaptureState();

            if (string.IsNullOrWhiteSpace(state))
            {
                Debug.LogError(
                    $"SaveManager: Empty state for object {entry.Key}.");

                return false;
            }

            ObjectSaveData objectData = new ObjectSaveData
            {
                saveID = entry.Key,
                state = state
            };

            data.worldData.Add(objectData);
        }

        return true;
    }

    private bool RestoreWorldState(SaveData data)
    {
        if (!TryGetSaveableObjects(out Dictionary<string, ISaveable> saveables))
        {
            return false;
        }

        HashSet<string> restoredIDs = new HashSet<string>();

        // Validate saved object data before restoring any objects
        foreach (ObjectSaveData objectData in data.worldData)
        {
            if (objectData == null ||
                string.IsNullOrWhiteSpace(objectData.saveID) ||
                string.IsNullOrWhiteSpace(objectData.state))
            {
                Debug.LogError("SaveManager: Invalid world object data.");
                return false;
            }

            if (!restoredIDs.Add(objectData.saveID))
            {
                Debug.LogError(
                    $"SaveManager: Duplicate saved ID {objectData.saveID}.");

                return false;
            }

            if (!saveables.ContainsKey(objectData.saveID))
            {
                Debug.LogError(
                    $"SaveManager: Saved object {objectData.saveID} not found.");

                return false;
            }
        }

        if (restoredIDs.Count != saveables.Count)
        {
            Debug.LogError("SaveManager: Saved world does not match current scene.");
            return false;
        }

        // Restore validated world object states
        foreach (ObjectSaveData objectData in data.worldData)
        {
            saveables[objectData.saveID].RestoreState(objectData.state);
        }

        Debug.Log($"SaveManager: Restored {data.worldData.Count} world objects.");

        return true;
    }

    private bool TryGetSaveableObjects(
        out Dictionary<string, ISaveable> saveables)
    {
        saveables = new Dictionary<string, ISaveable>();

        Scene activeScene = SceneManager.GetActiveScene();

        SaveableObject[] objects = FindObjectsByType<SaveableObject>(
            FindObjectsInactive.Include);

        foreach (SaveableObject saveableObject in objects)
        {
            if (saveableObject.gameObject.scene != activeScene)
            {
                continue;
            }

            string saveID = saveableObject.SaveID;

            if (string.IsNullOrWhiteSpace(saveID))
            {
                Debug.LogError(
                    $"SaveManager: Missing Save ID on {saveableObject.name}.");

                return false;
            }

            if (saveables.ContainsKey(saveID))
            {
                Debug.LogError(
                    $"SaveManager: Duplicate Save ID on {saveableObject.name}: {saveID}");

                return false;
            }

            ISaveable saveable = null;

            MonoBehaviour[] components =
                saveableObject.GetComponents<MonoBehaviour>();

            foreach (MonoBehaviour component in components)
            {
                if (component is ISaveable candidate)
                {
                    if (saveable != null)
                    {
                        Debug.LogError(
                            $"SaveManager: Multiple ISaveable components on {saveableObject.name}.");

                        return false;
                    }

                    saveable = candidate;
                }
            }

            if (saveable == null)
            {
                Debug.LogError(
                    $"SaveManager: No ISaveable component on {saveableObject.name}.");

                return false;
            }

            saveables.Add(saveID, saveable);
        }

        return true;
    }

    public bool DeleteSave(int slot = 1)
    {
        if (IsLoading || !IsValidSlot(slot))
            return false;

        try
        {
            if (HasSave(slot))
            {
                File.Delete(GetSavePath(slot));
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
            SaveGame(testSlot);
    }

    [ContextMenu("Test Load Game")]
    private void TestLoadGame()
    {
        if (Application.isPlaying)
            LoadGame(testSlot);
    }

    [ContextMenu("Test Reload Saved Scene")]
    private void TestReloadSavedScene()
    {
        if (Application.isPlaying)
            LoadSavedScene(testSlot);
    }

    [ContextMenu("Test Delete Save")]
    private void TestDeleteSave()
    {
        if (Application.isPlaying)
            DeleteSave(testSlot);
    }
}