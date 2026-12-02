using System;

namespace XSharp.Engine.Players;

/// <summary>X3 USA $04:CE3C damage, $04:87FA allocation and $01:8671 effect.
/// The host calls TryAllocate at hurt recovery, then Advance once per simulated update.
/// Neither the damage protocol nor the animation clock depends on rendering/audio.</summary>
public sealed class X3BodyBarrierControl
{
    public readonly record struct State(byte Flags, bool Allocated, bool Initialized, byte Phase,
        ushort Lifetime, byte Flicker, byte Selector, ushort Script, byte Remaining, bool Visible);

    private byte flags, phase, flicker;
    private ushort lifetime;
    private bool initialized;
    private X3WeaponAnimation animation = new();
    public bool Active
    {
        get; private set;
    }
    public bool Pending => (flags & 0xA0) != 0;
    public bool Visible { get; private set;
    }
    public byte Image => initialized ? (byte) (animation.Frame & 127) : (byte) 0;
    public State Snapshot => new(flags, Active, initialized, phase, lifetime, flicker,
        initialized ? animation.Selector : (byte) 0, initialized ? animation.Address : (ushort) 0,
        initialized ? animation.Remaining : (byte) 0, Visible);

    /// <summary>Only accepted positive damage reaches this helper. The first hit requests
    /// an effect; a pending request alone does not grant the active barrier's extra reduction.</summary>
    public int ApplyDamage(int damage, bool enhanced)
    {
        if (damage <= 0)
            return damage;
        int reduced = damage / 2;
        if ((flags & 0xC0) == 0xC0)
        {
            reduced--;
            flags &= 0x7F;
        }
        else if ((flags & 0x30) == 0x30)
            reduced -= 2;
        else
            flags |= enhanced ? (byte) 0x20 : (byte) 0x80;
        return System.Math.Max(1, reduced);
    }

    /// <summary>$04:87FA is a hurt-recovery callback, not a per-frame allocator.
    /// A full effect pool drops this attempt without clearing the pending request.</summary>
    public bool TryAllocate(bool slotAvailable = true)
    {
        byte mask = (flags & 0x80) != 0 ? (byte) 0x40 : (flags & 0x20) != 0 ? (byte) 0x10 : (byte) 0;
        if (mask == 0)
            return false;
        if ((flags & mask) != 0)
        {
            flags &= 0x5F;
            return false;
        }
        if (!slotAvailable)
            return false;
        flags |= mask;
        Active = true;
        initialized = Visible = false;
        phase = flicker = 0;
        lifetime = 0;
        return true;
    }

    public void Advance(bool cancelled = false)
    {
        Visible = false;
        if (!Active)
            return;
        if (cancelled)
        {
            Reset();
            return;
        }
        if (!initialized)
        {
            initialized = true;
            phase = 0;
            flicker = 3;
            lifetime = 300;
            animation.Set(101, 0);
        }
        if (phase == 0)
        {
            if (animation.Marker)
            {
                bool enhanced = (flags & 0x30) != 0;
                phase = enhanced ? (byte) 4 : (byte) 2;
                animation.Set(101, enhanced ? (byte) 2 : (byte) 1);
            }
            animation.Advance();
            Visible = true;
            return;
        }
        if (--lifetime == 0 || phase == 2 && (flags & 0x80) == 0)
        {
            Reset();
            return;
        }
        animation.Advance();
        if (--flicker == 0)
        {
            flicker = 3;
            Visible = true;
        }
    }

    public void Reset()
    {
        flags = phase = flicker = 0;
        lifetime = 0;
        Active = initialized = Visible = false;
    }

    /// <summary>Validate the whole snapshot before replacing any live state.</summary>
    public void Restore(State state)
    {
        if ((state.Flags & 15) != 0 || state.Phase is not (0 or 2 or 4) ||
            state.Initialized && (!state.Allocated || state.Lifetime is 0 or > 300 || state.Flicker is 0 or > 3) ||
            state.Allocated && (state.Flags & 0x50) is not (0x40 or 0x10) ||
            !state.Initialized && (state.Phase != 0 || state.Lifetime != 0 || state.Flicker != 0 ||
                state.Selector != 0 || state.Script != 0 || state.Remaining != 0 || state.Visible) ||
            !state.Allocated && (state.Flags & 0x50) != 0 ||
            state.Initialized && state.Selector != state.Phase / 2)
            throw new ArgumentException("Invalid X3 body-barrier snapshot.");
        var restored = new X3WeaponAnimation();
        if (state.Initialized)
        {
            restored.Restore(101, state.Selector, state.Script, state.Remaining);
            var script = X3BusterAnimationData.Get(101, state.Selector);
            if (state.Remaining > script.Entries[(state.Script - script.Address) / 3].Duration ||
                state.Phase == 2 && (state.Flags & 0x40) == 0 || state.Phase == 4 && (state.Flags & 0x10) == 0)
                throw new ArgumentException("Invalid X3 body-barrier animation/allocation state.");
        }
        flags = state.Flags;
        phase = state.Phase;
        flicker = state.Flicker;
        lifetime = state.Lifetime;
        Active = state.Allocated;
        initialized = state.Initialized;
        Visible = state.Visible;
        animation = restored;
    }
}
