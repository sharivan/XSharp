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
public sealed class X1PauseMenuRaster : INativePauseMenuRaster
{
    private readonly SnesMenuPackage package;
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

    public void Render(Span<uint> pixels, X1PauseMenuView view)
    {
        if (view.HealthCapacity is < 16 or > 32 || view.HealthCapacity % 2 != 0 || view.Health < 0 || view.Health > view.HealthCapacity ||
            view.Lives is < 0 or > 9 || (uint) view.ArmorMask > 15 || (uint) view.Cursor > 13 || (uint) view.PreviewWeapon > 8 ||
            view.WeaponEnergy.IsDefault || view.WeaponEnergy.Length != 8 || view.TankEnergy.IsDefault || view.TankEnergy.Length != 4)
            throw new ArgumentException("Invalid native X1 menu display state.");
        package.Vram.Span.CopyTo(vram);
        Row(8, 28);
        for (int index = 0; index < 8; index++)
        {
            int energy = view.WeaponEnergy[index];
            if (energy is < -1 or > 28)
                throw new ArgumentException("Invalid native weapon energy.");
            if (energy >= 0)
                Row(index, energy);
        }
        Put(0x5AD9, 0x08E0 + view.Lives);
        Put(0x5AF9, 0x08F0 + view.Lives);
        int healthAt = 0x5B0B, health = view.Health;
        Put(healthAt++, 0x0882);
        for (int part = 0; part < view.HealthCapacity / 4; part++)
        {
            Put(healthAt++, 0x0883 + System.Math.Clamp(health, 0, 4));
            health = System.Math.Max(0, health - 4);
        }
        Put(healthAt, view.HealthCapacity % 4 == 0 ? 0x4882 : 0x0899 + health);
        if (!view.DisplayedTankEnergy.IsDefaultOrEmpty && view.DisplayedTankEnergy.Length != 4)
            throw new ArgumentException("Invalid X1 displayed reserve slots.");
        for (int index = 0; index < 4; index++)
        {
            int energy = view.DisplayedTankEnergy.IsDefaultOrEmpty ? view.TankEnergy[index] : view.DisplayedTankEnergy[index];
            if (energy is < -1 or > 14)
                throw new ArgumentException("Invalid native reserve energy.");
            if (energy < 0)
                continue;
            int tank = Word("tank-positions", index), upper = 0x1889 + System.Math.Max(0, energy - 6), lower = 0x1892 + System.Math.Min(6, energy);
            Put(tank, upper);
            Put(tank + 1, upper | 0x4000);
            Put(tank + 32, lower);
            Put(tank + 33, lower | 0x4000);
        }
        package.BuildColorMask(SnesHdmaTable.Decode(package.Manifest.Tables[$"window-{view.Cursor}"], 2), mask);
        package.Render(pixels, vram, package.ArmorObjects(view.ArmorMask).Span, mask, package.PreviewPalette(view.PreviewWeapon).Span);
    }
}
