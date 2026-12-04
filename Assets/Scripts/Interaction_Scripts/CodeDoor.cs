///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     CodeDoor.cs
//
//  Author:     Izaiah Razon
//  Created:    04/14/2026
//  Updated:    12/03/2026
//
//  Description:
//  Interactable door that requires the player to enter a numeric access code.
//  Opens when the correct code is submitted through the UIManager.
//
//  Notes:
//  - Inherits from InteractableBase.
//  - Uses UIManager to open and close the code entry panel.
//  - Uses DoorMotionBase to separate door logic from door motion behavior.
//
///////////////////////////////////////////////////////////////////////////////

using UnityEngine;

public class CodeDoor : InteractableBase, ISaveable
{
    [Header("Door Settings")]
    [SerializeField] private string correctCode = "4312";
    [SerializeField] private bool isLocked = true;
    [SerializeField] private bool isOpen = false;

    [Header("References")]
    [SerializeField] private UIManager uiManager;
    [SerializeField] private DoorMotionBase doorMotion;

    [System.Serializable]
    private class DoorSaveData
    {
        public bool isLocked;
        public bool isOpen;
    }
        private void Start()
    {
        if (doorMotion != null)
        {
            doorMotion.SetOpenImmediate(isOpen);
        }
    }

    protected override void OnInteract()
    {
        if (uiManager == null)
        {
            Debug.LogWarning("UIManager not assigned on CodeDoor.");
            return;
        }

        if (!isLocked)
        {
            ToggleDoor();
            return;
        }

        uiManager.ShowCodeInputPanel(
            "Door Access Panel",
            TryUnlockDoor,
            HandleCodeEntryCancelled
        );
    }

    private bool TryUnlockDoor(string enteredCode)
    {
        if (enteredCode == correctCode)
        {
            isLocked = false;
            ToggleDoor();

            if (uiManager != null)
            {
                uiManager.HideCodeInputPanel();
            }

            return true;
        }

        if (uiManager != null)
        {
            uiManager.SetCodePanelStatus("ACCESS DENIED");
        }

        return false;
    }

    private void HandleCodeEntryCancelled()
    {
        if (uiManager != null)
        {
            uiManager.HideCodeInputPanel();
        }
    }

    private void ToggleDoor()
    {
        isOpen = !isOpen;
        ApplyDoorState();
    }

    private void ApplyDoorState()
    {
        if (doorMotion != null)
        {
            doorMotion.SetOpen(isOpen);
        }
    }
    
        public void UnlockDoor()
    {
        isLocked = false;
    }

    public void OpenDoor()
    {
        isOpen = true;
        ApplyDoorState();
    }

    public void CloseDoor()
    {
        isOpen = false;
        ApplyDoorState();
    }

    public void UnlockAndOpenDoor()
    {
        isLocked = false;
        isOpen = true;
        ApplyDoorState();
    }

        public string CaptureState()
    {
        DoorSaveData data = new DoorSaveData
        {
            isLocked = isLocked,
            isOpen = isOpen
        };

        return JsonUtility.ToJson(data);
    }

    public void RestoreState(string state)
    {
        DoorSaveData data = JsonUtility.FromJson<DoorSaveData>(state);

        if (data == null)
        {
            Debug.LogWarning("CodeDoor: Invalid save data.");
            return;
        }

        isLocked = data.isLocked;
        isOpen = data.isOpen;

        if (doorMotion != null)
        {
            doorMotion.SetOpenImmediate(isOpen);
        }
    }
}