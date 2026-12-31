using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.IO;
using Vector = XSharp.Math.Fixed.Geometry.Vector;

namespace XSharp.Engine.Games;

/// <summary>Maps X2 tank placements to saved ownership flags. The four
/// reserve meter indices are acquisition order and do not identify a stage.</summary>
public sealed class X2TankPlacements
{
    private readonly Dictionary<string, (PersistentItemKind Kind, byte Mask)> entries = new(StringComparer.Ordinal);

    public X2TankPlacements(LevelPackage package, string levelId)
    {
        if (package is not { Game: OriginalGame.X2, NativeControllersEnabled: true } ||
            !package.Entries.TryGetValue("events/native.json", out var events) || events.ValueKind != JsonValueKind.Array)
            return;

        static int? Number(JsonElement entry, string field) => entry.TryGetProperty(field, out var value) &&
            value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int number) ? number : null;

        foreach (var record in events.EnumerateArray())
        {
            if (record.ValueKind != JsonValueKind.Object || Number(record, "type") != 0)
                continue;
            int? id = Number(record, "id");
            if (id is not (5 or 11) || Number(record, "x") is not int x || Number(record, "y") is not int y ||
                x is < 0 or > short.MaxValue || y is < 0 or > short.MaxValue)
                continue;
            var kind = id == 11 ? PersistentItemKind.HeartTank : PersistentItemKind.SubTank;
            string key = Item.SessionItemId(levelId, kind, new Vector(x, y));
            // Exactly one native bit must describe the placement. Conflicting
            // overlays stay unbound, even if a third record repeats the first.
            int mask = Number(record, "subtype") ?? 0;
            if (mask is < 1 or > 255 || !BitOperations.IsPow2(mask) || id == 5 && mask < 16 ||
                entries.TryGetValue(key, out var old) && old.Mask != mask)
                mask = 0;
            entries[key] = (kind, (byte)mask);
        }
    }

    private static void Grant(CampaignContext context, PersistentItemKind kind, byte mask)
    {
        if (kind == PersistentItemKind.HeartTank)
            context.X2HeartTankMask |= mask; // $01:E479
        else
            context.X2SubTankMask |= mask; // $01:DC0B
    }

    /// <summary>Reconcile a selected inventory or older placement-only save
    /// before the map's first proximity check. Never allocate another meter.</summary>
    public void Restore(CampaignContext context)
    {
        foreach (var (key, entry) in entries)
            if (context.CollectedItems.Contains(key))
                Grant(context, entry.Kind, entry.Mask);
        MarkOwned(context);
    }

    private void MarkOwned(CampaignContext context)
    {
        foreach (var (key, entry) in entries)
        {
            int flags = entry.Kind == PersistentItemKind.HeartTank ? context.X2HeartTankMask : context.X2SubTankMask;
            if ((flags & entry.Mask) != 0)
                context.CollectedItems.Add(key);
        }
    }

    internal void Collected(CampaignContext context, PersistentItemKind kind, string itemId)
    {
        if (entries.TryGetValue(itemId, out var entry) && entry.Kind == kind && entry.Mask != 0)
        {
            Grant(context, kind, entry.Mask);
            MarkOwned(context);
        }
    }
}
