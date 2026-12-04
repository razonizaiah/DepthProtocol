///////////////////////////////////////////////////////////////////////////////
//  Project:    DepthProtocol
//  Script:     ISaveable.cs
//
//  Author:     Izaiah Razon
//  Created:    12/03/2026
//  Updated:    12/03/2026
//
//  Description:
//  Defines a common interface for objects that support persistent
//  gameplay state.
//
//  Notes:
//  - Implemented by objects that need to save and restore state.
//  - Keeps save behavior independent of interaction behavior.
//
///////////////////////////////////////////////////////////////////////////////

public interface ISaveable
{
    string CaptureState();

    void RestoreState(string state);
}