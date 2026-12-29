using System;

namespace XSharp.Engine;

/// <summary>A room change must run after the current map has finished
/// dispatching actors and releasing their occupied object slots.</summary>
public interface IRoomTransferSource
{
    void Complete();
}

public abstract partial class BaseEngine
{
    /// <summary>Queue one transfer for the end of the gameplay update.
    /// A second request cannot displace the controller that got there first.</summary>
    public bool RequestRoomTransfer(IRoomTransferSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (pendingTransport != null) return false;
        pendingTransport = source;
        return true;
    }
}
