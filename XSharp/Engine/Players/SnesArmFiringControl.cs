using System;
using XSharp.Engine.Content;
using XSharp.Gameplay.X2;

namespace XSharp.Engine.Players;

/// <summary>Source animation-driven first/second arm firing poses for X2 and X3.
/// Native pose flags, rather than renderer frames, decide emission and the buffered second shot.</summary>
public abstract class SnesArmFiringControl
{
    protected SnesArmFiringControl(OriginalGame game) => Game = game;
    public OriginalGame Game
    {
        get;
    }
    private int Shift => Game == OriginalGame.X2 ? 7 : 0;
    public readonly record struct State(bool Active, bool Second, bool Air, bool Buffered,
        byte Selector, ushort Script, byte Remaining, bool Emitted, byte PendingSelector = 0, bool EntryDeferred = false,
        bool UpwardDash = false)
    {
        // $04:948C retains sheet $33/$34 only through the stored
        // request. The next airborne visit switches to the player sheet.
        internal bool UsesUpwardSheet => UpwardDash && Second && Selector == 0x36 &&
            Script == X3ArmorDashData.StoredShotEntry.Address;
    }
    public readonly record struct Result(byte Emit, bool JumpImpulse, bool ClearVertical, bool Finished, bool DeferredMotion = false);
    private bool buffered, emitted;
    private byte pendingSelector;
    private bool entryDeferred;
    private NativeAnimation x2 = new();
    private X3WeaponAnimation animation = new();
    private byte Flags => Game == OriginalGame.X2 ? x2.Flags : animation.Flags;
    private byte Selector => Game == OriginalGame.X2 ? x2.Id : animation.Selector;
    private ushort Address => Game == OriginalGame.X2 ? x2.Address : animation.Address;
    private byte Remaining => Game == OriginalGame.X2 ? x2.Remaining : animation.Remaining;
    private void Set(byte selector)
    {
        if (Game == OriginalGame.X2)
            x2.Set(0, selector);
        else
            animation.Set(0, selector);
    }
    private void Advance()
    {
        if (Game == OriginalGame.X2)
            x2.Advance();
        else
            animation.Advance();
    }
    public bool Active
    {
        get; private set;
    }
    public bool Air { get; private set;
    }
    public bool Second { get; private set;
    }
    public bool UpwardDash {get;private set;}
    internal bool ChecksAirContact => Active && Air && pendingSelector == 0 && !entryDeferred;
    internal bool Emitted => emitted;
    internal bool EnteredX3Cell => Active && Game == OriginalGame.X3 && animation.AtEntry;
    public byte Image => Active ? Game == OriginalGame.X2 ? x2.Frame : animation.Frame : (byte) 0;
    public State Snapshot => !Active ? default : new(true, Second, Air, buffered, Selector, Address, Remaining, emitted, pendingSelector, entryDeferred,UpwardDash);
    public void Restore(State state)
    {
        if(state.UpwardDash&&Game!=OriginalGame.X3)throw new ArgumentException("Upward firing context requires X3.");
        if (!state.Active)
        {
            Cancel();
            return;
        }
        if (state.Selector < 42 - Shift || state.Selector > 79 - Shift || state.PendingSelector != 0 && (state.PendingSelector < 42 - Shift || state.PendingSelector > 79 - Shift))
            throw new ArgumentException("Invalid SNES arm firing selector.");
        if (Game == OriginalGame.X2)
        {
            var restored = new NativeAnimation();
            restored.Restore(0, state.Selector, state.Script, state.Remaining);
            x2 = restored;
        }
        else
        {
            var restored = new X3WeaponAnimation();
            restored.Restore(state.UsesUpwardSheet ? (byte)0x33 : (byte)0, state.Selector, state.Script, state.Remaining);
            animation = restored;
        }
        Active = true;
        Second = state.Second;
        Air = state.Air;
        buffered = state.Buffered;
        emitted = state.Emitted;
        pendingSelector = state.PendingSelector;
        entryDeferred = state.EntryDeferred;
        UpwardDash = state.UpwardDash;
    }
    public void Cancel()
    {
        Active = Second = Air = buffered = emitted = false;
        pendingSelector = 0;
        entryDeferred = false;
        UpwardDash = false;
    }
    public void Begin(bool second, bool airborne, bool fromBuffer = false,bool upwardDash=false)
    {
        Second = second;
        Air = airborne;
        buffered = false;
        emitted = false;
        Active = true;
        UpwardDash = upwardDash&&Game==OriginalGame.X3;
        pendingSelector = 0;
        // X3 $04:99FF..9A29, like X2, selects the airborne second-shot
        // script and returns before steering, moving or advancing its timer.
        entryDeferred = second && airborne;
        Set((byte) ((second ? (Air ? (fromBuffer ? 61 : 73) : (fromBuffer ? 42 : 54)) : (Air ? 67 : 48)) - Shift));
    }
    /// <summary>The default preserves native admission. A host can suppress
    /// unsupported Neon impulses without changing grounded jumps or shot scripts.</summary>
    public Result Step(bool pressedShot, bool pressedJump, bool landed, bool canEmit = true,bool allowUnsupportedJump=true)
    {
        if (!Active)
            return default;
        if (pendingSelector != 0)
        {
            Set(pendingSelector);
            pendingSelector = 0;
            // The stored shot switches to air state $50/02 without moving
            // on both games (Moth 475, Catfish 206, 536 and 833).
            entryDeferred = Second && Air;
        }
        if (entryDeferred)
        {
            entryDeferred = false;
            return new(0, false, false, false, true);
        }
        bool jump = false, clear = false;
        if (!Second && pressedShot)
            buffered = true;
        if (!Air && (pressedJump || !landed))
        {
            // X3 $04:948C keeps the vertical dash sheet ($33) for the
            // second shot. Selector $36 starts with phase 3 at $3F:D162.
            // $04:986B carries that phase into the player sheet at $04:9A10.
            if (Second && UpwardDash && Selector == 0x36)
                animation.Set(0x33, Selector);
            byte phase = (byte) (Flags & 7);
            Air = true;
            jump = pressedJump&&(landed||allowUnsupportedJump);
            clear = !jump;
            pendingSelector = (byte) ((Second ? 73 : 67) + phase - Shift);
            return new(0, jump, clear, false, true);
        }
        else if (Air && landed)
        {
            byte phase = (byte) (Flags & 7);
            Air = false;
            pendingSelector = (byte) ((Second ? 54 : 48) + phase - Shift);
            return new(0, false, false, false, true);
        }
        byte emit = 0;
        if ((Flags & 64) != 0 && !emitted && canEmit)
        {
            emit = Second ? (byte) 2 : (byte) 1;
            emitted = true;
        }
        if (!Second && (Flags & 16) != 0 && buffered)
        {
            Second = true;
            buffered = emitted = false;
            pendingSelector = (byte) ((Air ? 61 : 42) - Shift);
            return new(emit, jump, clear, false, true);
        }
        if ((Flags & 128) != 0)
        {
            Cancel();
            return new(emit, jump, clear, true);
        }
        Advance();
        return new(emit, jump, clear, false);
    }
}
