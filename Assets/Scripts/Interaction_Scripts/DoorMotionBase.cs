///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     DoorMotionBase.cs
//
//  Author:     Izaiah Razon
//  Created:    04/14/2026
//  Updated:    12/03/2026
//
//  Description:
//  Base class for door motion behaviors.
//  Defines a common interface for opening and closing doors visually.
//
//  Notes:
//  - CodeDoor uses this class so door logic stays separate from motion logic.
//  - Different motion types can inherit from this base class.
//  - Supports animated movement and immediate state restoration.
//  - Examples: rotation, sliding, Animator-driven movement.
//
///////////////////////////////////////////////////////////////////////////////

using UnityEngine;

public abstract class DoorMotionBase : MonoBehaviour
{
    public abstract void SetOpen(bool isOpen);

    public abstract void SetOpenImmediate(bool isOpen);
}