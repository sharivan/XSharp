using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Games;
using XSharp.Engine.Menus;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // Import only an isolated single-stage session. A BK2 has no campaign ID,
    // authored item keys or compatible campaign save to replace.
    internal bool TryRestoreMovieInventory(BizHawkStart start)
    {
        if (GameManager is not (LevelTestGameManager or DemoGameManager) ||
            GameManager.Context is not { } session || session is CampaignContext ||
            CurrentGame != start.Game || CurrentStage != start.Stage || start.HealthCapacity is < 16 or > 32)
            return false;

        // Life-cycle and pause-open reviews. The placement flags are distinct
        // from the four reserve meter bytes and the current HP capacity.
        var (lives, reserves, armor) = start.Game switch
        {
            OriginalGame.X1 => (0x1F80, 0x1F83, 0x1F99),
            OriginalGame.X2 => (0x1FB3, 0x1FB6, 0x1FD0),
            OriginalGame.X3 => (0x1FB4, 0x1FB7, 0x1FD1),
            _ => throw new ArgumentOutOfRangeException(nameof(start))
        };
        var ram = start.LowRam.Span;
        var meters = ram.Slice(reserves, 4);
        if (ram[lives] > Consts.MAX_LIVES ||
            start.Game != OriginalGame.X1 && !CanRestoreMovieReserves(meters))
            return false;

        int hearts = ram[armor + 3];
        session.Lives = ram[lives];
        session.CollectedItems.ExceptWith(session.HeartTanks);
        session.CollectedItems.ExceptWith(session.SubTanks);
        session.HeartTanks.Clear();
        for (int index = 0; index < 8; index++)
            if ((hearts & (1 << index)) != 0)
                session.HeartTanks.Add($"@movie/{start.Game}/heart/{index}");
        RestoreMovieReserves(session, start.Game, meters);
        RestoreMovieTankPlacements(start, hearts, ram[armor] & 0xF0);

        foreach (var slot in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
        {
            GameManager.ForgetArmorUpgrade(start.Game, slot);
            if (start.Armor.Get(slot) is { } part)
                GameManager.RecordArmorUpgrade(start.Game, slot, part.Enhanced);
        }
        if (start.Game == OriginalGame.X1)
            RestoreMovieWeapons(ram, start.LoadingCheckpoint, OriginalGame.X1, X1MenuWeaponIds, 0x1F85);

        // Ownership precedes the two timed increments. Keep a transient odd
        // capacity exact, but let normal re-entry count any newly earned hearts.
        int normal = Consts.X_INITIAL_HEALT_CAPACITY.Floor() + 2 * session.HeartTanks.Count;
        PlayerMaxHealthOverride = start.HealthCapacity == normal ? 0 : start.HealthCapacity;
        return true;
    }

    private static bool CanRestoreMovieReserves(ReadOnlySpan<byte> meters)
    {
        // The X2/X3 session uses a compact list. Never shift a sparse native
        // meter into another slot or clamp an unsupported active transfer.
        bool empty = false;
        foreach (byte value in meters)
        {
            if ((value & 0x80) == 0) empty = true;
            else if (empty || (value & 31) > SessionContext.SubTankCapacity) return false;
        }
        return true;
    }

    private void RestoreMovieReserves(SessionContext session, OriginalGame game, ReadOnlySpan<byte> meters)
    {
        session.ActiveSubTank = null;
        session.SubTanks.Clear();
        session.SubTankOrder.Clear();
        session.SubTankEnergy.Clear();
        session.NativeX1Reserves = nativeX1ReserveContext = null;
        nativeX1ReserveBank = null;
        var bank = game == OriginalGame.X1 ? new X1ReserveBank() : null;
        var ids = new string[4];
        for (int i = 0; i < ids.Length; i++)
        {
            string id = ids[i] = $"@movie/{game}/reserve/{i}";
            int value = meters[i];
            bank?.SetRaw(i, value);
            if ((value & 0x80) == 0) continue;
            session.SubTanks.Add(id);
            session.SubTankOrder.Add(id);
            session.SubTankEnergy[id] = bank == null ? value & 31 :
                System.Math.Min(SessionContext.SubTankCapacity, value & 15);
        }
        if (bank == null) return;
        // X1 $80:C739 can leave an unowned underflow byte before a later
        // reserve. Preserve the packed bytes and stable identities across saves.
        bank.OpenMenu();
        session.NativeX1Reserves = new NativeX1ReserveContext(ids.ToImmutableArray(), bank.Snapshot);
    }

    private void RestoreMovieTankPlacements(BizHawkStart start, int hearts, int tanks)
    {
        if (CurrentLevelPackage is not { NativeControllersEnabled: true } package ||
            package.Game != start.Game || package.Stage != start.Stage ||
            !package.Entries.TryGetValue("events/native.json", out var events) || events.ValueKind != JsonValueKind.Array)
            return;

        // Native type 0, IDs $05/$0B carry the placement mask in the subtype.
        // Neither stage number nor acquisition order identifies that bit.
        var placements = Entities.OfType<PlacedTankItem>()
            .Where(item => item is (HeartTank or SubTankItem) && item.SpawnOnNear && !IsInterfaceEntity(item))
            .GroupBy(item => (item is HeartTank, item.ProximitySpawnOrigin))
            .Where(group => group.Count() == 1)
            .ToDictionary(group => group.Key, group => group.Single());
        static int? Number(JsonElement entry, string field) => entry.TryGetProperty(field, out var value) &&
            value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int number) ? number : null;
        var matched = new Dictionary<PlacedTankItem, int>();
        foreach (var record in events.EnumerateArray())
        {
            if (record.ValueKind != JsonValueKind.Object || Number(record, "type") != 0) continue;
            int? id = Number(record, "id");
            if (id is not (5 or 11) || Number(record, "subtype") is not int mask || mask is < 1 or > 255 ||
                Number(record, "x") is not int x || Number(record, "y") is not int y ||
                x is < 0 or > short.MaxValue || y is < 0 or > short.MaxValue ||
                !placements.TryGetValue((id == 11, new Vector(x, y)), out var item))
                continue;
            matched[item] = matched.TryGetValue(item, out int previous) && previous != mask ? -1 : mask;
        }
        foreach (var (item, mask) in matched)
        {
            if (mask < 0) continue; // Conflicting records do not name a unique placement.
            if (((item is HeartTank ? hearts : tanks) & mask) == 0)
            {
                GameManager.Context.CollectedItems.Remove(item.PlacementCollectionId);
                continue;
            }
            GameManager.Context.CollectedItems.Add(item.PlacementCollectionId);
            // The standing host may already have admitted the placement.
            if ((!item.Alive && !item.Spawning) || item.MarkedToRemove) continue;
            item.RetireForProximity();
            if (removedEntities.Remove(item)) RemoveEntity(item);
        }
    }
}
