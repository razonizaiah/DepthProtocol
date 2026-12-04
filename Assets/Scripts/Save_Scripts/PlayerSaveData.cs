///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     PlayerSaveData.cs
//
//  Author:     Izaiah Razon
//  Created:    12/03/2026
//  Updated:    12/03/2026
//
//  Description:
//  Stores serializable player state for saving and loading
//  gameplay progress.
//
//  Notes:
//  - Stores player position and body rotation.
//  - Stores camera pitch independently of body rotation.
//  - Does not store temporary movement or camera effects.
//
///////////////////////////////////////////////////////////////////////////////

using System;
using UnityEngine;

[Serializable]
public class PlayerSaveData
{
    public Vector3 position;
    public Quaternion rotation = Quaternion.identity;
    public float cameraPitch;
}