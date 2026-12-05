///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     ObjectSaveData.cs
//
//  Author:     Izaiah Razon
//  Created:    12/03/2026
//  Updated:    12/03/2026
//
//  Description:
//  Stores the persistent identifier and serialized state of an
//  individual saveable object.
//
///////////////////////////////////////////////////////////////////////////////

using System;

[Serializable]
public class ObjectSaveData
{
    public string saveID;
    public string state;
}