using System;

namespace XSharp.Engine.Players;

/// <summary>Source animation-driven first/second arm firing poses ($04:93FC/9481/989B/99F4).
/// Native pose flags, rather than renderer frames, decide emission and the buffered second shot.</summary>
public sealed class X3ArmFiringControl
{
    public readonly record struct State(bool Active, bool Second, bool Air, bool Buffered,
        byte Selector, ushort Script, byte Remaining, bool Emitted, byte PendingSelector = 0);
    public readonly record struct Result(byte Emit, bool JumpImpulse, bool ClearVertical, bool Finished, bool DeferredMotion = false);
    private bool active, second, air, buffered, emitted;
    private byte pendingSelector;
    private X3WeaponAnimation animation = new();
    public bool Active => active;
    public bool Air => air;
    public bool Second => second;
    public byte Image => active ? animation.Frame : (byte)0;
    public State Snapshot => !active ? default : new(true, second, air, buffered, animation.Selector, animation.Address, animation.Remaining, emitted, pendingSelector);
    public void Restore(State state)
    {
        if (!state.Active) { Cancel(); return; }
        if (state.Selector is < 42 or > 79 || state.PendingSelector != 0 && state.PendingSelector is < 42 or > 79)
            throw new ArgumentException("Invalid X3 arm firing selector.");
        var restored = new X3WeaponAnimation(); restored.Restore(0, state.Selector, state.Script, state.Remaining);
        animation = restored; active = true; second = state.Second; air = state.Air; buffered = state.Buffered; emitted = state.Emitted;
        pendingSelector = state.PendingSelector;
    }
    public void Cancel() { active = second = air = buffered = emitted = false; pendingSelector = 0; }
    public void Begin(bool second, bool airborne, bool fromBuffer = false)
    {
        this.second = second; air = airborne; buffered = false; emitted = false; active = true; pendingSelector = 0;
        animation.Set(0, (byte)(second ? (air ? (fromBuffer ? 61 : 73) : (fromBuffer ? 42 : 54)) : (air ? 67 : 48)));
    }
    public Result Step(bool pressedShot, bool pressedJump, bool landed, bool canEmit = true)
    {
        if (!active) return default;
        if (pendingSelector != 0) { animation.Set(0, pendingSelector); pendingSelector = 0; }
        bool jump = false, clear = false;
        if (!second && pressedShot) buffered = true;
        if (!air && (pressedJump || !landed))
        {
            byte phase = (byte)(animation.Flags & 7);
            air = true; jump = pressedJump; clear = !jump;
            pendingSelector = (byte)((second ? 73 : 67) + phase);
            return new(0, jump, clear, false, true);
        }
        else if (air && landed)
        {
            byte phase = (byte)(animation.Flags & 7); air = false;
            pendingSelector = (byte)((second ? 54 : 48) + phase);
            return new(0, false, false, false, true);
        }
        byte emit = 0;
        if ((animation.Flags & 64) != 0 && !emitted && canEmit) { emit = second ? (byte)2 : (byte)1; emitted = true; }
        if (!second && (animation.Flags & 16) != 0 && buffered)
        {
            second = true; buffered = emitted = false; pendingSelector = air ? (byte)61 : (byte)42;
            return new(emit, jump, clear, false, true);
        }
        if (animation.Marker) { Cancel(); return new(emit, jump, clear, true); }
        animation.Advance(); return new(emit, jump, clear, false);
    }
}
