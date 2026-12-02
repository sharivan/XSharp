using System;
using System.Collections.Immutable;

namespace XSharp.Engine.Menus;

/// <summary>Portable native display values, independent of an engine/session or a graphics backend.</summary>
public abstract record NativePauseMenuView
{
    public int Health { get; init; } = 16;
    public int HealthCapacity { get; init; } = 16;
    public int Lives { get; init; } = 2;
    public int ArmorMask
    {
        get; init;
    }
    public int Cursor
    {
        get; init;
    }
    public int PreviewWeapon
    {
        get; init;
    }
    public ImmutableArray<int> WeaponEnergy { get; init; } = [];
    public ImmutableArray<int> TankEnergy { get; init; } = [-1, -1, -1, -1];

    public virtual bool VisuallyEquals(NativePauseMenuView other)
    {
        return other != null && GetType() == other.GetType() &&
        Health == other.Health && HealthCapacity == other.HealthCapacity && Lives == other.Lives && ArmorMask == other.ArmorMask &&
        Cursor == other.Cursor && PreviewWeapon == other.PreviewWeapon && WeaponEnergy.AsSpan().SequenceEqual(other.WeaponEnergy.AsSpan()) &&
        TankEnergy.AsSpan().SequenceEqual(other.TankEnergy.AsSpan());
    }
}

public interface INativePauseMenuRaster
{
    void Render(Span<uint> pixels, NativePauseMenuView view);
}

public enum NativePauseMenuAction
{
    None, Close, UseTank, ExitStage, ExitDenied
}
public readonly record struct NativePauseMenuResult(NativePauseMenuAction Action, int Slot = -1, int SoundCommand = -1, int PrecedingSoundCommand = -1);

public interface INativePauseMenuController
{
    int Cursor
    {
        get;
    }
    int PreviewWeapon
    {
        get;
    }
    void Open(int selectedWeapon);
    NativePauseMenuResult Update(ushort pressed, NativePauseMenuView view, bool exitAllowed);
    string Capture();
    void RestoreCapture(string json);
    void ReserveCompleted(int equippedWeapon)
    {
    }
}
