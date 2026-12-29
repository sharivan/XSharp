using System.Buffers.Binary;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>
/// A completed X2 selection, its level package and the progression visible
/// at $00:9785. No player, rendering device or emulator state is required.
/// </summary>
public sealed class X2SelectedStage
{
    private const int Origin = X2StageProgress.Address;
    private const int FullEnergy = 28 * 256;
    private readonly X2StageProgress source;
    private readonly byte[] progress;
    private readonly ushort[] weapons = new ushort[11];
    private readonly string[] collectedPlacements;

    public X2StageHandoff Handoff { get; }
    public LevelDefinition Level { get; }
    public ReadOnlySpan<byte> Progress => progress;

    internal X2SelectedStage(X2StageProgress source, X2StageHandoff handoff, LevelDefinition level)
    {
        this.source = source;
        Handoff = handoff;
        Level = level;
        progress = source.Bytes.ToArray();
        progress[0] = handoff.Stage;
        progress[0x1FB4 - Origin] = handoff.Checkpoint;
        if (source.Route.Gate == 0)
            progress[0x1FD0 - Origin] = 0; // $96D9
        progress[0x1FD4 - Origin] = (byte) (handoff.BypassPresentation ? 1 : 0);
        progress[0x1FD5 - Origin] = handoff.SavedCursor;
        for (int i = 0; i < 3; i++)
            progress[0x1FD6 - Origin + i] = handoff.Hunters[i];

        for (int i = 0; i < weapons.Length; i++)
            weapons[i] = source.Weapon(i);
        handoff.RefillWeapons(weapons);
        for (int i = 0; i < weapons.Length; i++)
            BinaryPrimitives.WriteUInt16LittleEndian(progress.AsSpan(0x1FBA - Origin + 2 * i), weapons[i]);

        using var stream = level.OpenPackage();
        var package = LevelPackage.Read(stream);
        ValidateLevel(package);
        collectedPlacements = CollectedPlacements(package);
    }

    /// <summary>Supply this manager to the host when initializing a new X2 session.</summary>
    public X2StageCampaign CreateCampaign(string id) => new(id, this);

    internal void ValidateLevel(LevelPackage package)
    {
        if (package.Game != OriginalGame.X2 || package.Stage != Handoff.Stage)
            throw new InvalidDataException("The level does not match the selected X2 stage.");
        int count = package.Entries.TryGetValue("checkpoints/checkpoints.json", out var points)
            ? points.GetArrayLength() : 0;
        if (count == 0 && Handoff.Checkpoint == 0)
            return; // Authored maps may use a single level spawn.
        if (Handoff.Checkpoint >= count || points[Handoff.Checkpoint].GetProperty("id").GetInt32() != Handoff.Checkpoint)
            throw new InvalidDataException("The level is missing the selected X2 checkpoint.");
    }

    internal CampaignContext CreateContext()
    {
        var context = new CampaignContext
        {
            Lives = source.Lives,
            NativeStageVariant = source.Route.Variant,
            X2HunterRooms = new((byte) (Handoff.Hunters.First & 0x7F),
                (byte) (Handoff.Hunters.Second & 0x7F), (byte) (Handoff.Hunters.Third & 0x7F)),
            Shoryuken = (progress[0x1FB1 - Origin] & 0x80) != 0
        };
        for (int i = 0; i < 3; i++)
            if ((Handoff.Hunters[i] & 0x80) != 0)
                context.ZeroParts |= (X2ZeroParts) (1 << i);
        AddTanks(context);
        AddEquipment(context);
        context.Validate();
        return context;
    }

    private void AddTanks(CampaignContext context)
    {
        for (int i = 0; i < 8; i++)
            if ((progress[0x1FD3 - Origin] & (1 << i)) != 0)
                context.HeartTanks.Add($"@x2/heart/{i}");
        if (source.MaxHealth is < 16 or > 32)
            throw new InvalidDataException("Invalid X2 maximum health.");
        int normal = Consts.X_INITIAL_HEALT_CAPACITY.Floor() + 2 * context.HeartTanks.Count;
        if (normal != source.MaxHealth)
            context.PlayerMaxHealthOverride = source.MaxHealth;

        // $1FB6..B9 hold reserve meters in acquisition order. The upper
        // nibble of $1FD0 separately identifies their native placements.
        for (int i = 0; i < source.SubTanks.Length; i++)
        {
            byte meter = source.SubTanks[i];
            if ((meter & 0x80) == 0)
                continue;
            if (context.SubTanks.Count != i || (meter & 31) > SessionContext.SubTankCapacity)
                throw new InvalidDataException("Invalid X2 reserve meter or slot order.");
            string id = $"@x2/reserve/{i}";
            context.SubTanks.Add(id);
            context.SubTankOrder.Add(id);
            context.SubTankEnergy[id] = meter & 31;
        }
        context.CollectedItems.UnionWith(context.HeartTanks);
        context.CollectedItems.UnionWith(context.SubTanks);
        context.CollectedItems.UnionWith(collectedPlacements);
    }

    private void AddEquipment(CampaignContext context)
    {
        // Native bits 1 and 2 name arms then body. ArmorParts reverses those slots.
        int raw = progress[0x1FD0 - Origin];
        var parts = (ArmorParts) ((raw & 9) | ((raw & 2) << 1) | ((raw & 4) >> 1));
        context.ArmorEquipment = ArmorLoadout.FromParts(parts, OriginalGame.X2);
        foreach (var slot in new[] { ArmorParts.Helmet, ArmorParts.Body, ArmorParts.Arms, ArmorParts.Legs })
            if ((parts & slot) != 0)
                context.CollectedItems.Add($"@armor-upgrade/X2/{slot}/normal"); // GameManager's saved ownership key

        // X2MenuWeaponIds order. A campaign may own a weapon even when
        // its optional controller is absent from the current host.
        ReadOnlySpan<string> ids =
        [
            BaseEngine.CrystalHunterWeaponId, BaseEngine.BubbleSplashWeaponId, "silk_shot", BaseEngine.SpinWheelWeaponId,
            "sonic_slicer", BaseEngine.StrikeChainWeaponId, "magnet_mine", BaseEngine.SpeedBurnerWeaponId
        ];
        for (int i = 0; i < ids.Length; i++)
            if ((weapons[i] & 0x4000) != 0)
                context.WeaponEnergy[ids[i]] = weapons[i] & 0x3FFF;
        if ((parts & ArmorParts.Body) != 0)
            context.WeaponEnergy[BaseEngine.GigaCrushWeaponId] = System.Math.Min(FullEnergy, weapons[8] & 0x3FFF);
        if ((parts & ArmorParts.Helmet) != 0)
            context.WeaponEnergy[BaseEngine.ItemTracerWeaponId] = 1;

        // $06:8858 maps stage numbers to the eight acquired-weapon bits.
        // Authored level completion IDs cannot be inferred from these bits.
        if (source.Route.WeaponMask != 0)
        {
            HashSet<int> cleared = [];
            for (byte stage = 1; stage <= 8; stage++)
                if (source.Route.Owns(stage))
                    cleared.Add(stage);
            context.DefeatedMavericks[OriginalGame.X2] = cleared;
        }
    }

    private string[] CollectedPlacements(LevelPackage package)
    {
        if (!package.NativeControllersEnabled || !package.Entries.TryGetValue("events/native.json", out var events) ||
            events.ValueKind != JsonValueKind.Array)
            return [];

        // Match Item.SessionItemId before proximity admission. Only a
        // unique native subtype at a placement identifies a collected item.
        static int? Number(JsonElement entry, string field) => entry.TryGetProperty(field, out var value) &&
            value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int number) ? number : null;
        Dictionary<string, int> placements = new(StringComparer.Ordinal);
        foreach (var record in events.EnumerateArray())
        {
            if (record.ValueKind != JsonValueKind.Object || Number(record, "type") != 0)
                continue;
            int? id = Number(record, "id");
            if (id is not (5 or 11) || Number(record, "subtype") is not int mask || mask is < 1 or > 255 ||
                Number(record, "x") is not int x || Number(record, "y") is not int y ||
                x is < 0 or > short.MaxValue || y is < 0 or > short.MaxValue)
                continue;
            var kind = id == 11 ? PersistentItemKind.HeartTank : PersistentItemKind.SubTank;
            var origin = new Vector(x, y);
            string key = $"{Level.Id}/{kind}/{origin.X.RawValue}/{origin.Y.RawValue}";
            int flags = id == 11 ? progress[0x1FD3 - Origin] : progress[0x1FD0 - Origin] & 0xF0;
            placements[key] = (flags & mask) == 0 || placements.TryGetValue(key, out int old) && old != mask ? -1 : mask;
        }
        return [.. placements.Where(pair => pair.Value > 0).Select(pair => pair.Key)];
    }
}
