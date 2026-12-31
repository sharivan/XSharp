using System;
using XSharp.Graphics.Snes;

namespace XSharp.Engine.Menus;

public sealed record X3PauseMenuView : NativePauseMenuView
{
    public bool PlayingZero { get; init; }
    public int RideArmorMask
    {
        get; init;
    }
    public X3PauseMenuView()
    {
        WeaponEnergy = [-1, -1, -1, -1, -1, -1, -1, -1, -1];
    }
    public override bool VisuallyEquals(NativePauseMenuView other)
    {
        return other is X3PauseMenuView view && PlayingZero == view.PlayingZero &&
            RideArmorMask == view.RideArmorMask && base.VisuallyEquals(other);
    }
}

/// <summary>USA X3 $00:D113..D5B8 with DB=$06 tables. Selection changes tile palettes;
/// its color-math window is not the X1/X2 cursor window. The Intro disables the partner page for either pilot.</summary>
public sealed class X3PauseMenuRaster : INativePauseMenuComposition
{
    private readonly SnesMenuPackage package;
    private readonly byte[] partnerOnly;
    private readonly NativeMenuTileOwnership ownership = new();
    private readonly byte[] vram = new byte[65536];
    public X3PauseMenuRaster(SnesMenuPackage package)
    {
        if (package.Manifest.Game != "X3")
            throw new ArgumentException("An X3 menu package is required.");
        this.package = package;
        // The $1878 avatar is on the right. Keep the $1898 companion
        // indicator on the left when the engine supplies the Zero pose.
        partnerOnly = package.ArmorObjects(0).ToArray();
        for (int i = 0; i < 512; i += 4)
            if (partnerOnly[i] >= 128) partnerOnly[i + 1] = 240;
        Require("bar-positions", 22);
        Require("label-positions", 24);
        Require("icon-positions", 24);
        Require("icon-tiles", 24);
        Require("tank-positions", 8);
        Require("ride-armor-positions", 8);
        Require("ride-armor-tiles", 8);
        Require("cursor-row-indices", 11);
        Require("reserve-label-position", 2);
        Require("reserve-label", 5);
        for (int index = 0; index < 12; index++)
            if (!package.Manifest.Tables.TryGetValue($"label-{index}", out var label) || label.Length > 31)
                throw new ArgumentException("Invalid X3 menu label.");
        for (int mask = 0; mask < 16; mask++)
            _ = package.ArmorObjects(mask);
        for (int preview = 0; preview <= 9; preview++)
            _ = package.PreviewPalette(preview);
        var full = new X3PauseMenuView
        {
            Health = 32,
            HealthCapacity = 32,
            WeaponEnergy = System.Collections.Immutable.ImmutableArray.CreateRange(System.Linq.Enumerable.Repeat(28, 9)),
            TankEnergy = [14, 14, 14, 14]
        };
        ownership.Prepare(Elements, element =>
        {
            Draw(element, full);
        });
    }
    private void Require(string name, int length)
    {
        if (!package.Manifest.Tables.TryGetValue(name, out var bytes) || bytes.Length != length)
            throw new ArgumentException($"Missing or invalid X3 menu table: {name}.");
    }
    private int Word(string name, int index)
    {
        var bytes = package.Manifest.Tables[name];
        return bytes[index * 2] | bytes[index * 2 + 1] << 8;
    }
    private void Put(int word, int value)
    {
        ownership.Note(word);
        if ((uint) word > 32767)
            throw new ArgumentException("X3 menu write leaves VRAM.");
        vram[word * 2] = (byte) value;
        vram[word * 2 + 1] = (byte) (value >> 8);
    }
    private void Icon(int position, int first)
    {
        Put(position, first);
        Put(position + 1, first + 1);
        Put(position + 32, first + 16);
        Put(position + 33, first + 17);
    }
    private void LabelAndIcon(int row, bool selected)
    {
        int position = Word("label-positions", row), attr = selected ? 0x3000 : 0x3C00;
        foreach (byte tile in package.Manifest.Tables[$"label-{row}"])
            Put(position++, attr | tile);
        Icon(Word("icon-positions", row), Word("icon-tiles", row) | (selected ? 0x2800 : 0x3400));
    }
    private void Bar(int row, int energy, bool selected)
    {
        int at = Word("bar-positions", row), attr = selected ? 0x3000 : 0x3C00;
        Put(at++, attr | 0x10);
        for (int part = 0; part < 7; part++)
            Put(at++, attr | (0x11 + System.Math.Clamp(energy - part * 4, 0, 4)));
        Put(at, attr | 0x16);
    }
    void INativePauseMenuRaster.Render(Span<uint> pixels, NativePauseMenuView view)
    {
        Render(pixels,
        view as X3PauseMenuView ?? throw new ArgumentException("An X3 menu view is required."));
    }

    private bool drawAvatar;
    private static readonly byte[] emptyObjects = MakeEmptyObjects();
    private static byte[] MakeEmptyObjects()
    {
        var objects = new byte[544];
        for (int i = 0; i < 128; i++) objects[i * 4 + 1] = 240;
        return objects;
    }
    public System.Collections.Generic.IReadOnlyList<NativeMenuElement> Elements { get; } = NativeMenuElements.ForGame(9, 4);

    public void Render(Span<uint> pixels, X3PauseMenuView view)
    {
        Begin(view);
        foreach (var element in Elements) Draw(element, view);
        Complete(pixels, view);
    }
    public void Begin(NativePauseMenuView value)
    {
        var view = value as X3PauseMenuView ?? throw new ArgumentException("An X3 menu view is required.");
        if (view.HealthCapacity is < 16 or > 32 || view.HealthCapacity % 2 != 0 || view.Health < 0 || view.Health > view.HealthCapacity ||
            view.Lives is < 0 or > 9 || (uint) view.ArmorMask > 15 || (uint) view.RideArmorMask > 15 || (uint) view.Cursor > 15 ||
            (uint) view.PreviewWeapon > 9 || view.Cursor == 10 || view.WeaponEnergy.Length != 9 || view.TankEnergy.Length != 4)
            throw new ArgumentException("Invalid native X3 menu state.");
        drawAvatar = false;
        Array.Clear(vram);
    }
    public void Draw(NativeMenuElement element, NativePauseMenuView value)
        {
        ownership.Restore(element, package.Vram.Span, vram);
        var view = (X3PauseMenuView)value;
        int index = element.Slot;
        switch (element.Part)
        {
            case NativeMenuPart.Background: package.Vram.Span.CopyTo(vram); ownership.ClearBackground(vram); break;
            case NativeMenuPart.Weapon:
                int row = index == 9 ? 10 : index;
                int weaponEnergy = index == 9 ? 28 : view.WeaponEnergy[index];
                if (weaponEnergy is < -1 or > 28) throw new ArgumentException("Invalid X3 weapon energy.");
                if (weaponEnergy >= 0)
                {
                    Bar(row, weaponEnergy, view.Cursor == (index == 9 ? 0 : index + 1));
                    LabelAndIcon(row, view.Cursor == (index == 9 ? 0 : index + 1));
        }
                break;
            case NativeMenuPart.Lives:
        Put(0x58B5, 0x3056 + view.Lives);
        Put(0x58D5, 0x3066 + view.Lives);
                break;
            case NativeMenuPart.Health:
        int hp = 0x5953;
        Put(hp++, 0x3010);
        for (int part = 0; part < view.HealthCapacity / 4; part++)
            Put(hp++, 0x3011 + System.Math.Clamp(view.Health - part * 4, 0, 4));
        Put(hp, view.HealthCapacity % 4 == 0 ? 0x3016 : 0x3017 + System.Math.Max(0, view.Health - view.HealthCapacity / 4 * 4));
                break;
            case NativeMenuPart.SubTank:
                {
                    int energy = view.TankEnergy[index];
                    if (energy is < -1 or > 14) throw new ArgumentException("Invalid X3 reserve energy.");
                    if (energy < 0) break;
                    int at = Word("tank-positions", index), attr = view.Cursor == index + 11 ? 0x2C00 : 0x3800;
                    int upper = attr | (0x27 + System.Math.Max(0, energy - 6)), lower = attr | (0x20 + System.Math.Min(6, energy));
                    Put(at, upper); Put(at + 1, upper | 0x4000);
                    Put(at + 32, lower); Put(at + 33, lower | 0x4000);
                    break;
                }
            case NativeMenuPart.ReserveLabel:
                LabelAndIcon(11, view.Cursor == 15);
                int labelAt = Word("reserve-label-position", 0), labelAttr = view.Cursor is >= 11 and <= 14 ? 0x3000 : 0x3C00;
                foreach (byte tile in package.Manifest.Tables["reserve-label"]) Put(labelAt++, labelAttr | tile);
                break;
            case NativeMenuPart.RideArmor:
                if ((view.RideArmorMask & 1 << index) != 0)
                {
                    int at = Word("ride-armor-positions", index), first = Word("ride-armor-tiles", index);
                    Put(at, first); Put(at + 1, first + 1); Put(at + 32, 0x2C95); Put(at + 33, 0x2C96);
                }
                break;
            case NativeMenuPart.Avatar: drawAvatar = true; break;
    }
}
    public void Complete(Span<uint> pixels, NativePauseMenuView value)
    {
        var view = (X3PauseMenuView)value;
        ReadOnlySpan<byte> objects = !drawAvatar ? emptyObjects :
            view.PlayingZero ? partnerOnly : package.ArmorObjects(view.ArmorMask).Span;
        package.Render(pixels, vram, objects, paletteOverride: package.PreviewPalette(view.PreviewWeapon).Span);
    }
}
