using System;
using System.Text.Json;

namespace XSharp.Engine.Menus;

/// <summary>USA X1 $80:C695..C8DA. This preserves its asymmetric weapon columns,
/// empty-reserve branches and Up-before-Down priority instead of sharing X2's grid rules.</summary>
public sealed class X1PauseMenuController : INativePauseMenuController
{
    /// <summary>$80:C6E9..C70C indexes $1F83 with (HP - 10), not the selected reserve.
    /// Unmapped reads below ten HP latch $1F; reviewed padding/high bytes are zero.
    /// This quirk belongs to the native X1 menu, not the engine's custom reserve policy.</summary>
    public static int ReserveHealthPerStep(X1PauseMenuView view)
    {
        if (view.WeaponEnergy.Length != 8 || view.TankEnergy.Length != 4 || view.Health is < 0 or > 31)
            throw new ArgumentException("Invalid X1 reserve activation view.");
        int value = 0;
        if (view.Health < 10)
            value = 0x1F;
        else if (view.Health < 14)
            value = view.NativeTankBytes.Length == 4 ? view.NativeTankBytes[view.Health - 10] : System.Math.Max(0, view.TankEnergy[view.Health - 10]);
        else if (view.Health is >= 15 and <= 29 && view.Health % 2 != 0)
            value = System.Math.Max(0, view.WeaponEnergy[(view.Health - 15) / 2]);
        else if (view.Health == 31)
            value = 28; // Buster byte $1F98.
        return (value & 15) >= 14 ? 2 : 1;
    }
    public readonly record struct State(int Cursor, int PreviewWeapon);
    public State Snapshot
    {
        get; private set;
    }
    public int Cursor => Snapshot.Cursor;
    public int PreviewWeapon => Snapshot.PreviewWeapon;
    public void Open(int selectedWeapon)
    {
        if ((uint) selectedWeapon > 8)
            throw new ArgumentOutOfRangeException(nameof(selectedWeapon));
        Snapshot = new(selectedWeapon, selectedWeapon);
    }
    public string Capture()
    {
        return JsonSerializer.Serialize(Snapshot);
    }

    public void RestoreCapture(string json)
    {
        Restore(JsonSerializer.Deserialize<State>(json));
    }

    public void ReserveCompleted(int equippedWeapon)
    {
        if ((uint) equippedWeapon > 8)
            throw new ArgumentOutOfRangeException(nameof(equippedWeapon));
        Snapshot = new(equippedWeapon, PreviewWeapon);
    }
    public void Restore(State state)
    {
        if ((uint) state.Cursor > 13 || (uint) state.PreviewWeapon > 8)
            throw new ArgumentException("Invalid X1 menu state.");
        Snapshot = state;
    }
    public NativePauseMenuResult Update(ushort pressed, NativePauseMenuView state, bool exitAllowed)
    {
        if (state is not X1PauseMenuView view || view.WeaponEnergy.Length != 8 || view.TankEnergy.Length != 4)
            throw new ArgumentException("An X1 menu inventory is required.");
        bool Weapon(int cursor) => cursor == 0 || cursor == 9 || cursor is >= 1 and <= 8 && view.WeaponEnergy[cursor - 1] >= 0;
        bool Tank(int cursor) => cursor is >= 10 and <= 13 && (view.NativeTankBytes.Length == 4
            ? (view.NativeTankBytes[cursor - 10] & 128) != 0 && (view.NativeTankBytes[cursor - 10] & 63) != 0 : view.TankEnergy[cursor - 10] > 0);
        int Across(int cursor)
        {
            if (cursor < 5)
            {
                int first = cursor + 5, next = first;
                do
                {
                    if (Weapon(next))
                        return next;
                    next--;
                    if (next < 5)
                        next = 9;
                } while (next != first);
                return cursor;
            }
            if (cursor < 10)
            {
                int next = cursor - 5;
                while (next > 0 && !Weapon(next))
                    next--;
                return next;
            }
            return cursor switch
            {
                10 => Tank(11) ? 11 : 10,
                11 => 10,
                12 => Tank(13) ? 13 : 11,
                _ => 12
            };
        }
        int Up(int cursor)
        {
            if (cursor is >= 5 and < 10)
            {
                int next = cursor;
                do
                {
                    next--;
                    if (next < 5)
                        next = 9;
                    if (Weapon(next))
                        return next;
                } while (next != cursor);
                return cursor;
            }
            int candidate = cursor == 0 ? 12 : cursor - (cursor >= 10 ? 2 : 1);
            while (candidate >= 10 && !Tank(candidate))
                candidate -= 2;
            if (candidate >= 10)
                return candidate;
            if (cursor == 0 || cursor >= 10)
                candidate = 4;
            while (candidate > 0 && !Weapon(candidate))
                candidate--;
            return candidate;
        }
        int Down(int cursor)
        {
            if (cursor is >= 5 and < 10)
            {
                int next = cursor;
                do
                {
                    next++;
                    if (next >= 10)
                        next = 5;
                    if (Weapon(next))
                        return next;
                } while (next != cursor);
                return cursor;
            }
            int candidate = cursor + (cursor >= 10 ? 2 : 1);
            if (cursor < 5)
            {
                while (candidate < 5 && !Weapon(candidate))
                    candidate++;
                if (candidate < 5)
                    return candidate;
                candidate = 10;
            }
            while (candidate < 14)
            {
                if (Tank(candidate))
                    return candidate;
                if (candidate == 13)
                    return Tank(12) ? 12 : 0;
                candidate += 2;
            }
            return 0;
        }
        int old = Cursor, next = old;
        if ((pressed & 0x0300) != 0)
            next = Across(next);
        if ((pressed & 0x0800) != 0)
            next = Up(next);
        else if ((pressed & 0x0400) != 0)
            next = Down(next);
        Snapshot = new(next, next != old && next < 9 ? next : PreviewWeapon);
        int sound = next != old ? 0x2C : -1;
        if ((pressed & 0x4000) != 0 && next >= 10 && view.Health < view.HealthCapacity)
            return new(NativePauseMenuAction.UseTank, next - 10, sound);
        if ((pressed & 0x1000) != 0)
            return next == 9
                ? new(exitAllowed ? NativePauseMenuAction.ExitStage : NativePauseMenuAction.ExitDenied, SoundCommand: exitAllowed ? 0x2D : 0x74, PrecedingSoundCommand: sound)
                : new(NativePauseMenuAction.Close, next < 9 ? next : -1, sound);
        return new(NativePauseMenuAction.None, SoundCommand: sound);
    }
}
