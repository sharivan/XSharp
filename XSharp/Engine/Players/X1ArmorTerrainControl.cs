using System;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Players;

/// <summary>X1 USA $81:9E97 helmet probes and $81:98F2 boots probe.
/// The successful head hit enters a two-update, motionless substate without
/// clearing vertical speed. Presentation and map mutation belong to the host.</summary>
public sealed class X1ArmorTerrainControl
{
    public readonly record struct State(bool PendingHead, byte Remaining);
    private bool pending;
    private byte remaining;
    public State Snapshot => new(pending, remaining);
    public void QueueHead()
    {
        if (remaining == 0)
            pending = true;
    }
    public bool TakeHeadRequest()
    {
        bool value = pending;
        pending = false;
        return value;
    }
    public void BeginHeadBonk()
    {
        pending = false;
        remaining = 2;
    }
    public bool AdvancePause()
    {
        if (remaining == 0)
            return false;
        remaining--;
        return true;
    }
    public void Reset()
    {
        pending = false;
        remaining = 0;
    }
    public void Restore(State state)
    {
        if (state.Remaining > 2 || state.PendingHead && state.Remaining != 0)
            throw new ArgumentException("Invalid X1 armor terrain state.", nameof(state));
        pending = state.PendingHead;
        remaining = state.Remaining;
    }
    public static Vector HeadProbe(Vector origin, bool right)
    {
        return new(origin.X.Floor() + (right ? 8 : -8), origin.Y.Floor() - 19);
    }

    // Native side query adds eight to the seven-pixel half width. This is a
    // wall-jump reach probe; using X's body edge alone misses accepted kicks.
    public static Vector BootProbe(Vector origin, bool wallRight)
    {
        return new(origin.X.Floor() + (wallRight ? 15 : -15), origin.Y.Floor() + 8);
    }
}
