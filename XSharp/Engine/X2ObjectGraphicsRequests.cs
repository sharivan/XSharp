using System;
using XSharp.Engine.Content;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    /// <summary>
    /// Optional X2 $01:FDC2..FDC9 streamed graphics requests, in dispatch order.
    /// Observers own their timing state. Importing ObjectTile does not issue a request.
    /// </summary>
    public event Action<int, int> X2ObjectGraphicsRequested;

    internal void NotifyX2ObjectGraphicsRequest(int selector)
    {
        if (X2ObjectGraphicsRequested != null && CurrentGame == OriginalGame.X2 &&
            PlayerPhysics is MegaManX2PhysicsProfile && UpdatePlayerPhysicsBeforeActors)
            X2ObjectGraphicsRequested?.Invoke(CurrentStage, selector);
    }
}
