using System;
using System.Collections.Immutable;
using XSharp.Graphics.Snes;

namespace XSharp.Engine.Menus;

public sealed record X1PauseMenuView : NativePauseMenuView
{
    public ImmutableArray<int> NativeTankBytes { get; init; } = [];
    public ImmutableArray<int> DisplayedTankEnergy { get; init; } = [];
    public override bool VisuallyEquals(NativePauseMenuView other)
    {
        return other is X1PauseMenuView view &&
        DisplayedTankEnergy.AsSpan().SequenceEqual(view.DisplayedTankEnergy.AsSpan()) && base.VisuallyEquals(other);
    }

    public X1PauseMenuView()
    {
        WeaponEnergy = [-1, -1, -1, -1, -1, -1, -1, -1];
    }
}

/// <summary>USA X1 $80:CA96..CDB6 tilemap operations, with original DB=$86 data.
/// This compositor requires no ROM, audio backend, engine or device.</summary>
public sealed class X1PauseMenuRaster : INativePauseMenuComposition
{
    private readonly SnesMenuPackage package;
    private readonly NativeMenuTileOwnership ownership = new();
    private readonly byte[] vram = new byte[65536], mask = new byte[256 * 224];
    public X1PauseMenuRaster(SnesMenuPackage package)
    {
        if (package.Manifest.Game != "X1")
            throw new ArgumentException("An X1 menu package is required.");
        this.package = package;
        Require("bar-positions", 18);
        Require("icon-tiles", 9);
        Require("label-positions", 18);
        Require("tank-positions", 8);
        for (int index = 0; index < 9; index++)
        {
            if (!package.Manifest.Tables.TryGetValue($"label-patch-{index}", out var label) || label.Length is < 2 or > 64 || label.Length % 2 != 0)
                throw new ArgumentException("Invalid original X1 label patch.");
            _ = package.PreviewPalette(index);
        }
        for (int cursor = 0; cursor < 14; cursor++)
            Require($"window-{cursor}", 32);
        for (int armor = 0; armor < 16; armor++)
            _ = package.ArmorObjects(armor);
        var full = new X1PauseMenuView
        {
            Health = 32,
            HealthCapacity = 32,
            WeaponEnergy = System.Collections.Immutable.ImmutableArray.CreateRange(System.Linq.Enumerable.Repeat(28, 8)),
            TankEnergy = [14, 14, 14, 14]
        };
        ownership.Prepare(Elements, element =>
        {
            Draw(element, full);
        });
    }
    private void Require(string name, int length)
    {
        if (!package.Manifest.Tables.TryGetValue(name, out var data) || data.Length != length)
            throw new ArgumentException($"Missing or invalid X1 menu table: {name}.");
    }
    private int Word(string name, int index)
    {
        var data = package.Manifest.Tables[name];
        return data[index * 2] | data[index * 2 + 1] << 8;
    }
    private void Put(int word, int value)
    {
        ownership.Note(word);
        if ((uint) word > 32767)
            throw new ArgumentException("X1 menu word leaves VRAM.");
        vram[word * 2] = (byte) value;
        vram[word * 2 + 1] = (byte) (value >> 8);
    }
    private void Row(int index, int energy)
    {
        int bar = Word("bar-positions", index), tile = package.Manifest.Tables["icon-tiles"][index];
        Put(bar - 0x23, 0x1400 | tile);
        Put(bar - 0x22, 0x1400 | tile + 1);
        Put(bar - 3, 0x1410 + tile);
        Put(bar - 2, 0x1411 + tile);
        byte[] text = package.Manifest.Tables[$"label-patch-{index}"];
        int label = Word("label-positions", index);
        for (int at = 0; at < text.Length; at += 2)
            Put(label++, text[at] | text[at + 1] << 8);
        Put(bar - 1, 0x2882);
        for (int part = 0; part < 7; part++)
            Put(bar + part, 0x2883 + System.Math.Clamp(energy - part * 4, 0, 4));
        Put(bar + 7, 0x6882);
    }
    void INativePauseMenuRaster.Render(Span<uint> pixels, NativePauseMenuView view)
    {
        Render(pixels,
        view as X1PauseMenuView ?? throw new ArgumentException("An X1 menu view is required."));
    }

    private bool drawAvatar;
    private static readonly byte[] emptyObjects = MakeEmptyObjects();
    private static byte[] MakeEmptyObjects()
    {
        var objects = new byte[544];
        for (int i = 0; i < 128; i++) objects[i * 4 + 1] = 240;
        return objects;
    }
    public System.Collections.Generic.IReadOnlyList<NativeMenuElement> Elements { get; } = NativeMenuElements.ForGame(8);

    public void Render(Span<uint> pixels, X1PauseMenuView view)
    {
        Begin(view);
        foreach (var element in Elements) Draw(element, view);
        Complete(pixels, view);
    }
    public void Begin(NativePauseMenuView value)
    {
        var view = value as X1PauseMenuView ?? throw new ArgumentException("An X1 menu view is required.");
        if (view.HealthCapacity is < 16 or > 32 || view.HealthCapacity % 2 != 0 || view.Health < 0 || view.Health > view.HealthCapacity ||
            view.Lives is < 0 or > 9 || (uint) view.ArmorMask > 15 || (uint) view.Cursor > 13 || (uint) view.PreviewWeapon > 8 ||
            view.WeaponEnergy.IsDefault || view.WeaponEnergy.Length != 8 || view.TankEnergy.IsDefault || view.TankEnergy.Length != 4)
            throw new ArgumentException("Invalid native X1 menu display state.");
        drawAvatar = false;
        Array.Clear(vram);
        Array.Clear(mask);
    }
    public void Draw(NativeMenuElement element, NativePauseMenuView value)
        {
        ownership.Restore(element, package.Vram.Span, vram);
        var view = (X1PauseMenuView)value;
        int index = element.Slot;
        switch (element.Part)
        {
            case NativeMenuPart.Background: package.Vram.Span.CopyTo(vram); ownership.ClearBackground(vram); break;
            case NativeMenuPart.Weapon:
                int weaponEnergy = index == 8 ? 28 : view.WeaponEnergy[index];
                if (weaponEnergy is < -1 or > 28) throw new ArgumentException("Invalid native weapon energy.");
                if (weaponEnergy >= 0) Row(index, weaponEnergy);
                break;
            case NativeMenuPart.Lives:
        Put(0x5AD9, 0x08E0 + view.Lives);
        Put(0x5AF9, 0x08F0 + view.Lives);
                break;
            case NativeMenuPart.Health:
        int healthAt = 0x5B0B, health = view.Health;
        Put(healthAt++, 0x0882);
        for (int part = 0; part < view.HealthCapacity / 4; part++)
        {
            Put(healthAt++, 0x0883 + System.Math.Clamp(health, 0, 4));
            health = System.Math.Max(0, health - 4);
        }
        Put(healthAt, view.HealthCapacity % 4 == 0 ? 0x4882 : 0x0899 + health);
                break;
            case NativeMenuPart.SubTank:
                {
        if (!view.DisplayedTankEnergy.IsDefaultOrEmpty && view.DisplayedTankEnergy.Length != 4)
            throw new ArgumentException("Invalid X1 displayed reserve slots.");
            int energy = view.DisplayedTankEnergy.IsDefaultOrEmpty ? view.TankEnergy[index] : view.DisplayedTankEnergy[index];
            if (energy is < -1 or > 14)
                throw new ArgumentException("Invalid native reserve energy.");
            if (energy < 0)
                        break;
            int tank = Word("tank-positions", index), upper = 0x1889 + System.Math.Max(0, energy - 6), lower = 0x1892 + System.Math.Min(6, energy);
            Put(tank, upper);
            Put(tank + 1, upper | 0x4000);
            Put(tank + 32, lower);
            Put(tank + 33, lower | 0x4000);
                    break;
        }
            case NativeMenuPart.Selection:
        package.BuildColorMask(SnesHdmaTable.Decode(package.Manifest.Tables[$"window-{view.Cursor}"], 2), mask);
                break;
            case NativeMenuPart.Avatar: drawAvatar = true; break;
    }
}
    public void Complete(Span<uint> pixels, NativePauseMenuView value)
    {
        var view = (X1PauseMenuView)value;
        package.Render(pixels, vram, drawAvatar ? package.ArmorObjects(view.ArmorMask).Span : emptyObjects, mask, package.PreviewPalette(view.PreviewWeapon).Span);
    }
}
