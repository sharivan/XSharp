using System;
using System.Collections.Generic;

namespace XSharp.Engine.Menus;

/// <summary>A semantic menu element, rather than a crop of a flattened menu image.</summary>
public enum NativeMenuPart { Background, Weapon, Health, Lives, SubTank, ReserveLabel, RideArmor, Avatar, Selection }
public readonly record struct NativeMenuElement(NativeMenuPart Part, int Slot = 0);

/// <summary>HUD entities contribute original tile/OAM operations to a shared batch.
/// A single upload is an output optimization; each element retains its own entity lifecycle.</summary>
public interface INativePauseMenuComposition : INativePauseMenuRaster
{
    IReadOnlyList<NativeMenuElement> Elements { get; }
    void Begin(NativePauseMenuView view);
    void Draw(NativeMenuElement element, NativePauseMenuView view);
    void Complete(Span<uint> pixels, NativePauseMenuView view);
}

public static class NativeMenuElements
{
    public static IReadOnlyList<NativeMenuElement> ForGame(int weapons, int rideArmors = 0)
    {
        var result = new List<NativeMenuElement> { new(NativeMenuPart.Background), new(NativeMenuPart.Weapon, weapons) };
        for (int slot = 0; slot < weapons; slot++) result.Add(new(NativeMenuPart.Weapon, slot));
        result.Add(new(NativeMenuPart.Health));
        result.Add(new(NativeMenuPart.Lives));
        for (int slot = 0; slot < 4; slot++) result.Add(new(NativeMenuPart.SubTank, slot));
        result.Add(new(NativeMenuPart.ReserveLabel));
        for (int slot = 0; slot < rideArmors; slot++) result.Add(new(NativeMenuPart.RideArmor, slot));
        result.Add(new(NativeMenuPart.Avatar));
        result.Add(new(NativeMenuPart.Selection));
        return result.AsReadOnly();
    }
}

/// <summary>Extracted VRAM snapshots can contain already-painted widgets. Remove
/// their owned cells from the background, then let each visible entity restore
/// its source cells before applying its current values. No pixel crops are used.</summary>
internal sealed class NativeMenuTileOwnership
{
    private readonly Dictionary<NativeMenuElement, HashSet<int>> cells = new();
    private HashSet<int> collecting;
    public void Note(int word) => collecting?.Add(word);
    public void Prepare(IReadOnlyList<NativeMenuElement> elements, Action<NativeMenuElement> draw)
    {
        foreach (var element in elements)
        {
            if (element.Part == NativeMenuPart.Background) continue;
            collecting = new();
            draw(element);
            cells.Add(element, collecting);
        }
        collecting = null;
    }
    public void Restore(NativeMenuElement element, ReadOnlySpan<byte> source, Span<byte> target)
    {
        if (collecting != null || !cells.TryGetValue(element, out var words)) return;
        foreach (int word in words) source.Slice(word * 2, 2).CopyTo(target.Slice(word * 2, 2));
    }
    public void ClearBackground(Span<byte> target)
    {
        foreach (var words in cells.Values)
            foreach (int word in words) { target[word * 2] = 0; target[word * 2 + 1] = 0; }
    }
}
