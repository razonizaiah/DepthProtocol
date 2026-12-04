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
//  - Stores persistent world object states.
//  - Supports versioning for future save format changes.
//
///////////////////////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public int saveVersion = 2;

    public string sceneName;
    public string lastSaved;

    public PlayerSaveData playerData = new PlayerSaveData();

    public List<ObjectSaveData> worldData = new List<ObjectSaveData>();
}