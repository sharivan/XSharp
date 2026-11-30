using System;
using System.Text.Json;

namespace XSharp.Engine.Menus;

public enum X2PauseMenuAction
{
    None, Close, UseTank, ExitStage, ExitDenied
}
public readonly record struct X2PauseMenuResult(X2PauseMenuAction Action, int Slot = -1, int SoundCommand = -1);

/// <summary>Equipment cursor rules from USA $00:C183..C32E. Inputs use the original
/// mapped pressed word, independent of physical bindings or an engine host.</summary>
public sealed class X2PauseMenuController : INativePauseMenuController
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

    NativePauseMenuResult INativePauseMenuController.Update(ushort pressed, NativePauseMenuView view, bool exitAllowed)
    {
        var result = Update(pressed, view as X2PauseMenuView ?? throw new ArgumentException("An X2 menu view is required."), exitAllowed);
        return new((NativePauseMenuAction) (int) result.Action, result.Slot, result.SoundCommand);
    }
    public void Open(int selectedWeapon)
    {
        if ((uint) selectedWeapon > 10)
            throw new ArgumentOutOfRangeException(nameof(selectedWeapon));
        Snapshot = new(selectedWeapon, selectedWeapon);
    }
    public void Restore(State state)
    {
        if ((uint) state.Cursor > 15 || (uint) state.ReturnWeapon > 10)
            throw new ArgumentException("Invalid X2 menu cursor state.");
        Snapshot = state;
    }
    public X2PauseMenuResult Update(ushort pressed, X2PauseMenuView view, bool exitAllowed)
    {
        if (view.WeaponEnergy.Length != 10 || view.TankEnergy.Length != 4)
            throw new ArgumentException("Invalid X2 inventory.");
        if ((pressed & 0x1000) != 0)
            return Cursor == 15
                ? new(exitAllowed ? X2PauseMenuAction.ExitStage : X2PauseMenuAction.ExitDenied, SoundCommand: exitAllowed ? 0x1D : 0x5A)
                : new(X2PauseMenuAction.Close, Cursor <= 10 ? Cursor : -1);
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
                while (next != 0 && view.WeaponEnergy[next - 1] < 0);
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
            else if ((pressed & 0x4000) != 0)
                return new(X2PauseMenuAction.UseTank, tank);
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
        return new(X2PauseMenuAction.None, SoundCommand: changed ? 0x1C : -1);
    }
}
