///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     SaveableObject.cs
//
//  Author:     Izaiah Razon
//  Created:    12/03/2026
//  Updated:    12/04/2026
//
//  Description:
//  Provides a persistent unique identifier for saveable objects.
//
//  Notes:
//  - IDs are serialized and retained between game sessions.
//  - IDs are generated in the Unity Editor.
//  - Prefab assets do not store persistent IDs.
//  - Scene instances receive individual persistent IDs.
//  - Duplicate IDs are detected within loaded scenes.
//  - IDs are never generated during gameplay.
//
///////////////////////////////////////////////////////////////////////////////

using System;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

[DisallowMultipleComponent]
public class SaveableObject : MonoBehaviour
{
    [Header("Save Settings")]
    [SerializeField] private string saveID;

    public string SaveID => saveID;

#if UNITY_EDITOR
    private void OnValidate()
    {
        EditorApplication.delayCall -= ValidateSaveID;
        EditorApplication.delayCall += ValidateSaveID;
    }

    private void ValidateSaveID()
    {
        if (this == null || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }

        // Prefab assets must not contain persistent IDs
        if (IsPrefabAsset())
        {
            if (!string.IsNullOrEmpty(saveID))
            {
                saveID = string.Empty;
                EditorUtility.SetDirty(this);
            }

            return;
        }

        if (!gameObject.scene.IsValid() || !gameObject.scene.isLoaded)
        {
            return;
        }

        // Generate an ID for new or duplicated scene objects
        if (string.IsNullOrWhiteSpace(saveID) || HasDuplicateSaveID())
        {
            GenerateSaveID();
        }
    }

    private bool IsPrefabAsset()
    {
        return PrefabUtility.IsPartOfPrefabAsset(gameObject) ||
               PrefabStageUtility.GetPrefabStage(gameObject) != null;
    }

    private bool HasDuplicateSaveID()
    {
        SaveableObject[] saveableObjects =
            FindObjectsByType<SaveableObject>(
                FindObjectsInactive.Include);

        foreach (SaveableObject saveableObject in saveableObjects)
        {
            if (saveableObject == this ||
                saveableObject.IsPrefabAsset())
            {
                continue;
            }

            if (saveableObject.SaveID == saveID)
            {
                return true;
            }
        }

        return false;
    }

    [ContextMenu("Generate New Save ID")]
    private void GenerateSaveID()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            IsPrefabAsset())
        {
            return;
        }

        Undo.RecordObject(this, "Generate Save ID");

        saveID = Guid.NewGuid().ToString();

        if (PrefabUtility.IsPartOfPrefabInstance(gameObject))
        {
            PrefabUtility.RecordPrefabInstancePropertyModifications(this);
        }

        EditorUtility.SetDirty(this);

        if (gameObject.scene.IsValid())
        {
            EditorSceneManager.MarkSceneDirty(gameObject.scene);
        }
    }
#endif
}