///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     PuzzleSwitch.cs
//
//  Author:     Izaiah Razon
//  Created:    04/19/2026
//  Updated:    12/04/2026
//
//  Description:
//  Reusable interactable puzzle switch.
//  Can toggle or activate once, updates its own logical state, notifies an
//  assigned PuzzleManager, and forwards visual updates to a separate visual
//  responder script.
//
//  Notes:
//  - Implements ISaveable to persist switch state.
//  - Restores state without triggering puzzle evaluation.
//  - Preserves single-use and interaction restrictions.
//
///////////////////////////////////////////////////////////////////////////////

using UnityEngine;

public class PuzzleSwitch : InteractableBase, ISaveable
{
    [Header("Puzzle Switch Settings")]
    [SerializeField] private PuzzleManager puzzleManager;
    [SerializeField] private bool startsActive = false;
    [SerializeField] private bool canToggleOff = true;
    [SerializeField] private bool singleUse = false;
    [SerializeField] private bool logStateChanges = false;

    [Header("Visual Behavior")]
    [SerializeField] private PuzzleSwitchVisualBase visualHandler;

    private bool isActive = false;
    private bool hasBeenUsed = false;

    public bool IsActive => isActive;

    [System.Serializable]
    private class SwitchSaveData
    {
        public bool isActive;
        public bool hasBeenUsed;
        public bool canInteract;
    }

    private void Awake()
    {
        isActive = startsActive;
        ApplyVisualState();
    }

    private void OnEnable()
    {
        if (puzzleManager != null)
        {
            puzzleManager.RegisterSwitch(this);
        }
    }

    private void OnDisable()
    {
        if (puzzleManager != null)
        {
            puzzleManager.UnregisterSwitch(this);
        }
    }

    protected override void OnInteract()
    {
        if (singleUse && hasBeenUsed)
        {
            return;
        }

        if (isActive)
        {
            if (canToggleOff)
            {
                SetActiveState(false);
            }
        }
        else
        {
            SetActiveState(true);
        }

        hasBeenUsed = true;

        if (singleUse)
        {
            SetHighlight(false);
            SetCanInteract(false);
        }

        if (puzzleManager != null)
        {
            puzzleManager.NotifySwitchStateChanged();
        }
        else
        {
            Debug.LogWarning($"PuzzleSwitch on {gameObject.name} has no PuzzleManager assigned.");
        }
    }

    public void SetActiveState(bool value)
    {
        isActive = value;
        ApplyVisualState();

        if (logStateChanges)
        {
            Debug.Log($"PuzzleSwitch [{gameObject.name}] Active: {isActive}");
        }
    }

    private void ApplyVisualState()
    {
        if (visualHandler != null)
        {
            visualHandler.ApplyState(isActive);
        }
    }

    public override void SetHighlight(bool isHighlighted)
    {
        if (visualHandler != null && CanInteract)
        {
            visualHandler.ApplyHighlight(isHighlighted);
        }
    }

    public string CaptureState()
    {
        SwitchSaveData data = new SwitchSaveData
        {
            isActive = isActive,
            hasBeenUsed = hasBeenUsed,
            canInteract = CanInteract
        };

        return JsonUtility.ToJson(data);
    }

    public void RestoreState(string state)
    {
        SwitchSaveData data =
            JsonUtility.FromJson<SwitchSaveData>(state);

        if (data == null)
        {
            Debug.LogWarning("PuzzleSwitch: Invalid save data.");
            return;
        }

        // Restore logical state
        hasBeenUsed = data.hasBeenUsed;
        SetCanInteract(data.canInteract);

        // Reset temporary highlight state
        if (visualHandler != null)
        {
            visualHandler.ApplyHighlight(false);
        }

        // Restore switch state without notifying PuzzleManager
        SetActiveState(data.isActive);
    }
}