using System;
using XSharp.Graphics.Snes;

namespace XSharp.Engine.Menus;

/// <summary>Native display units, not mutable gameplay/session objects. -1 means not acquired.</summary>
public sealed record X2PauseMenuView : NativePauseMenuView
{
    public int ZeroPartsMask
    {
        get; init;
    }
    /// <summary>Presented HDMA selection; -1 uses Cursor for a settled/static view.
    /// X2 alternates two window tables, one NMI behind its palette/tile updates.</summary>
    public int HdmaCursor { get; init; } = -1;
    public X2PauseMenuView()
    {
        WeaponEnergy = [-1, -1, -1, -1, -1, -1, -1, -1, -1, -1];
    }
    public override bool VisuallyEquals(NativePauseMenuView other)
    {
        return other is X2PauseMenuView view && ZeroPartsMask == view.ZeroPartsMask && HdmaCursor == view.HdmaCursor && base.VisuallyEquals(other);
    }
}

/// <summary>Original X2 tilemap updates adapted from $00:C838..CB04, DB=$06.
/// Each instance owns scratch buffers; it performs no IO and requires no render/audio device.</summary>
public sealed class X2PauseMenuRaster : INativePauseMenuComposition
{
    void INativePauseMenuRaster.Render(Span<uint> pixels, NativePauseMenuView view)
    {
        Render(pixels,
        view as X2PauseMenuView ?? throw new ArgumentException("An X2 menu view is required.", nameof(view)));
    }

    private readonly SnesMenuPackage package;
    private readonly NativeMenuTileOwnership ownership = new();
    private readonly byte[] vram = new byte[65536], mask = new byte[256 * 224];
    private readonly byte[][] objectProjections = new byte[16 * 8][];

    public X2PauseMenuRaster(SnesMenuPackage package)
    {
        if (package.Manifest.Game != "X2")
            throw new ArgumentException("An X2 menu package is required.", nameof(package));
        this.package = package;
        Require("bar-positions", 22);
        Require("label-positions", 24);
        Require("icon-positions", 24);
        Require("icon-tiles", 24);
        Require("tank-positions", 8);
        Require("reserve-label-positions", 6);
        if (!package.Manifest.Tables.TryGetValue("reserve-label", out var reserveLabel) || reserveLabel.Length != 5)
            throw new ArgumentException("Invalid native reserve label.");
        for (int cursor = 0; cursor < 16; cursor++)
            Require($"window-{cursor}", 14);
        for (int index = 0; index < 12; index++)
            if (!package.Manifest.Tables.TryGetValue($"label-{index}", out var label) || label.Length > 31)
                throw new ArgumentException("Missing or oversized native menu label.");
        // Compose the optional native overlay during precache, not during menu rendering.
        for (int parts = 0; parts < 8; parts++)
            _ = package.ZeroPartObjects(parts);
        for (int armor = 0; armor < 16; armor++)
            for (int parts = 0; parts < 8; parts++)
            {
                byte[] objects = package.ArmorObjects(armor).ToArray();
                if (parts != 0)
                    AppendZeroParts(objects, package.ZeroPartObjects(parts).Span);
                objectProjections[armor * 8 + parts] = objects;
            }
        for (int weapon = 0; weapon <= 10; weapon++)
            _ = package.PreviewPalette(weapon);
        var full = new X2PauseMenuView
        {
            Health = 32,
            HealthCapacity = 32,
            WeaponEnergy = System.Collections.Immutable.ImmutableArray.CreateRange(System.Linq.Enumerable.Repeat(28, 10)),
            TankEnergy = [14, 14, 14, 14]
        };
        ownership.Prepare(Elements, element =>
        {
            Draw(element, full);
            if (element.Part == NativeMenuPart.ReserveLabel) Draw(element, full with { Cursor = 11 });
        });
    }

    private void Require(string name, int length)
    {
        if (!package.Manifest.Tables.TryGetValue(name, out var data) || data.Length != length)
            throw new ArgumentException($"Missing or invalid native menu table: {name}.");
    }
    private int Word(string name, int index)
    {
        byte[] data = package.Manifest.Tables[name];
        return data[index * 2] | data[index * 2 + 1] << 8;
    }
    private static void AppendZeroParts(Span<byte> target, ReadOnlySpan<byte> source)
    {
        int destination = 0;
        for (int index = 0; index < 128; index++)
            if (target[index * 4 + 1] < 224)
                destination = index + 1;
        for (int index = 0; index < 128; index++)
        {
            // $00:C5AB uses OBJ attribute $35 for the three recovered-part boxes;
            // $33 belongs to X's armor avatar. Preserve flips, priority and size bits.
            if (source[index * 4 + 1] >= 224 || (source[index * 4 + 3] & 0x3F) != 0x35)
                continue;
            if (destination >= 128)
                throw new ArgumentException("Native Zero-part overlay exceeds OAM capacity.");
            source.Slice(index * 4, 4).CopyTo(target.Slice(destination * 4, 4));
            int high = source[512 + index / 4] >> (index % 4 * 2) & 3, shift = destination % 4 * 2;
            int at = 512 + destination / 4;
            target[at] = (byte) ((target[at] & ~(3 << shift)) | high << shift);
            destination++;
        }
    }
    private void Put(int wordAddress, int value)
    {
        ownership.Note(wordAddress);
        if ((uint) wordAddress > 32767)
            throw new ArgumentException("Menu tilemap address leaves VRAM.");
        vram[wordAddress * 2] = (byte) value;
        vram[wordAddress * 2 + 1] = (byte) (value >> 8);
    }
    private void Row(int index, int energy)
    {
        int position = Word("label-positions", index);
        foreach (byte tile in package.Manifest.Tables[$"label-{index}"])
            Put(position++, tile | 0x2800);
        int icon = Word("icon-positions", index), first = Word("icon-tiles", index);
        Put(icon, first);
        Put(icon + 1, first + 1);
        Put(icon + 32, first + 16);
        Put(icon + 33, first + 17);
        int bar = Word("bar-positions", index), attributes = index >= 8 && index != 10 ? 0x3C00 : 0x2800;
        Put(bar++, attributes | 0x10);
        for (int part = 0; part < 7; part++)
            Put(bar++, attributes | (0x11 + System.Math.Clamp(energy - part * 4, 0, 4)));
        Put(bar, attributes | 0x16);
    }

    private bool drawAvatar;
    private static readonly byte[] emptyObjects = MakeEmptyObjects();
    private static byte[] MakeEmptyObjects()
    {
        var objects = new byte[544];
        for (int i = 0; i < 128; i++) objects[i * 4 + 1] = 240;
        return objects;
    }
    public System.Collections.Generic.IReadOnlyList<NativeMenuElement> Elements { get; } = NativeMenuElements.ForGame(10);

    public void Render(Span<uint> pixels, X2PauseMenuView view)
    {
        Begin(view);
        foreach (var element in Elements) Draw(element, view);
        Complete(pixels, view);
    }
    public void Begin(NativePauseMenuView value)
    {
        var view = value as X2PauseMenuView ?? throw new ArgumentException("An X2 menu view is required.");
        if (view.HealthCapacity is < 16 or > 32 || view.HealthCapacity % 2 != 0 || view.Health < 0 || view.Health > view.HealthCapacity ||
            view.Lives is < 0 or > 9 || (uint) view.ArmorMask > 15 || (uint) view.ZeroPartsMask > 7 || (uint) view.Cursor > 15 || view.HdmaCursor is < -1 or > 15 || (uint) view.PreviewWeapon > 10 ||
            view.WeaponEnergy.IsDefault || view.WeaponEnergy.Length != 10 || view.TankEnergy.IsDefault || view.TankEnergy.Length != 4)
            throw new ArgumentException("Invalid native X2 menu display state.", nameof(view));
        drawAvatar = false;
        Array.Clear(vram);
        Array.Clear(mask);
    }
    public void Draw(NativeMenuElement element, NativePauseMenuView value)
        {
        ownership.Restore(element, package.Vram.Span, vram);
        var view = (X2PauseMenuView)value;
        int index = element.Slot;
        switch (element.Part)
        {
            case NativeMenuPart.Background: package.Vram.Span.CopyTo(vram); ownership.ClearBackground(vram); break;
            case NativeMenuPart.Weapon:
                int weaponEnergy = index == 10 ? 28 : view.WeaponEnergy[index];
                if (weaponEnergy is < -1 or > 28) throw new ArgumentException("Invalid weapon energy.");
                if (weaponEnergy >= 0) Row(index, weaponEnergy);
                break;
            case NativeMenuPart.Lives:
        Put(0x58B5, 0x2856 + view.Lives);
        Put(0x58D5, 0x2866 + view.Lives);
                break;
            case NativeMenuPart.Health:
        int at = 0x5912, remaining = view.Health;
        Put(at++, 0x2810);
        for (int part = 0; part < view.HealthCapacity / 4; part++)
        {
            Put(at++, 0x2811 + System.Math.Clamp(remaining, 0, 4));
            remaining = System.Math.Max(0, remaining - 4);
        }
        Put(at, view.HealthCapacity % 4 == 0 ? 0x2816 : 0x2817 + remaining);
                break;
            case NativeMenuPart.SubTank:
        {
            int energy = view.TankEnergy[index];
            if (energy is < -1 or > 14)
                throw new ArgumentException("Invalid reserve energy.");
            if (energy < 0)
                        break;
            int tank = Word("tank-positions", index), lower = 0x20 + System.Math.Min(6, energy), upper = 0x27 + System.Math.Max(0, energy - 6);
            Put(tank, 0x2C00 | upper);
            Put(tank + 1, 0x6C00 | upper);
            Put(tank + 32, 0x2C00 | lower);
            Put(tank + 33, 0x6C00 | lower);
                    break;
        }
            case NativeMenuPart.ReserveLabel:
        int labelMode = view.Cursor is >= 11 and <= 14 ? 1 : 0;
        int labelAt = Word("reserve-label-positions", labelMode), clearAt = Word("reserve-label-positions", labelMode + 1);
        foreach (byte tile in package.Manifest.Tables["reserve-label"])
        {
            Put(labelAt++, tile | 0x2800);
            Put(clearAt++, 0);
        }
                break;
            case NativeMenuPart.Selection:
                package.BuildColorMask(SnesHdmaTable.Decode(package.Manifest.Tables[$"window-{(view.HdmaCursor < 0 ? view.Cursor : view.HdmaCursor)}"], 2), mask);
                break;
            case NativeMenuPart.Avatar: drawAvatar = true; break;
        }
    }
    public void Complete(Span<uint> pixels, NativePauseMenuView value)
    {
        var view = (X2PauseMenuView)value;
        // $00:C534..C57A hides incomplete parts after all eight Maverick weapons;
        // the complete set remains visible. This is story inventory, not character selection.
        bool allWeapons = true;
        for (int index = 0; index < 8; index++)
            allWeapons &= view.WeaponEnergy[index] >= 0;
        int visibleParts = allWeapons && view.ZeroPartsMask != 7 ? 0 : view.ZeroPartsMask;
        package.Render(pixels, vram, drawAvatar ? objectProjections[view.ArmorMask * 8 + visibleParts] : emptyObjects, mask, package.PreviewPalette(view.PreviewWeapon).Span);
    }
}
