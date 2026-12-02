using System;
using System.Text.Json;

namespace XSharp.Engine.Menus;

/// <summary>Equipment cursor rules from USA X3 $00:C6D6..C995. Inputs use the original
/// mapped pressed word. The original unused tenth weapon is unavailable; Zero/page keys are disabled.</summary>
public sealed class X3PauseMenuController : INativePauseMenuController
{
    public readonly record struct State(int Cursor, int ReturnWeapon);
    public State Snapshot
    {
        get; private set;
    }
    public int Cursor => Snapshot.Cursor;
    public int PreviewWeapon => Cursor <= 10 ? Cursor : Snapshot.ReturnWeapon;
    public string Capture()
    {
        return JsonSerializer.Serialize(Snapshot);
    }

    public void RestoreCapture(string json)
    {
        Restore(JsonSerializer.Deserialize<State>(json));
    }

    public void Open(int selectedWeapon)
    {
        if ((uint) selectedWeapon > 9)
            throw new ArgumentOutOfRangeException(nameof(selectedWeapon));
        Snapshot = new(selectedWeapon, selectedWeapon);
    }
    public void Restore(State state)
    {
        if ((uint) state.Cursor > 15 || state.Cursor == 10 || (uint) state.ReturnWeapon > 9)
            throw new ArgumentException("Invalid X3 menu cursor state.");
        Snapshot = state;
    }
    public NativePauseMenuResult Update(ushort pressed, NativePauseMenuView state, bool exitAllowed)
    {
        var view = state as X3PauseMenuView ?? throw new ArgumentException("An X3 menu view is required.");
        if (view.WeaponEnergy.Length != 9 || view.TankEnergy.Length != 4)
            throw new ArgumentException("Invalid X3 inventory.");
        if ((pressed & 0x1000) != 0)
            return Cursor == 15
                ? new(exitAllowed ? NativePauseMenuAction.ExitStage : NativePauseMenuAction.ExitDenied, SoundCommand: exitAllowed ? 0x1D : 0x5A)
                : new(NativePauseMenuAction.Close, Cursor <= 10 ? Cursor : -1);
        int next = Cursor, returnWeapon = Snapshot.ReturnWeapon;
        bool HasTank(int index) => index is >= 0 and < 4 && view.TankEnergy[index] >= 0;
        if (Cursor <= 10)
        {
            int direction = (pressed & 0x0400) != 0 ? 1 : (pressed & 0x0800) != 0 ? -1 : 0;
            if (direction != 0)
            {
                do
                {
                    next = (next + direction + 11) % 11;
                }
                while (next == 10 || next != 0 && view.WeaponEnergy[next - 1] < 0);
            }
            else if ((pressed & 0x0100) != 0)
            {
                returnWeapon = Cursor;
                next = HasTank(0) ? 11 : 15;
            }
            else if ((pressed & 0x0200) != 0)
            {
                returnWeapon = Cursor;
                next = 15;
            }
        }
        else if (Cursor <= 14)
        {
            int tank = Cursor - 11;
            if ((pressed & 0x0C00) != 0)
                next = HasTank(tank ^ 2) ? 11 + (tank ^ 2) : 15;
            else if ((pressed & 0x0200) != 0)
                next = (tank & 1) == 0 ? returnWeapon : HasTank(tank - 1) ? Cursor - 1 : 15;
            else if ((pressed & 0x0100) != 0)
                next = (tank & 1) == 1 || !HasTank(tank + 1) ? 15 : Cursor + 1;
            else if ((pressed & 0x4000) != 0 && view.Health < view.HealthCapacity && view.TankEnergy[tank] > 0)
                return new(NativePauseMenuAction.UseTank, tank);
        }
        else
        {
            if ((pressed & 0x0100) != 0)
                next = returnWeapon;
            else if ((pressed & 0x0200) != 0)
                next = HasTank(0) ? 11 : returnWeapon;
        }
        bool changed = next != Cursor;
        Snapshot = new(next, returnWeapon);
        return new(NativePauseMenuAction.None, SoundCommand: changed ? 0x1C : -1);
    }
}
