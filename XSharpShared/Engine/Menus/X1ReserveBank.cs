using System;
using System.Collections.Immutable;
using System.Linq;

namespace XSharp.Engine.Menus;

/// <summary>USA X1 $80:C739..C785 and $80:CDB7..CDDA. Packed bytes retain
/// ownership and underflow bits; displayed meters can outlive an ownership bit.</summary>
public sealed class X1ReserveBank
{
    public sealed record State(uint Packed, ImmutableArray<int> Display, int Selected = -1, int Countdown = 0, int Gain = 0);
    public readonly record struct Step(int Health, bool Tick, bool Finished);
    public State Snapshot { get; private set; } = new(0, [-1, -1, -1, -1]);
    public bool Active => Snapshot.Selected >= 0;
    public int Raw(int slot)
    {
        if ((uint) slot > 3)
            throw new ArgumentOutOfRangeException(nameof(slot));
        return (int) (Snapshot.Packed >> (slot * 8) & 255);
    }
    public void Restore(State state)
    {
        if (state == null || state.Display.IsDefault || state.Display.Length != 4 || state.Display.Any(v => v is < -1 or > 14) ||
            state.Selected is < -1 or > 3 || (state.Selected == -1 ? state.Countdown != 0 || state.Gain != 0 : state.Countdown is < 1 or > 4 || state.Gain is < 1 or > 2))
            throw new ArgumentException("Invalid X1 reserve bank state.");
        Snapshot = state;
    }
    public void SetRaw(int slot, int value)
    {
        if ((uint) slot > 3 || (uint) value > 255)
            throw new ArgumentOutOfRangeException(nameof(slot));
        int shift = slot * 8;
        Snapshot = Snapshot with
        {
            Packed = Snapshot.Packed & ~(255u << shift) | (uint) value << shift
        };
    }
    public void OpenMenu()
    {
        if (Active)
            throw new InvalidOperationException("A reserve transfer is still active.");
        Snapshot = Snapshot with
        {
            Display = [-1, -1, -1, -1]
        };
        RefreshOwnedDisplay();
    }
    private void DisplaySlot(int slot)
    {
        Snapshot = Snapshot with
        {
            Display = Snapshot.Display.SetItem(slot, System.Math.Min(14, Raw(slot) & 15))
        };
    }

    private void RefreshOwnedDisplay()
    {
        for (int slot = 0; slot < 4 && (Raw(slot) & 128) != 0; slot++)
            DisplaySlot(slot);
    }
    public bool Begin(int slot, int health, int capacity, int gain)
    {
        if ((uint) slot > 3 || health < 0 || health > capacity || capacity is < 16 or > 32 || gain is < 1 or > 2)
            throw new ArgumentException("Invalid X1 reserve activation.");
        if (Active || health == capacity)
            return false;
        // The original does not test the selected byte for ownership or nonzero energy here.
        Snapshot = Snapshot with
        {
            Selected = slot,
            Countdown = 4,
            Gain = gain
        };
        return true;
    }
    public Step Advance(int health, int capacity)
    {
        if (!Active || health < 0 || health > capacity || capacity is < 16 or > 32)
            throw new InvalidOperationException("Invalid X1 reserve update.");
        if (Snapshot.Countdown > 1)
        {
            Snapshot = Snapshot with
            {
                Countdown = Snapshot.Countdown - 1
            };
            return new(health, false, false);
        }
        int slot = Snapshot.Selected;
        health = System.Math.Min(capacity, health + Snapshot.Gain);
        SetRaw(slot, (Raw(slot) - 1) & 255);
        DisplaySlot(slot);
        bool finished = (Raw(slot) & 15) == 0;
        if (finished)
        {
            for (int next = slot + 1; next < 4 && (Raw(next) & 128) != 0 && (Raw(next) & 15) != 0; next++)
            {
                SetRaw(next - 1, Raw(next));
                SetRaw(next, 128);
            }
            RefreshOwnedDisplay();
            Snapshot = Snapshot with
            {
                Selected = -1,
                Countdown = 0,
                Gain = 0
            };
        }
        else
            Snapshot = Snapshot with
            {
                Countdown = 4
            };
        return new(health, true, finished);
    }
}
