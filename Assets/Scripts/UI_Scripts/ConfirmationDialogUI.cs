
///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     ConfirmationDialogUI.cs
//
//  Author:     Izaiah Razon
//  Created:    12/03/2026
//  Updated:    12/03/2026
//
//  Description:
//  Manages a reusable confirmation dialog for actions that require
//  player approval.
//
//  Notes:
//  - Supports configurable titles and messages.
//  - Uses callbacks to execute confirmed or cancelled actions.
//  - Can be reused across different menus.
//
///////////////////////////////////////////////////////////////////////////////

using System;
using UnityEngine;
using TMPro;

public class ConfirmationDialogUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text dialogTitle;
    [SerializeField] private TMP_Text dialogMessage;

    private Action onConfirm;
    private Action onCancel;

    public bool IsOpen => gameObject.activeSelf;

    public void OpenDialog(
        string title,
        string message,
        Action confirmAction,
        Action cancelAction = null)
    {
        if (dialogTitle != null)
        {
            dialogTitle.text = title;
        }

        if (dialogMessage != null)
        {
            dialogMessage.text = message;
        }

        onConfirm = confirmAction;
        onCancel = cancelAction;

        gameObject.SetActive(true);
    }

    public void Confirm()
    {
        Action action = onConfirm;

        CloseDialog();

        action?.Invoke();
    }

    public void Cancel()
    {
        Action action = onCancel;

        CloseDialog();

        action?.Invoke();
    }

    public void CloseDialog()
    {
        onConfirm = null;
        onCancel = null;

        gameObject.SetActive(false);
    }
}
