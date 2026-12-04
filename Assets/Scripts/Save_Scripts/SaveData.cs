///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     SaveData.cs
//
//  Author:     Izaiah Razon
//  Created:    12/03/2026
//  Updated:    12/03/2026
//
//  Description:
//  Stores serializable gameplay data used by the save system.
//
//  Notes:
//  - Contains scene information and player state.
//  - Supports versioning for future save format changes.
//  - Will be expanded to include persistent world state.
//
///////////////////////////////////////////////////////////////////////////////

using System;

[Serializable]
public class SaveData
{
    public int saveVersion = 1;

    public string sceneName;
    public string lastSaved;

    public PlayerSaveData playerData = new PlayerSaveData();
}