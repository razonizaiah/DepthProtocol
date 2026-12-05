///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     RotateDoorMotion.cs
//
//  Author:     Izaiah Razon
//  Created:    04/14/2026
//  Updated:    12/03/2026
//
//  Description:
//  Door motion behavior that opens and closes a door by smoothly rotating a
//  target transform between closed and open Euler angles.
//
//  Notes:
//  - Inherits from DoorMotionBase.
//  - Can be reused by any hinged or rotating door.
//  - Supports immediate rotation for initialization and save restoration.
//  - For hinge-style motion, the assigned doorVisual should have its pivot
//    positioned at the hinge side, typically using an empty parent object.
//
///////////////////////////////////////////////////////////////////////////////

using UnityEngine;

public class RotateDoorMotion : DoorMotionBase
{
    [Header("References")]
    [SerializeField] private Transform doorVisual;

    [Header("Rotation Settings")]
    [SerializeField] private Vector3 closedRotation;
    [SerializeField] private Vector3 openRotation = new Vector3(0f, 90f, 0f);
    [SerializeField] private float rotationSpeed = 180f;

    private Quaternion targetRotation;

    private void Awake()
    {
        SetOpenImmediate(false);
    }

    private void Update()
    {
        if (doorVisual == null)
        {
            return;
        }

        doorVisual.localRotation = Quaternion.RotateTowards(
            doorVisual.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    public override void SetOpen(bool isOpen)
    {
        targetRotation = Quaternion.Euler(isOpen ? openRotation : closedRotation);
    }

    public override void SetOpenImmediate(bool isOpen)
    {
        SetOpen(isOpen);

        if (doorVisual != null)
        {
            doorVisual.localRotation = targetRotation;
        }
    }
}