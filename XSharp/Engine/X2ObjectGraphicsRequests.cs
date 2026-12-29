using System;
using XSharp.Engine.Content;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    /// <summary>
    /// X2 streamed graphics requests, including $01:FDC2 and the
    /// $00:AD18 boss entry calls, in dispatch order.
    /// Observers own their timing state. Importing ObjectTile does not issue a request.
    /// </summary>
    public event Action<int, int> X2ObjectGraphicsRequested;

    public void NotifyX2ObjectGraphicsRequest(int selector)
    {
        if (X2ObjectGraphicsRequested != null && CurrentGame == OriginalGame.X2 &&
            PlayerPhysics is MegaManX2PhysicsProfile && UpdatePlayerPhysicsBeforeActors)
            X2ObjectGraphicsRequested?.Invoke(CurrentStage, selector);
    }

    /// <summary>Streamed $01:FDEC commands and direct $00:B1A8 requests
    /// both reach $00:B236 INC $A1. Graphics and palette selectors are independent.</summary>
    public event Action<int, int> X2StagePaletteRequested;

    public void NotifyX2StagePaletteRequest(int selector)
    {
        if (X2StagePaletteRequested != null && CurrentGame == OriginalGame.X2 &&
            PlayerPhysics is MegaManX2PhysicsProfile && UpdatePlayerPhysicsBeforeActors)
            X2StagePaletteRequested?.Invoke(CurrentStage, selector);
    }
}
