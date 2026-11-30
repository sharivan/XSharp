using System;
using System.Collections.Generic;

namespace XSharp.Engine.Demos;

/// <summary>Simulation state operations required by demos. All calls use the simulation's owning thread.</summary>
public interface IDemoStateHost
{
    Guid BuildId
    {
        get;
    }
    long FrameCounter
    {
        get;
    }
    IReadOnlyDictionary<string, string> DemoMetadata
    {
        get;
    }
    byte[] CaptureDemoState();
    void RestoreDemoState(ReadOnlyMemory<byte> state);
}
