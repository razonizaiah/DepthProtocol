///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     MemoryFragment.cs
//
//  Author:     Izaiah Razon
//  Created:    04/13/2026
//  Updated:    12/04/2026
//
//  Description:
//  Interactable memory fragment that displays information to the player
//  and optionally disables itself after collection.
//
//  Notes:
//  - Inherits from InteractableBase.
//  - Uses UIManager to display memory fragment information.
//  - Implements ISaveable to persist collection state.
//  - Supports restoring collected and uncollected fragments.
//
///////////////////////////////////////////////////////////////////////////////

using UnityEngine;

public class MemoryFragment : InteractableBase, ISaveable
{
    [Header("Memory Fragment Settings")]
    [SerializeField] private string fragmentID = "Fragment_01";
    [SerializeField] private bool disableAfterInteraction = true;
    [SerializeField] private GameObject highlightVisual;
    [SerializeField] private string fragmentTitle = "Memory Fragment";
    [SerializeField] [TextArea] private string fragmentText;
    [SerializeField] private UIManager uiManager;

    private bool isCollected = false;

    [System.Serializable]
    private class FragmentSaveData
    {
        public bool isCollected;
        public bool canInteract;
        public bool isActive;
    }

    protected override void OnInteract()
    {
        if (uiManager == null)
        {
            Debug.LogWarning("UIManager not assigned.");
            return;
        }

        uiManager.ShowMemoryFragment(fragmentTitle, fragmentText, () =>
        {
            Debug.Log($"Memory Fragment collected: {fragmentID}");

            isCollected = true;

            if (disableAfterInteraction)
            {
                SetHighlight(false);
                SetCanInteract(false);
                gameObject.SetActive(false);
            }
        });
    }

    public override void SetHighlight(bool isHighlighted)
    {
        if (highlightVisual != null && CanInteract)
        {
            highlightVisual.SetActive(isHighlighted);
        }
    }

    public string CaptureState()
    {
        FragmentSaveData data = new FragmentSaveData
        {
            isCollected = isCollected,
            canInteract = CanInteract,
            isActive = gameObject.activeSelf
        };

        return JsonUtility.ToJson(data);
    }

    public void RestoreState(string state)
    {
        FragmentSaveData data =
            JsonUtility.FromJson<FragmentSaveData>(state);

        if (data == null)
        {
            Debug.LogWarning("MemoryFragment: Invalid save data.");
            return;
        }

        isCollected = data.isCollected;

        // Reset temporary highlight state
        if (highlightVisual != null)
        {
            highlightVisual.SetActive(false);
        }

        // Restore interaction and visibility
        SetCanInteract(data.canInteract);
        gameObject.SetActive(data.isActive);
    }
}