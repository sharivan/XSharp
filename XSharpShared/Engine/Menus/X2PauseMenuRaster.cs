using System;
using System.Collections.Immutable;
using XSharp.Graphics.Snes;

namespace XSharp.Engine.Menus;

/// <summary>Native display units, not mutable gameplay/session objects. -1 means not acquired.</summary>
public sealed record X2PauseMenuView
{
    public int Health { get; init; } = 16;
    public int HealthCapacity { get; init; } = 16;
    public int Lives { get; init; } = 2;
    public int ArmorMask { get; init; }
    public int Cursor { get; init; }
    public int PreviewWeapon { get; init; }
    public ImmutableArray<int> WeaponEnergy { get; init; } = [-1, -1, -1, -1, -1, -1, -1, -1, -1, -1];
    public ImmutableArray<int> TankEnergy { get; init; } = [-1, -1, -1, -1];
}

/// <summary>Original X2 tilemap updates adapted from $00:C838..CB04, DB=$06.
/// Each instance owns scratch buffers; it performs no IO and requires no render/audio device.</summary>
public sealed class X2PauseMenuRaster
{
    private readonly SnesMenuPackage package;
    private readonly byte[] vram = new byte[65536], mask = new byte[256 * 224];

    public X2PauseMenuRaster(SnesMenuPackage package)
    {
        if (package.Manifest.Game != "X2") throw new ArgumentException("An X2 menu package is required.", nameof(package));
        this.package = package;
        Require("bar-positions", 22); Require("label-positions", 24); Require("icon-positions", 24);
        Require("icon-tiles", 24); Require("tank-positions", 8);
        Require("reserve-label-positions", 6);
        if (!package.Manifest.Tables.TryGetValue("reserve-label", out var reserveLabel) || reserveLabel.Length != 5)
            throw new ArgumentException("Invalid native reserve label.");
        for (int cursor = 0; cursor < 16; cursor++) Require($"window-{cursor}", 14);
        for (int index = 0; index < 12; index++)
            if (!package.Manifest.Tables.TryGetValue($"label-{index}", out var label) || label.Length > 31)
                throw new ArgumentException("Missing or oversized native menu label.");
        for (int armor = 0; armor < 16; armor++) _ = package.ArmorObjects(armor);
        for (int weapon = 0; weapon <= 10; weapon++) _ = package.PreviewPalette(weapon);
    }

    private void Require(string name, int length)
    {
        if (!package.Manifest.Tables.TryGetValue(name, out var data) || data.Length != length)
            throw new ArgumentException($"Missing or invalid native menu table: {name}.");
    }
    private int Word(string name, int index)
    {
        byte[] data = package.Manifest.Tables[name]; return data[index * 2] | data[index * 2 + 1] << 8;
    }
    private void Put(int wordAddress, int value)
    {
        if ((uint)wordAddress > 32767) throw new ArgumentException("Menu tilemap address leaves VRAM.");
        vram[wordAddress * 2] = (byte)value; vram[wordAddress * 2 + 1] = (byte)(value >> 8);
    }
    private void Row(int index, int energy)
    {
        int position = Word("label-positions", index);
        foreach (byte tile in package.Manifest.Tables[$"label-{index}"]) Put(position++, tile | 0x2800);
        int icon = Word("icon-positions", index), first = Word("icon-tiles", index);
        Put(icon, first); Put(icon + 1, first + 1); Put(icon + 32, first + 16); Put(icon + 33, first + 17);
        int bar = Word("bar-positions", index), attributes = index >= 8 && index != 10 ? 0x3C00 : 0x2800;
        Put(bar++, attributes | 0x10);
        for (int part = 0; part < 7; part++) Put(bar++, attributes | (0x11 + System.Math.Clamp(energy - part * 4, 0, 4)));
        Put(bar, attributes | 0x16);
    }

    public void Render(Span<uint> pixels, X2PauseMenuView view)
    {
        if (view.HealthCapacity is < 16 or > 32 || view.HealthCapacity % 2 != 0 || view.Health < 0 || view.Health > view.HealthCapacity ||
            view.Lives is < 0 or > 9 || (uint)view.ArmorMask > 15 || (uint)view.Cursor > 15 || (uint)view.PreviewWeapon > 10 ||
            view.WeaponEnergy.IsDefault || view.WeaponEnergy.Length != 10 || view.TankEnergy.IsDefault || view.TankEnergy.Length != 4)
            throw new ArgumentException("Invalid native X2 menu display state.", nameof(view));
        package.Vram.Span.CopyTo(vram);
        Row(10, 28); // Native table index 10 is X.BUSTER; cursor index zero selects it.
        for (int index = 0; index < 10; index++)
        {
            int energy = view.WeaponEnergy[index];
            if (energy is < -1 or > 28) throw new ArgumentException("Invalid weapon energy.");
            if (energy >= 0) Row(index, energy);
        }
        // $00:C9C0: two stacked digit tiles, lives already clamped by the caller's native policy.
        Put(0x58B5, 0x2856 + view.Lives); Put(0x58D5, 0x2866 + view.Lives);
        // $00:CA79: four HP per full bar tile, plus the optional two-HP end tile.
        int at = 0x5912, remaining = view.Health;
        Put(at++, 0x2810);
        for (int part = 0; part < view.HealthCapacity / 4; part++)
        {
            Put(at++, 0x2811 + System.Math.Clamp(remaining, 0, 4)); remaining = System.Math.Max(0, remaining - 4);
        }
        Put(at, view.HealthCapacity % 4 == 0 ? 0x2816 : 0x2817 + remaining);
        // $00:CA0E: mirrored halves of each reserve. The lower row holds the first six units.
        for (int index = 0; index < 4; index++)
        {
            int energy = view.TankEnergy[index];
            if (energy is < -1 or > 14) throw new ArgumentException("Invalid reserve energy.");
            if (energy < 0) continue;
            int tank = Word("tank-positions", index), lower = 0x20 + System.Math.Min(6, energy), upper = 0x27 + System.Math.Max(0, energy - 6);
            Put(tank, 0x2C00 | upper); Put(tank + 1, 0x6C00 | upper);
            Put(tank + 32, 0x2C00 | lower); Put(tank + 33, 0x6C00 | lower);
        }
        // $00:C96C moves SUB.T between BG1 and BG2, so the selection window can dim the correct pane.
        int labelMode = view.Cursor is >= 11 and <= 14 ? 1 : 0;
        int labelAt = Word("reserve-label-positions", labelMode), clearAt = Word("reserve-label-positions", labelMode + 1);
        foreach (byte tile in package.Manifest.Tables["reserve-label"]) { Put(labelAt++, tile | 0x2800); Put(clearAt++, 0); }
        byte[] bounds = SnesHdmaTable.Decode(package.Manifest.Tables[$"window-{view.Cursor}"], 2);
        package.BuildColorMask(bounds, mask);
        package.Render(pixels, vram, package.ArmorObjects(view.ArmorMask).Span, mask, package.PreviewPalette(view.PreviewWeapon).Span);
    }
}
