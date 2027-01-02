using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine.Entities;
using CheckpointActivation = XSharp.Engine.Entities.Triggers.CheckpointActivation;
using PropSprite = XSharp.Engine.Entities.Objects.PropSprite;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.IO;

internal static class LevelEntityLoader
{
    private static readonly Dictionary<string, Func<BaseEngine, ushort, Vector, Entity>> Factories = new(StringComparer.Ordinal)
    {
        ["npc_zero_x1"] = (engine, _, origin) =>
            engine.Content.TryCreateEntity("npc_zero_x1", engine, origin, out var npc)
                ? npc : throw new InvalidDataException("Zero requires the X1 content module."),
        ["func_collapsing_road"] = (engine, _, origin) =>
            engine.Content.TryCreateEntity("func_collapsing_road", engine, origin, out var road)
                ? road : throw new InvalidDataException("Collapsing roads require the X1 enemy content module."),
        ["prop_highway_car"] = (engine, _, origin) =>
            engine.Content.TryCreateEntity("prop_highway_car", engine, origin, out var car)
                ? car : throw new InvalidDataException("Highway traffic requires the X1 enemy content module."),
        ["logic_road_attacker_carrier"] = (engine, _, origin) =>
            engine.Content.TryCreateEntity("logic_road_attacker_carrier", engine, origin, out var carrier)
                ? carrier : throw new InvalidDataException("Road Attacker carriers require the X1 enemy content module."),
        ["logic_slide_cannon_spawner"] = (engine, _, origin) =>
            engine.Content.TryCreateEntity("logic_slide_cannon_spawner", engine, origin, out var owner)
                ? owner : throw new InvalidDataException("Slide Cannon placements require the X1 enemy content module."),
        ["logic_sine_faller_spawner"] = (engine, _, origin) =>
            engine.Content.TryCreateEntity("logic_sine_faller_spawner", engine, origin, out var emitter)
                ? emitter : throw new InvalidDataException("Sine Faller emitters require the X1 enemy content module."),
        ["logic_sea_attacker_spawner"] = (engine, _, origin) =>
            engine.Content.TryCreateEntity("logic_sea_attacker_spawner", engine, origin, out var entity)
                ? entity : throw new InvalidDataException("Sea Attacker emitters require the X1 enemy content module."),
        ["info_item_tracer_target"] = (engine, subid, origin) => engine.AddItemTracerTarget(origin),
        ["big_ammo_recover"] = (engine, subid, origin) => Resolve(engine.AddBigAmmoRecover(origin)),
        ["big_health_recover"] = (engine, subid, origin) => Resolve(engine.AddBigHealthRecover(origin)),
        ["boss_armored_armadillo"] = X1Boss(0x14),
        ["boss_boomer_kuwanger"] = X1Boss(0x05),
        ["boss_bosspider"] = X1Boss(0x63),
        ["boss_chill_penguin"] = X1Boss(0x02),
        ["boss_drex"] = X1Boss(0x62),
        ["boss_flame_mammoth"] = X1Boss(0x0C),
        ["boss_jedi_sigma"] = (engine, subid, origin) => Resolve(engine.AddJediSigma(origin)),
        ["boss_launch_octupus"] = X1Boss(0x07),
        ["boss_rangda_bangda"] = X1Boss(0x5D),
        ["boss_ride_armor_vile"] = (engine, subid, origin) => Resolve(engine.AddRideArmorVile(subid, origin)),
        ["boss_spirk_mandrill"] = X1Boss(0x31),
        ["boss_sting_chameleon"] = X1Boss(0x0A),
        ["boss_vile"] = (engine, subid, origin) => Resolve(engine.AddVile(subid, origin)),
        ["enemy_amenhopper"] = X1Placement(0x20, (engine, subtype, origin) => engine.AddAmenhopper(subtype, origin)),
        ["enemy_armor_soldier"] = X1Placement(0x2F, (engine, subtype, origin) => engine.AddArmorSoldier(subtype, origin)),
        ["enemy_axe_max"] = (engine, subid, origin) => Resolve(engine.AddAxeMax(subid, origin)),
        ["enemy_ball_devoux"] = X1Placement(0x27, (engine, subtype, origin) => engine.AddBallDeVoux(subtype, origin)),
        ["enemy_batton_bone_g"] = (engine, subid, origin) => Resolve(engine.AddBattonBoneG(subid, origin)),
        ["enemy_bee_blader"] = (engine, subid, origin) => Resolve(engine.AddBeeBlader(subid, origin)),
        ["enemy_bomb_been"] = (engine, subid, origin) => Resolve(engine.AddBombBeen(subid, origin)),
        ["enemy_compressor"] = X1Placement(0x39, (engine, subtype, origin) => engine.AddCompressor(subtype, origin)),
        ["enemy_crusher"] = X1Placement(0x0F, (engine, subtype, origin) => engine.AddCrusher(subtype, origin)),
        ["enemy_death_rogumer_cannon"] = X1Placement(0x50, (engine, subtype, origin) => engine.AddDeathRogumerCannon(subtype, origin)),
        ["enemy_dig_labour"] = (engine, subid, origin) => Resolve(engine.AddDigLabour(subid, origin)),
        ["enemy_dodge_blaster"] = X1Placement(0x13, (engine, subtype, origin) => engine.AddDodgeBlaster(subtype, origin)),
        ["enemy_dripping_lava"] = X1Placement(0x4C, (engine, subtype, origin) => engine.AddDrippingLava(subtype, origin)),
        ["enemy_flame_pillar"] = X1Placement(0x47, (engine, subtype, origin) => engine.AddFlamePillar(subtype, origin)),
        ["enemy_flammingle"] = (engine, subid, origin) => Resolve(engine.AddFlammingle(subid, origin)),
        ["enemy_gulpfer"] = X1Placement(0x1D, (engine, subtype, origin) => engine.AddGulpfer(subtype, origin)),
        ["enemy_gunvolt"] = (engine, subid, origin) => Resolve(engine.AddGunVolt(subid, origin)),
        ["enemy_aclanda"] = (engine, subid, origin) => engine.Content.TryCreate(Content.OriginalGame.X2, 0x5B, engine, subid, origin, out var actor)
            ? actor : throw new InvalidDataException("Aclanda requires the X2 enemy content module."),
        ["enemy_hoganmer"] = (engine, subid, origin) => Resolve(engine.AddHoganmer(subid, origin)),
        ["enemy_hotarion"] = X1Placement(0x37, (engine, subtype, origin) => engine.AddHotarion(subtype, origin)),
        ["enemy_kamminger"] = (engine, subid, origin) => Resolve(engine.AddJamminger(subid, origin)),
        ["enemy_ladder_yadder"] = X1Placement(0x3B, (engine, subtype, origin) => engine.AddLadderYadder(subtype, origin)),
        ["enemy_lift_cannon"] = X1Placement(0x59, (engine, subtype, origin) => engine.AddLiftCannon(subtype, origin)),
        ["enemy_mad_pecker"] = X1Placement(0x1E, (engine, subtype, origin) => engine.AddMadPecker(subtype, origin)),
        ["enemy_mega_tortoise"] = (engine, subid, origin) => Resolve(engine.AddMegaTortoise(subid, origin)),
        ["enemy_metall_c15"] = (engine, subid, origin) => Resolve(engine.AddMetallC15(subid, origin)),
        ["enemy_missiles"] = X1Placement(0x46, (engine, subtype, origin) => engine.AddMissiles(subtype, origin)),
        ["enemy_mole_borer"] = X1Placement(0x2C, (engine, subtype, origin) => engine.AddMoleBorer(subtype, origin)),
        ["enemy_planty"] = X1Placement(0x06, (engine, subtype, origin) => engine.AddPlanty(subtype, origin)),
        ["enemy_ray_field"] = X1Placement(0x42, (engine, subtype, origin) => engine.AddRayField(subtype, origin)),
        ["enemy_ray_trap"] = X1Placement(0x44, (engine, subtype, origin) => engine.AddRayTrap(subtype, origin)),
        ["enemy_raybit"] = (engine, subid, origin) => Resolve(engine.AddRayBit(subid, origin)),
        ["enemy_road_attacker"] = X1Placement(0x11, (engine, subtype, origin) => engine.AddRoadAttacker(subtype, origin)),
        ["enemy_rolling_gabyoall"] = X1Placement(0x4F, (engine, subtype, origin) => engine.AddRollingGabyoall(subtype, origin)),
        ["enemy_rush_roader"] = (engine, subid, origin) => Resolve(engine.AddRushRoader(subid, origin)),
        ["enemy_scriver"] = (engine, subid, origin) => engine.Content.TryCreate(Content.OriginalGame.X2, 0x09, engine, subid, origin, out var actor)
            ? actor : throw new InvalidDataException("Scriver requires the X2 enemy content module."),
        ["enemy_sky_claw"] = X1Placement(0x49, (engine, subtype, origin) => engine.AddSkyClaw(subtype, origin)),
        ["enemy_snow_ball"] = (engine, subid, origin) => Resolve(engine.AddSnowball(subid, origin)),
        ["enemy_snow_shooter"] = (engine, subid, origin) => Resolve(engine.AddSnowShooter(subid, origin)),
        ["enemy_spiky"] = (engine, subid, origin) => Resolve(engine.AddSpiky(subid, origin)),
        ["enemy_tombot"] = (engine, subid, origin) => Resolve(engine.AddTombot(subid, origin)),
        ["enemy_turn_cannon"] = (engine, subid, origin) => Resolve(engine.AddTurnCannon(subid, origin)),
        ["func_bk_elevator"] = X1Placement(0x3D, (engine, subtype, origin) => engine.AddBKElevator(subtype, origin)),
        ["func_capsule"] = (engine, subid, origin) => Resolve(engine.AddCapsule(subid, origin)),
        ["func_coil"] = (engine, subid, origin) => Resolve(engine.AddCoil(subid, origin)),
        ["func_igloo"] = (engine, subid, origin) => Resolve(engine.AddIgloo(subid, origin)),
        ["heart_tank"] = (engine, subid, origin) => Resolve(engine.AddHeartTank(origin)),
        ["life_up"] = (engine, subid, origin) => Resolve(engine.AddLifeUp(origin)),
        ["miniboss_thunder_slimer"] = (engine, subid, origin) => Resolve(engine.AddThunderSlimer(subid, origin)),
        ["prop_hover_platform"] = (engine, subid, origin) => Resolve(engine.AddHoverPlatform(subid, origin)),
        ["prop_prision_capsule"] = X1Boss(0x64),
        ["prop_probe8201u"] = (engine, subid, origin) => Resolve(engine.AddProbe8201U(subid, origin)),
        ["small_ammo_recover"] = (engine, subid, origin) => Resolve(engine.AddSmallAmmoRecover(origin)),
        ["small_health_recover"] = (engine, subid, origin) => Resolve(engine.AddSmallHealthRecover(origin)),
        ["sub_tank"] = (engine, subid, origin) => Resolve(engine.AddSubTank(origin)),
        ["vehicle_minecart"] = X1Placement(0x2B, (engine, subtype, origin) => engine.AddMineCart(subtype, origin)),
        ["vehicle_rabbit_ride_armor"] = (engine, _, origin) =>
            engine.Content.TryCreateEntity("vehicle_rabbit_ride_armor", engine, origin, out var vehicle)
                ? vehicle : throw new InvalidDataException("Rabbit Ride Armor requires the X2 objects module."),
        ["enemy_rideroid_g"] = (engine, _, origin) =>
            engine.Content.TryCreateEntity("enemy_rideroid_g", engine, origin, out var pilot)
                ? pilot : throw new InvalidDataException("Rideroid G requires the X2 enemy content module."),
        ["enemy_jamminger"] = (engine, subid, origin) => Resolve(engine.AddJamminger(subid, origin)),
        ["boss_spark_mandrill"] = X1Boss(0x31)
    };
    // These legacy names always mean X1, even on a map from another game.
    // A module may reserve a placement by accepting it without creating an actor.
    private static Func<BaseEngine, ushort, Vector, Entity> X1Placement(
        ushort id, Func<BaseEngine, ushort, Vector, object> fallback) =>
        (engine, subtype, origin) => engine.Content.TryCreate(Content.OriginalGame.X1, id, engine, subtype, origin, out var actor)
            ? actor : Resolve(fallback(engine, subtype, origin));

    private static Func<BaseEngine, ushort, Vector, Entity> X1Boss(ushort id) =>
        (engine, subtype, origin) =>
        {
            if (engine.CurrentGame == Content.OriginalGame.X1)
                return engine.AddObjectEvent(id, subtype, origin);
            if (engine.Content.TryCreate(Content.OriginalGame.X1, id, engine, subtype, origin, out var boss))
                return boss;
            throw new InvalidDataException($"No content module provides X1/{id:X2}.");
        };

    internal static IEnumerable<string> FactoryClassNames => Factories.Keys;
    private static Entity Resolve(object value)
    {
        return value switch
        {
            null => null,
            Entity entity => entity,
            IEntityReference reference => reference.Target,
            _ => throw new InvalidDataException("An entity factory returned an unsupported value.")
        };
    }

    // Older stage 00 exports predate the Room style field. Type 0
    // event $07 uses the single-panel path at $01:E0AE..E0F1.
    internal static bool UsesLegacyX3IntroPanel(Content.OriginalGame game, int stage, bool native,
        JsonElement events, Vector origin, JsonElement properties)
    {
        if (game != Content.OriginalGame.X3 || stage != 0 || !native || events.ValueKind != JsonValueKind.Array ||
            properties.EnumerateObject().Any(p => p.Name.Equals("Style", StringComparison.OrdinalIgnoreCase)))
            return false;
        foreach (var entry in events.EnumerateArray())
        {
            if (entry.GetProperty("type").GetInt32() == 0 && entry.GetProperty("id").GetInt32() == 7 &&
                entry.GetProperty("subtype").GetInt32() is 0 or 1 &&
                entry.GetProperty("x").GetInt32() == origin.X && entry.GetProperty("y").GetInt32() == origin.Y)
                return true;
        }
        return false;
    }

    internal static IReadOnlyList<Action<BaseEngine>> Prepare(LevelPackage package)
    {
        var result = new List<Action<BaseEngine>>();
        result.Add(engine => engine.RegisterLevelDialogueAssets(package.DialogueSources, package.DialogueImages));
        var palettePrograms = new Dictionary<string, Levels.PaletteAnimationData>(StringComparer.Ordinal);
        result.Add(engine => engine.LevelPalettePrograms = palettePrograms);
        var scenery = new Dictionary<(string Path, bool Background), BaseEngine.ScenerySource>();
        Levels.PaletteAnimationData ReadProgram(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !package.Entries.TryGetValue(path, out var definition))
                throw new InvalidDataException("Missing palette animation program: " + path);
            if (!palettePrograms.TryGetValue(path, out var data))
            {
                data = JsonSerializer.Deserialize<Levels.PaletteAnimationData>(definition.GetRawText())
                    ?? throw new InvalidDataException("Empty palette animation program: " + path);
                data.Validate();
                palettePrograms.Add(path, data);
            }
            return data;
        }
        PrepareItemTracerTargets(package, result);
        var gates = new HashSet<(Vector, int)>();
        var markers = new Dictionary<(Vector, int), CheckpointActivation>();
        // Match the exported placement, leaving hand-authored splitters local to their touch boxes.
        var streamed = new HashSet<(Vector, Entities.Triggers.DynamicProperty, Entities.Triggers.SplitterTriggerOrientation)>();
        var x1Regions = new Dictionary<Vector, Queue<byte>>();
        var x1Doors = new Dictionary<(Vector Position, bool Second), (byte Parameter, ushort Link)>();
        var x2Doors = new Dictionary<(Vector Position, bool Second), bool>();
        var openX3Doors = new HashSet<(Vector Position, bool Second)>();
        var x2CapsuleMarkers = new List<Vector>();
        var x3CapsuleMarkers = new List<Vector>();
        var sceneryTransfers = new HashSet<(Vector Position, ushort Subtype)>();
        var crystalLights = new HashSet<Vector>();
        var spongeLightning = new HashSet<Vector>();
        Vector? ostrichSand = null;
        Vector? legacyBlend = null;
        int blendOrder = -1;
        var delayedPalettes = package.NativeControllersEnabled && package.Game == Content.OriginalGame.X3 &&
            package.Entries.TryGetValue("events/native.json", out var paletteEvents)
            ? NativePalettePlacement.Read(paletteEvents) : null;
        if (package.NativeControllersEnabled && package.Entries.TryGetValue("events/native.json", out var events))
            foreach (var record in events.EnumerateArray())
            {
                int type = record.GetProperty("type").GetInt32();
                if (package.Game == Content.OriginalGame.X2 && package.Stage == 6 && type == 1 &&
                    record.GetProperty("id").GetInt32() == 0x27 && record.GetProperty("subtype").GetInt32() == 0 &&
                    record.GetProperty("match").GetInt32() == 0)
                {
                    crystalLights.Add(new(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32()));
                    continue;
                }
                if (package.Game == Content.OriginalGame.X2 && package.Stage == 3 && type == 1 &&
                    record.GetProperty("id").GetInt32() == 0x36 && record.GetProperty("subtype").GetByte() == 0)
                {
                    var hunterPoint = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => Entities.Objects.X2HunterGate.PlaceNative(engine, hunterPoint));
                    continue;
                }
                if (package.Game == Content.OriginalGame.X2 && package.Stage == 0 && type == 2 &&
                    record.GetProperty("id").GetInt32() == 7 && record.GetProperty("subtype").GetByte() == 0)
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => engine.Content.TryCreateEntity("logic_x2_assembly_marker", engine, marker, out _));
                    continue;
                }
                if (package.Game == Content.OriginalGame.X2 && package.Stage == 12 && type == 0 &&
                    record.GetProperty("id").GetInt32() == 0x0E && record.GetProperty("subtype").GetInt32() == 0)
                {
                    var target = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => engine.PlaceX2RematchExit(target));
                    continue;
                }
                if (package.Game == Content.OriginalGame.X2 && package.Stage == 12 && type == 1 &&
                    record.GetProperty("id").GetInt32() == 0x40 && record.GetProperty("subtype").TryGetByte(out byte x2Pad) &&
                    Entities.Objects.X2RematchPad.IsSelector(x2Pad))
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => engine.PlaceX2RematchPad(x2Pad, marker));
                    continue;
                }
                if (package.Game == Content.OriginalGame.X2 && package.Stage == 7 && type == 1 &&
                    record.GetProperty("id").GetInt32() == 0x35 && record.GetProperty("subtype").GetByte() == 0x40)
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => engine.Content.TryCreateEntity("vehicle_ride_chaser", engine, marker, out _));
                    continue;
                }
                if (package.Game == Content.OriginalGame.X2 && package.Stage == 7 && type == 1 &&
                    record.GetProperty("id").GetInt32() == 0x32 && record.GetProperty("subtype").GetByte() == 0 &&
                    StagePaletteWrites.Read(package.Entries["level.json"], true).Enabled)
                {
                    ostrichSand = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    continue;
                }
                // $03:C142. Other $30 selectors on this map have independent programs.
                if (package.Game == Content.OriginalGame.X3 && package.Stage == 13 && type == 1 &&
                    record.GetProperty("id").GetInt32() == 0x30 && record.GetProperty("subtype").GetInt32() == 4)
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => engine.Content.TryCreateEntity("logic_x3_corridor", engine, marker, out _));
                    continue;
                }
                // $01:DCC7 uses the stage-object pool. This horizontal
                // panel has a different program from $07 and $11 doors.
                if (package.Game == Content.OriginalGame.X3 && package.Stage == 13 && type == 0 &&
                    record.GetProperty("id").GetInt32() == 6 && record.GetProperty("subtype").GetInt32() == 0x82)
                {
                    var panel = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => engine.Content.TryCreateEntity("logic_x3_hatch", engine, panel, out _));
                    continue;
                }
                if (package.Game == Content.OriginalGame.X3 && package.Stage == 0 && type == 0 &&
                    record.GetProperty("id").GetInt32() == 0x16 && record.GetProperty("subtype").GetInt32() == 0)
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => engine.Content.TryCreateEntity("logic_x3_rescue", engine, marker, out _));
                    continue;
                }
                if (package.Game == Content.OriginalGame.X3 && package.Stage == 12 && type == 1 &&
                    record.GetProperty("id").GetInt32() == 0x40 && record.GetProperty("subtype").GetInt32() == 0)
                {
                    Vector[] pads = ReadDopplerPads(events);
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => Entities.Objects.DopplerHubPatch.PlaceNative(engine, marker, pads));
                    continue;
                }
                if (package.Game == Content.OriginalGame.X3 && package.Stage == 12 && type == 0 &&
                    record.GetProperty("id").GetInt32() == 0x0D &&
                    record.GetProperty("subtype").GetInt32() is >= 1 and <= 8)
                {
                    byte pad = record.GetProperty("subtype").GetByte();
                    var origin = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => engine.AddDopplerPad(pad, origin));
                    continue;
                }
                if (package.Game == Content.OriginalGame.X1 && package.Stage == 9 &&
                    (type, record.GetProperty("id").GetInt32()) is (1, 0x41) or (2, 0x0C) &&
                    record.GetProperty("subtype").GetByte() == 0)
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    string factory = type == 1 ? "npc_fortress_pursuit" : "logic_fortress_corridor";
                    result.Add(engine => engine.Content.TryCreateEntity(factory, engine, marker, out _));
                    continue;
                }
                if (package.Game == Content.OriginalGame.X1 && package.Stage == 2 && type is 0 or 2 &&
                    (type, record.GetProperty("id").GetInt32()) is (0, 0x0D) or (2, 0x1D) &&
                    record.GetProperty("subtype").GetByte() == 0)
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    string factory = type == 0 ? "logic_cave_generator" : "logic_cave_room";
                    result.Add(engine => engine.Content.TryCreateEntity(factory, engine, marker, out _));
                    continue;
                }
                if (package.Game == Content.OriginalGame.X1 && package.Stage == 4 && type == 2 &&
                    record.GetProperty("id").GetInt32() == 0x1C)
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    byte parameter = record.GetProperty("subtype").GetByte();
                    result.Add(engine =>
                    {
                        if (engine.Content.TryCreateEntity("logic_factory_chute", engine, marker, out var owner))
                            owner.ApplyLevelProperty("Parameter", parameter);
                    });
                    continue;
                }
                if (package.Game == Content.OriginalGame.X1 && package.Stage == 5 && type == 0 &&
                    (record.GetProperty("id").GetInt32(), record.GetProperty("subtype").GetByte()) is
                        (0x10, 0) or (0x16, 0x16))
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    string factory = record.GetProperty("id").GetInt32() == 0x10 ? "logic_airport_platform" : "logic_airport_gate";
                    result.Add(engine => engine.Content.TryCreateEntity(factory, engine, marker, out _));
                    continue;
                }
                if (package.Game == Content.OriginalGame.X1 && package.Stage == 1 && type is 0 or 1 &&
                    (type, record.GetProperty("id").GetInt32()) is (0, 0x0C) or (1, 0x16) or (1, 0x27) &&
                    record.GetProperty("subtype").GetByte() == 0)
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    if (type == 1 && record.GetProperty("id").GetInt32() == 0x27)
                    {
                        result.Add(engine => Entities.Logical.X1WaterRipple.PlaceMarker(engine, marker));
                        continue;
                    }
                    string factory = type == 0 ? "logic_sinking_ship" : "logic_whirlpool";
                    result.Add(engine => engine.Content.TryCreateEntity(factory, engine, marker, out _));
                    continue;
                }
                if (package.Game == Content.OriginalGame.X2 && package.Stage == 5 && type == 0 &&
                    record.GetProperty("id").GetInt32() == 0x15 && record.GetProperty("subtype").GetByte() == 0)
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine =>
                    {
                        if (!engine.X2FinalStage)
                            engine.Content.TryCreateEntity("logic_x2_centipede_columns", engine, marker, out _);
                    });
                    continue;
                }
                if (package.Game == Content.OriginalGame.X2 && package.Stage == 2 &&
                    (type, record.GetProperty("id").GetInt32()) is (1, 0x21) or (3, 0x2B) &&
                    record.GetProperty("subtype").GetByte() == 0)
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    // The small observer has no exported original_object.
                    // Keep the lightning next to the orb in enemy order.
                    if (type == 1)
                        result.Add(engine => engine.Content.TryCreateEntity("logic_x2_rightod_observer", engine, marker, out _));
                    else
                        spongeLightning.Add(marker);
                    continue;
                }
                if (type == 3 && package.Game == Content.OriginalGame.X2 && package.Stage is 4 or 7 &&
                    record.GetProperty("id").GetInt32() == 2 &&
                    (package.Stage, record.GetProperty("subtype").GetByte()) is (4, 4) or (7, 6))
                {
                    var position = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    sceneryTransfers.Add((position, record.GetProperty("subtype").GetByte()));
                    continue;
                }
                if (type == 3 && package.Game == Content.OriginalGame.X3 && record.GetProperty("id").GetInt32() == 0x4D)
                {
                    x3CapsuleMarkers.Add(new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32()));
                    continue;
                }
                if (type == 3 && package.Game == Content.OriginalGame.X2 && package.Stage is 1 or 6 or 7 or 8 &&
                    record.GetProperty("id").GetInt32() == 0x4D && record.GetProperty("subtype").GetByte() == 0)
                {
                    x2CapsuleMarkers.Add(new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32()));
                    continue;
                }
                if (type == 0 && package.Game == Content.OriginalGame.X1 && record.GetProperty("id").GetInt32() == 7)
                {
                    var position = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    byte subtype = record.GetProperty("subtype").GetByte();
                    // $80:DBA7 builds five bytes for each native event in source order.
                    if (record.TryGetProperty("index", out var source) && source.TryGetInt32(out int index) &&
                        index is >= 0 and <= (0xFFFF - 0xFA06) / 5)
                        x1Doors.TryAdd((position, (subtype & 0x80) != 0), (subtype, (ushort)(0xFA02 + 5 * index)));
                    continue;
                }
                if (type == 0 && package.Game == Content.OriginalGame.X2 && package.Stage is 1 or 2 or >= 4 and <= 8 &&
                    record.GetProperty("id").GetInt32() == 0x11)
                {
                    // The Crab room uses a separate camera event. All other
                    // entrances have an accompanying type-three placement.
                    byte parameter = record.GetProperty("subtype").GetByte();
                    if ((parameter & 127) < 10 && events.EnumerateArray().Any(candidate =>
                        candidate.GetProperty("type").GetInt32() == 3 && candidate.GetProperty("id").GetInt32() == 0x36 &&
                        candidate.GetProperty("subtype").GetInt32() == 0))
                    {
                        var origin = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                        result.Add(engine => Entities.Objects.X2VerticalDoor.PlaceHunter(engine, origin, parameter));
                    }
                    continue;
                }
                if (type == 0 && package.Game == Content.OriginalGame.X3 &&
                    record.GetProperty("id").GetInt32() is 7 or 0x11 &&
                    (record.GetProperty("subtype").GetByte() & 0x40) != 0)
                {
                    var position = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    openX3Doors.Add((position, (record.GetProperty("subtype").GetByte() & 0x80) != 0));
                    continue;
                }
                if (type == 0 && package.Game == Content.OriginalGame.X2 && record.GetProperty("id").GetInt32() == 7)
                {
                    // $01:DF54 excludes exactly $87 from retirement. Keep the
                    // decoded policy with its matching exported placement.
                    var position = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    byte subtype = record.GetProperty("subtype").GetByte();
                    x2Doors.TryAdd((position, (subtype & 0x80) != 0), subtype == 0x87);
                    continue;
                }
                if (type == 0 && package.Game == Content.OriginalGame.X2 && package.Stage == 4 &&
                    record.GetProperty("id").GetInt32() == 0x12 && record.GetProperty("subtype").GetByte() == 0)
                {
                    var position = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => Entities.Objects.X2SinkingPlatform.PlaceNative(engine, position));
                    continue;
                }
                if (type == 0 && package.Game == Content.OriginalGame.X2 && package.Stage == 3 &&
                    record.GetProperty("id").GetInt32() == 0x0F && record.GetProperty("subtype").GetByte() == 0)
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => engine.Entities.Create<Entities.Objects.X2CrabShutter>(new { Origin = marker })
                        .Target.Place(respawnable: false));
                    continue;
                }
                if (type == 0 && package.Game == Content.OriginalGame.X2 && package.Stage == 3 &&
                    record.GetProperty("id").GetInt32() == 0x10)
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => engine.Entities.Create<Entities.X2WaterDescent>(new { Origin = marker })
                        .Target.Place(respawnable: false));
                    continue;
                }
                if (type == 0 && package.Game == Content.OriginalGame.X3 && package.Stage is 2 or 5 or 6 or 9 &&
                    record.GetProperty("id").GetInt32() == 0x1A)
                {
                    var center = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => engine.Entities.Create<Entities.Objects.VileTransporter>(new { Origin = center }).Target?.Spawn());
                }
                if (type != 2)
                    continue;
                int eventId = record.GetProperty("id").GetInt32();
                if (eventId == 0x10 && package.Game == Content.OriginalGame.X3 && package.Stage == 0 &&
                    record.GetProperty("subtype").GetByte() == 0)
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => engine.Content.TryCreateEntity("logic_x3_maoh_stage", engine, marker, out _));
                    continue;
                }
                if (eventId == 5 && package.Game == Content.OriginalGame.X3 && package.Stage == 3)
                {
                    var marker = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine =>
                    {
                        engine.PrepareBeetleScenery();
                        engine.Entities.Create<Entities.Logical.X3BeetleSky>(new { Origin = marker }).Target.Place();
                    });
                    continue;
                }
                if (eventId == 8 && package.Game == Content.OriginalGame.X3 && package.Stage == 4 &&
                    record.GetProperty("subtype").GetByte() == 0x80)
                {
                    legacyBlend = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    continue;
                }
                if (eventId == 0 && package.Game == Content.OriginalGame.X1)
                {
                    // Sigma II has two locks at the same pixel. Reserve them in export order.
                    var position = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    if (!x1Regions.TryGetValue(position, out var regions))
                        x1Regions.Add(position, regions = new());
                    regions.Enqueue(record.GetProperty("subtype").GetByte());
                    continue;
                }
                if (eventId == 0x14 && package.Game == Content.OriginalGame.X1 && package.Stage == 1 &&
                    record.GetProperty("subtype").GetByte() is 0 or 1)
                {
                    var position = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    string factory = record.GetProperty("subtype").GetByte() == 0
                        ? "logic_utuboros_vertical" : "logic_utuboros_horizontal";
                    result.Add(engine => engine.Content.TryCreateEntity(factory, engine, position, out _));
                    continue;
                }
                if (eventId == 0x20 && package.Game == Content.OriginalGame.X1 && package.Stage is 5 or 10)
                {
                    var position = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    result.Add(engine => engine.Content.TryCreateEntity("logic_storm_eagle_room", engine, position, out _));
                    continue;
                }
                if (eventId == 2 && package.Game == Content.OriginalGame.X1)
                {
                    gates.Add((new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32()),
                        record.GetProperty("subtype").GetByte()));
                    continue;
                }
                if (eventId == 0x0B)
                {
                    int parameter = record.GetProperty("subtype").GetByte();
                    var position = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                    markers[(position, parameter & 0x3F)] = (parameter & 0xC0) switch
                    {
                        0x40 => CheckpointActivation.PastY,
                        0x80 => CheckpointActivation.AtOrBeforeX,
                        0xC0 => CheckpointActivation.AtOrBeforeY,
                        _ => CheckpointActivation.PastX
                    };
                    continue;
                }
                int selector = eventId - 0x15;
                if (selector is < 0 or > 5)
                    continue;
                var point = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                streamed.Add((point, (Entities.Triggers.DynamicProperty)(selector % 3), selector < 3
                    ? Entities.Triggers.SplitterTriggerOrientation.VERTICAL : Entities.Triggers.SplitterTriggerOrientation.HORIZONTAL));
            }
        var scripts = new Dictionary<string, (string Language, string Source)>(StringComparer.Ordinal);
        var fileLanguages = new Dictionary<string, string>(StringComparer.Ordinal);
        if (package.Entries.TryGetValue("scripts/scripts.json", out var definitions))
            foreach (var definition in definitions.EnumerateArray())
            {
                string id = definition.GetProperty("id").GetString();
                string language = definition.TryGetProperty("language", out var lang) ? lang.GetString() : "lua";
                bool inline = definition.TryGetProperty("source", out var sourceValue);
                bool file = definition.TryGetProperty("file", out var fileValue);
                if (inline == file)
                    throw new InvalidDataException("A script must declare exactly one source or file.");
                string source = inline ? sourceValue.GetString() : package.ScriptSources.TryGetValue(fileValue.GetString(), out var text)
                    ? text : throw new InvalidDataException("Script manifest references a missing source file.");
                if (file)
                {
                    string path = fileValue.GetString();
                    if (fileLanguages.TryGetValue(path, out string previous) && !string.Equals(previous, language, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("A script file cannot declare conflicting languages.");
                    fileLanguages[path] = language;
                }
                if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(language) || source == null || source.Length > 262144
                    || !scripts.TryAdd(id, (language, source)))
                    throw new InvalidDataException("Invalid or duplicate level script.");
                result.Add(engine => engine.PrecacheScript(id, source, language));
            }
        // File paths are usable asset IDs. Lua is inferred only when no manifest language was declared.
        foreach (var pair in package.ScriptSources)
        {
            if (!fileLanguages.TryGetValue(pair.Key, out string language))
            {
                if (!pair.Key.EndsWith(".lua", StringComparison.OrdinalIgnoreCase))
                    continue;
                language = "lua";
            }
            if (scripts.TryGetValue(pair.Key, out var existing))
            {
                if (!string.Equals(existing.Language, language, StringComparison.OrdinalIgnoreCase) || existing.Source != pair.Value)
                    throw new InvalidDataException("Conflicting script file alias.");
                continue;
            }
            scripts.Add(pair.Key, (language, pair.Value));
            result.Add(engine => engine.PrecacheScript(pair.Key, pair.Value, language));
        }
        void PlaceCrystalLight(Vector origin) =>
            result.Add(engine => engine.Entities.Create<X2CrystalLight>(new { Origin = origin }).Target.Place());
        if (!package.Entries.TryGetValue("entities/entities.json", out var entities))
        {
            foreach (var point in crystalLights) PlaceCrystalLight(point);
            return result;
        }
        var connections = ReadOutputs(entities);
        result.Add(engine => engine.EntityOutputs.Configure(connections));
        MapAnimationPlacements mapAnimations = null;
        HashSet<string> propSheets = null;
        var genericClasses = EntitySchema.Classes().ToDictionary(c => c.ClassName, StringComparer.Ordinal);
        foreach (var entity in entities.EnumerateArray())
        {
            string name = entity.GetProperty("ClassName").GetString();
            var properties = entity.GetProperty("Properties");
            if (legacyBlend.HasValue && name == "env_foreground_blend" &&
                properties.EnumerateObject().Any(p => p.Name.Equals("origin", StringComparison.OrdinalIgnoreCase) &&
                    JsonLevelLoader.Position(p.Value) == legacyBlend.Value))
                legacyBlend = null;
            if (name == "hud_dialogue")
            {
                string Value(string key) => properties.EnumerateObject().FirstOrDefault(p => p.Name.Equals(key, StringComparison.OrdinalIgnoreCase)).Value is
                    { ValueKind: JsonValueKind.String } value ? value.GetString() : null;
                string dialogueText = Value("Text"), dialogueFile = Value("File");
                result.Add(engine => engine.PrecacheDialogue(dialogueText, dialogueFile));
            }
            if (name is "func_capsule_x1" or "func_capsule_x3")
            {
                // Read existing packages through the same configurable entity;
                // regeneration writes only the common classname/properties.
                var converted = JsonNode.Parse(properties.GetRawText()).AsObject();
                converted["Game"] = name.EndsWith("x1", StringComparison.Ordinal) ? "X1" : "X3";
                if (converted.Remove("Sequence", out var sequence))
                {
                    string preset = sequence.GetValue<string>();
                    converted["Part"] = preset == "HyperChip" ? "Helmet, Arms, Body, Legs" : preset.Replace("Chip", "");
                    converted["Enhanced"] = preset.EndsWith("Chip", StringComparison.Ordinal);
                    converted["HyperChip"] = preset == "HyperChip";
                }
                properties = JsonSerializer.SerializeToElement(converted); name = "func_capsule";
            }
            string mapClass = entity.TryGetProperty("EditorClassName", out var editorClass) ? editorClass.GetString() : null;
            if (string.IsNullOrWhiteSpace(mapClass) && name != "original_object") mapClass = name;
            string editorTarget = connections.Count != 0 ? EditorTarget(entity, properties) : null;
            Guid? outputIdentity = entity.TryGetProperty("EditorId", out var editorValue) && Guid.TryParse(editorValue.GetString(), out var editorGuid) ? editorGuid : null;
            if (name == "ambient_generic")
            {
                var sound = LevelSoundDefinition.Read(properties);
                int channel = properties.TryGetProperty("channel", out var channelValue) ? channelValue.GetInt32() : 3;
                if (channel is < 0 or > 7)
                    throw new InvalidDataException("Invalid ambient sound channel.");
                bool silent = properties.TryGetProperty("startSilent", out var silentValue) && silentValue.GetBoolean();
                string target = properties.TryGetProperty("targetname", out var targetValue) ? targetValue.GetString() : null;
                result.Add(engine =>
                {
                    sound.Precache(engine);
                    Entities.Logical.AmbientGeneric entity = engine.Entities.Create<Entities.Logical.AmbientGeneric>(new
                    {
                        SoundName = sound.Name,
                        Channel = channel,
                        StartSilent = silent,
                        StopTime = sound.StopTime,
                        LoopTime = sound.LoopTime
                    });
                    if (target != null)
                        entity.TargetName = target;
                    ApplyMetadata(entity, properties, editorTarget, outputIdentity, mapClass);
                    entity.Spawn();
                });
            }
            else if (name == "point_console")
            {
                string message = properties.TryGetProperty("message", out var messageValue) ? messageValue.GetString() : "";
                string severityName = properties.TryGetProperty("severity", out var severityValue) ? severityValue.GetString() : "Information";
                if (message == null || message.Length > 32768 || !Enum.TryParse<EngineLogSeverity>(severityName, true, out var severity) || !Enum.IsDefined(severity))
                    throw new InvalidDataException("Invalid point_console message or severity.");
                string target = properties.TryGetProperty("targetname", out var targetValue) ? targetValue.GetString() : null;
                result.Add(engine =>
                {
                    Entities.Logical.PointConsole logger = engine.Entities.Create<Entities.Logical.PointConsole>(new
                    {
                        Message = message,
                        Severity = severity
                    });
                    if (target != null)
                        logger.TargetName = target;
                    ApplyMetadata(logger, properties, editorTarget, outputIdentity, mapClass);
                    logger.Spawn();
                });
            }
            else if (name == "logic_script")
            {
                string id = properties.GetProperty("script").GetString();
                if (id == null || !scripts.ContainsKey(id))
                    throw new InvalidDataException("logic_script references a missing script asset.");
                string target = properties.TryGetProperty("targetname", out var targetName) ? targetName.GetString() : null;
                string think = properties.TryGetProperty("thinkfunction", out var thinkName) ? thinkName.GetString() : "Think";
                bool enabled = !properties.TryGetProperty("enabled", out var enabledValue) || enabledValue.GetBoolean();
                bool levelEvents = properties.TryGetProperty("levelEvents", out var eventValue) && eventValue.GetBoolean();
                result.Add(engine =>
                {
                    var script = engine.AddLogicScript(id, target);
                    script.ThinkFunction = think;
                    // StartEnabled also guards level events delivered before the deferred spawn.
                    script.StartEnabled = enabled;
                    script.ReceiveLevelEvents = levelEvents;
                    ApplyMetadata(script, properties, editorTarget, outputIdentity, mapClass);
                });
            }
            else if (name == "original_object")
            {
                ushort id = properties.GetProperty("id").GetByte();
                ushort subtype = properties.GetProperty("subid").GetByte();
                var position = JsonLevelLoader.Position(properties.GetProperty("origin"));
                Content.OriginalGame? sourceGame = null;
                if (properties.TryGetProperty("game", out var source))
                {
                    if (!Enum.TryParse<Content.OriginalGame>(source.GetString(), true, out var parsed) || !Enum.IsDefined(parsed))
                        throw new InvalidDataException("Invalid original-object game.");
                    sourceGame = parsed;
                }
                // Preserve the exported camera order. This stage program has no enemy sprite.
                bool sceneryTransfer = id == 2 && (sourceGame == null || sourceGame == Content.OriginalGame.X2) &&
                    sceneryTransfers.Contains((position, subtype));
                bool lightning = id == 0x2B && subtype == 0 && (sourceGame == null || sourceGame == Content.OriginalGame.X2) &&
                    spongeLightning.Remove(position);
                result.Add(engine =>
                {
                    if ((!sourceGame.HasValue || sourceGame == engine.CurrentGame) && !engine.StageObjectEnabled(id))
                        return;
                    Entity actor;
                    if (sceneryTransfer && engine.CurrentGame == Content.OriginalGame.X2 &&
                        engine.Content.TryCreateEntity("logic_x2_volcano_transfer", engine, position, out var transfer))
                        actor = transfer;
                    else if (lightning && engine.CurrentGame == Content.OriginalGame.X2 &&
                        engine.Content.TryCreateEntity("logic_x2_rightod_lightning", engine, position, out var bolt))
                        actor = bolt;
                    else if (sourceGame.HasValue)
                    {
                        if (!engine.Content.TryCreate(sourceGame.Value, id, engine, subtype, position, out var native))
                        {
                            // Editor class definitions retain the source game even for legacy engine factories.
                            // Keep cross-game content optional: only the map's own game may use that dispatcher.
                            native = sourceGame.Value == engine.CurrentGame ? engine.AddObjectEvent(id, subtype, position) : null;
                            if (native == null) throw new InvalidDataException($"No content module provides {sourceGame}/{id:X2}.");
                        }
                        actor = native;
                    }
                    else
                        actor = engine.AddObjectEvent(id, subtype, position);
                    ApplyMetadata(actor, properties, editorTarget, outputIdentity, mapClass);
                });
            }
            else if (name == "boss_door")
            {
                bool second = properties.GetProperty("secondDoor").GetBoolean();
                var position = JsonLevelLoader.Position(properties.GetProperty("origin"));
                bool x1Door = x1Doors.Remove((position, second), out var placement);
                bool openAtEntry = openX3Doors.Remove((position, second));
                bool nativeDoor = x2Doors.Remove((position, second), out bool keepsSlotOffscreen);
                bool introPanel = !second && package.Entries.TryGetValue("events/native.json", out var panelRows) &&
                    UsesLegacyX3IntroPanel(package.Game, package.Stage, package.NativeControllersEnabled, panelRows, position, properties);
                result.Add(engine =>
                {
                    var door = engine.AddBossDoor(second ? (byte) 0x80 : (byte) 0, position).Target;
                    ApplyMetadata(door, properties, editorTarget, outputIdentity, mapClass);
                    door.OpenAtEntry = openAtEntry;
                    if (introPanel) door.Style = Entities.Objects.BossDoorStyle.Room;
                    if (x1Door) door.BindX1StageDoor(placement.Parameter, placement.Link);
                    if (nativeDoor) door.BindX2StageDoor(keepsSlotOffscreen);
                });
            }
            else if (name == "trigger_change_dynamic_property")
            {
                var position = JsonLevelLoader.Position(properties.GetProperty("origin"));
                var prop = properties.GetProperty("prop").GetString()?.Trim().ToLowerInvariant() switch
                {
                    "objecttile" or "object_tile" => Entities.Triggers.DynamicProperty.OBJECT_TILE,
                    "backgroundtile" or "background_tile" => Entities.Triggers.DynamicProperty.BACKGROUND_TILE,
                    "palette" => Entities.Triggers.DynamicProperty.PALETTE,
                    _ => throw new InvalidDataException($"Unknown dynamic level property '{properties.GetProperty("prop").GetString()}'. Expected objectTile, backgroundTile or palette.")
                };
                var orientation = Enum.Parse<Entities.Triggers.SplitterTriggerOrientation>(properties.GetProperty("orientation").GetString(), true);
                int forward = properties.GetProperty("forward").GetInt32(), backward = properties.GetProperty("backward").GetInt32();
                package.ValidateDynamicSelectors(prop, forward, backward);
                bool stream = streamed.Remove((position, prop, orientation));
                result.Add(engine => ApplyMetadata(engine.AddChangeDynamicPropertyTrigger(position, prop, forward, backward, orientation, stream), properties, editorTarget, outputIdentity, mapClass));
            }
            else if (Factories.TryGetValue(name, out var factory) &&
                (name != "func_capsule" || properties.TryGetProperty("subid", out _)))
            {
                var origin = JsonLevelLoader.Position(properties.GetProperty("origin"));
                ushort subid = properties.TryGetProperty("subid", out var value) ? value.GetUInt16() : (ushort) 0;
                result.Add(engine => ApplyMetadata(factory(engine, subid, origin), properties, editorTarget, outputIdentity, mapClass));
            }
            else if (name == "trigger_checkpoint")
            {
                ushort point = properties.GetProperty("id").GetUInt16();
                var placement = JsonLevelLoader.Position(properties.GetProperty("origin"));
                if (gates.Remove((placement, point)))
                {
                    // Pre-clear-gate packages stored the row index as a checkpoint.
                    var (top, middle, bottom, right, respawn) = point switch
                    {
                        0 => (2, 2, 2, 3584, 1),
                        1 => (0, 0, 0, 5376, -1),
                        2 => (54, 138, 174, 768, 1),
                        3 => (204, 209, 209, 1280, 2),
                        4 => (54, 138, 174, 1792, 3),
                        5 => (474, 475, 475, 2816, 4),
                        6 => (158, 149, 149, 4352, 5),
                        _ => throw new InvalidDataException("Unknown fortress gate.")
                    };
                    result.Add(engine =>
                    {
                        Entities.Logical.ClearGate gate = engine.Entities.Create<Entities.Logical.ClearGate>();
                        gate.Origin = placement;
                        gate.TopMap = top;
                        gate.MiddleMap = middle;
                        gate.BottomMap = bottom;
                        gate.CameraRight = right;
                        gate.RespawnPoint = respawn;
                        ApplyMetadata(gate, properties, editorTarget, outputIdentity, mapClass);
                        gate.Place(false);
                    });
                    continue;
                }
                if (!package.Entries.TryGetValue("checkpoints/checkpoints.json", out var checkpoints) || point >= checkpoints.GetArrayLength())
                    throw new InvalidDataException("Checkpoint trigger references a missing checkpoint.");
                markers.Remove((placement, point), out var activation);
                result.Add(engine => ApplyMetadata(engine.AddCheckpointTrigger(point, placement, activation), properties, editorTarget, outputIdentity, mapClass));
            }
            else if (name == "trigger_camera_lock")
            {
                var schema = EntitySchema.Describe(name, typeof(Entities.Triggers.CameraLockTrigger));
                var values = EntitySchema.ReadProperties(schema, properties, rejectUnknown: false);
                var box = properties.TryGetProperty("boundingBox", out var value) ? value : properties.GetProperty("boudingBox");
                var bounds = JsonLevelLoader.Bounds(box);
                var extensions = properties.GetProperty("extensions").EnumerateArray().Select(JsonLevelLoader.Position).ToArray();
                Vector? offset = properties.TryGetProperty("CameraEntryOffset", out var entry) && entry.ValueKind != JsonValueKind.Null
                    ? JsonLevelLoader.Position(entry) : null;
                // Only legacy Intro packages relied on rounded centers. Preserve explicit
                // offsets on authored locks and leave unmarked rectangles resident.
                Vector marker = offset.HasValue ? bounds.Origin + offset.Value
                    : new Vector(bounds.Center.X.Ceil(), bounds.Center.Y.Ceil());
                byte? region = (offset.HasValue || package.Stage == 0) &&
                    x1Regions.TryGetValue(marker, out var regions) && regions.TryDequeue(out var sourceRegion)
                    ? sourceRegion : null;
                result.Add(engine =>
                {
                    bool stream = region.HasValue && engine.UseOriginalObjectSlots;
                    Vector? activation = stream ? marker - bounds.Origin : region.HasValue ? null : offset;
                    var trigger = engine.AddCameraLockTrigger(bounds, extensions, activation);
                    ApplyMetadata(trigger, properties, editorTarget, outputIdentity, mapClass, values);
                    if (region.HasValue)
                    {
                        trigger.Target.CameraEntryOffset = activation;
                        if (stream)
                            trigger.Target.X1RegionIndex = region;
                    }
                });
                // X3/04 native records 5..7 place the blend between two locks at the same marker.
                if (legacyBlend == marker && blendOrder < 0) blendOrder = result.Count;
            }
            else if (name == "env_palette_animation")
            {
                var schema = genericClasses[name];
                var values = EntitySchema.ReadProperties(schema, properties);
                string program = values.TryGetValue(nameof(Entities.Logical.PaletteAnimation.Program), out var programValue) ? programValue as string : null;
                var data = ReadProgram(program);
                int first = (int)values.GetValueOrDefault(nameof(Entities.Logical.PaletteAnimation.StartFrame), 0);
                int delay = (int)values.GetValueOrDefault(nameof(Entities.Logical.PaletteAnimation.InitialDelay), 0);
                int step = (int)values.GetValueOrDefault(nameof(Entities.Logical.PaletteAnimation.HorizontalStep), 0);
                data.ValidateStart(first, delay, step);
                values.TryGetValue(nameof(Entities.Logical.PaletteAnimation.AlternateProgram), out var alternate);
                values.TryGetValue(nameof(Entities.Logical.PaletteAnimation.AlternateWeapon), out var weapon);
                if (!string.IsNullOrWhiteSpace(alternate as string) || !string.IsNullOrWhiteSpace(weapon as string))
                {
                    if (string.IsNullOrWhiteSpace(weapon as string))
                        throw new InvalidDataException("Alternate palette requires an inventory weapon.");
                    var variant = ReadProgram(alternate as string);
                    variant.ValidateStart(first, delay, step);
                }
                result.Add(engine =>
                {
                    var animation = engine.Entities.Create<Entities.Logical.PaletteAnimation>().Target;
                    if (mapClass != name) animation.MapClassName = mapClass;
                    animation.ApplyLevelProperties(values);
                    if (delayedPalettes?.Contains(new(animation.Origin.X, animation.Origin.Y, program)) == true)
                        animation.DeferCameraAdmission = true;
                    animation.Prepare(data);
                    if (ostrichSand == animation.Origin && data.FirstColor == 5 && data.Frames[0].Colors.Length == 3 &&
                        animation.SpawnOnCameraColumn && animation.InitializeImmediately && animation.AdvanceOnInitialization &&
                        animation.PresenceBounds != Box.EMPTY_BOX)
                        animation.SandPhase = Entities.Logical.OstrichSandPhase.Hidden;
                    if (editorTarget != null) animation.TargetName = editorTarget;
                    if (outputIdentity.HasValue) engine.EntityOutputs.RegisterEntity(outputIdentity.Value, animation);
                    if (animation.SpawnOnNear) animation.Place(animation.Respawnable, animation.SpawnOnlyOnDirection);
                    else animation.Spawn();
                });
                // At the first three checkpoints $27 shares a position
                // with both palette programs and is admitted between them.
                if (program == "animations/palette-13.json" &&
                    values.GetValueOrDefault(nameof(Entity.Origin)) is Vector point && crystalLights.Remove(point))
                    PlaceCrystalLight(point);
            }
            else if (genericClasses.TryGetValue(name, out var schema))
            {
                var values = EntitySchema.ReadProperties(schema, properties);
                if (schema.Type == typeof(PropSprite))
                {
                    var (asset, tag) = PropSprite.ReadAnimationBinding(properties);
                    if (asset != null)
                    {
                        string resolved = package.GetSpriteAnimation(asset).ResolveTag(tag);
                        values[nameof(PropSprite.AnimationTag)] = resolved;
                        // Legacy selectors are applied again after Spawn, when the sheet exists.
                        // Only the resolved tag chooses a bound prop's startup pose.
                        values.Remove(nameof(Sprite.CurrentAnimationIndex));
                        values.Remove(nameof(Sprite.CurrentAnimationName));
                        values[nameof(Sprite.InitialAnimationName)] = resolved;
                        if ((propSheets ??= new(StringComparer.OrdinalIgnoreCase)).Add(asset))
                            result.Add(engine => engine.PrecacheLevelSpriteAnimation(PropSprite.LevelSheetName(asset), asset, package));
                    }
                }
                if (schema.Type == typeof(Entities.Logical.MapAnimation))
                    (mapAnimations ??= new MapAnimationPlacements(package)).Validate(values);
                if (schema.Type == typeof(Entities.Logical.MagneticField))
                {
                    foreach (string key in new[] { "UpwardPalette", "DownwardPalette" })
                        if (values.TryGetValue(key, out var entry) && entry is string path && !string.IsNullOrWhiteSpace(path))
                            ReadProgram(path);
                }
                bool backgroundPlane = schema.Type == typeof(Entities.Logical.ParallaxPlane);
                if (backgroundPlane || schema.Type == typeof(Entities.Logical.ScrollingOverlay))
                {
                    if (!values.TryGetValue("Image", out var value) || value is not string path ||
                        !package.Entries.TryGetValue(path, out var image))
                        throw new InvalidDataException("Missing scenery plane image.");
                    if (backgroundPlane && values.TryGetValue(nameof(Entities.Logical.ParallaxPlane.BackgroundTileBank), out var bank) &&
                        bank is int selector && selector != -1)
                        package.ValidateDynamicSelectors(Entities.Triggers.DynamicProperty.BACKGROUND_TILE, selector);

                    // One image can serve both roles. The foreground has a stricter index range.
                    if (!scenery.TryGetValue((path, backgroundPlane), out var plane))
                    {
                        plane = BaseEngine.ScenerySource.Read(path, image, backgroundPlane);
                        scenery.Add((path, backgroundPlane), plane);
                    }
                    bool snowfall = values.TryGetValue("Snowfall", out var snow) && snow is true;
                    result.Add(engine => engine.PrepareSceneryOverlay(path, plane, backgroundPlane, snowfall));
                }
                result.Add(engine =>
                {
                    Entity instance = engine.Entities.Create(schema.Type, null);
                    if (mapClass != name) instance.MapClassName = mapClass;
                    instance.ApplyLevelProperties(values);
                    if (instance is Entities.Objects.ArmorCapsule capsule)
                    {
                        if (x2CapsuleMarkers.Count == 1) capsule.BindX2CameraMarker(package.Stage, x2CapsuleMarkers[0]);
                        if (x3CapsuleMarkers.Count == 1) capsule.BindX3CameraMarker(package.Stage, x3CapsuleMarkers[0]);
                    }
                    if (editorTarget != null)
                        instance.TargetName = editorTarget;
                    if (outputIdentity.HasValue)
                        engine.EntityOutputs.RegisterEntity(outputIdentity.Value, instance);
                    // Authored properties must be applied before a placed sprite
                    // creates its resources. This also preserves its declared
                    // proximity/respawn policy instead of spawning it offscreen.
                    if (instance.SpawnOnNear)
                        instance.Place(instance.Respawnable, instance.SpawnOnlyOnDirection);
                    else
                        instance.Spawn();
                });
            }
            else
            {
                throw new InvalidDataException($"Entity '{name}' is not supported by independent level packages.");
            }
        }
        foreach (var point in crystalLights) PlaceCrystalLight(point);
        if (legacyBlend is Vector legacyBlendOrigin)
        {
            // Older packages contain the native marker but omit the $39:BA6D interval.
            result.Insert(blendOrder < 0 ? result.Count : blendOrder, engine =>
                engine.Entities.Create<Entities.Logical.ForegroundBlend>(new
                {
                    Origin = legacyBlendOrigin, MinimumPlayerX = 0x0400, MaximumPlayerX = 0x07F0
                }).Target.Place());
        }
        if (package.Game == Content.OriginalGame.X3 && package.NativeControllersEnabled &&
            package.Entries.ContainsKey("events/native.json"))
        {
            if (package.Entries.TryGetValue("checkpoints/checkpoints.json", out var followPoints) &&
                X3CheckpointModes(package.Entries["level.json"], followPoints, entities) is string followModes)
                result.Add(engine => engine.Entities.Create<Entities.Logical.BackgroundFollow>(
                    new { CheckpointModes = followModes }).Target.Spawn());
            result.Add(engine => engine.Entities.Create<X3CameraBoundsController>().Target.Spawn());
        }
        result.Add(engine => engine.EntityOutputs.Bind());
        return result;
    }
    // $00:E552 installs the initial mode even when the map contains
    // no type 2 / $04 scroll changes. Older exports in that case retained
    // the complete checkpoint but omitted its background controller.
    internal static string X3CheckpointModes(JsonElement metadata, JsonElement points, JsonElement entities)
    {
        if (!metadata.TryGetProperty("sourceSha1", out var source) || source.ValueKind != JsonValueKind.String ||
            !StagePaletteWriteMasks.IsSupported(Content.OriginalGame.X3, source.GetString()) ||
            points.ValueKind != JsonValueKind.Array || entities.EnumerateArray().Any(e =>
                e.GetProperty("ClassName").GetString() is "env_background_follow" or "env_background_scroll"))
            return null;

        var modes = new List<string>();
        foreach (var point in points.EnumerateArray())
        {
            if (!point.TryGetProperty("nativeRecord", out var record) || record.ValueKind != JsonValueKind.String ||
                record.GetString() is not { Length: 64 } bytes || !bytes.All(Uri.IsHexDigit)) return null;
            string mode = Convert.FromHexString(bytes)[31] switch
            {
                2 => "Half", 4 => "Full", 12 => "Hold", 14 => "HalfX", 16 => "HalfY", _ => null
            };
            if (mode == null) return null;
            modes.Add(mode);
        }
        return modes.Any(mode => mode != "Half") ? string.Join(",", modes) : null;
    }

    private static void ApplyMetadata(object value, JsonElement properties, string target, Guid? identity, string mapClass,
        IReadOnlyDictionary<string, object> prepared = null)
    {
        Entity entity = Resolve(value);
        if (entity == null)
            return;
        if (!string.IsNullOrWhiteSpace(mapClass) && mapClass != EntitySelector.ClassName(entity.GetType()))
            entity.MapClassName = mapClass;
        entity.ApplyLevelProperties(prepared ?? EntitySchema.ReadProperties(EntitySchema.Describe(entity.GetType().Name, entity.GetType()), properties, rejectUnknown: false));
        if (target != null)
            entity.TargetName = target;
        if (identity.HasValue)
            BaseEngine.Engine.EntityOutputs.RegisterEntity(identity.Value, entity);
    }
    private static void PrepareItemTracerTargets(LevelPackage package, List<Action<BaseEngine>> result)
    {
        // Older imported levels retain these native records but did not emit
        // authored hint entities. Preserve them without reopening a ROM or
        // regenerating graphics; explicit authored hints take precedence.
        if (package.Game != Content.OriginalGame.X2 || !package.NativeControllersEnabled || !package.Entries.TryGetValue("events/native.json", out var native))
            return;
        var authored = new HashSet<Vector>();
        if (package.Entries.TryGetValue("entities/entities.json", out var entities))
            foreach (var entity in entities.EnumerateArray())
                if (entity.GetProperty("ClassName").GetString() == "info_item_tracer_target")
                    foreach (var property in entity.GetProperty("Properties").EnumerateObject())
                        if (property.Name.Equals("origin", StringComparison.OrdinalIgnoreCase))
                            authored.Add(JsonLevelLoader.Position(property.Value));
        foreach (var record in native.EnumerateArray())
            if (record.GetProperty("type").GetInt32() == 1 && record.GetProperty("id").GetInt32() == 0x3B)
            {
                Vector position = new(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
                if (authored.Add(position))
                    result.Add(engine => engine.AddItemTracerTarget(position));
            }
    }
    private static string EditorTarget(JsonElement definition, JsonElement properties)
    {
        var target = properties.EnumerateObject().FirstOrDefault(p => p.Name.Equals("targetname", StringComparison.OrdinalIgnoreCase));
        if (target.Value.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(target.Value.GetString()))
            return target.Value.GetString();
        return definition.TryGetProperty("EditorId", out var id) && Guid.TryParse(id.GetString(), out var parsed) ? "_editor_" + parsed.ToString("N") : null;
    }
    private static List<LevelOutputConnection> ReadOutputs(JsonElement entities)
    {
        var result = new List<LevelOutputConnection>();
        var targets = new Dictionary<Guid, string>();
        foreach (var entity in entities.EnumerateArray())
            if (entity.TryGetProperty("EditorId", out var id) && Guid.TryParse(id.GetString(), out var guid))
                targets.Add(guid, EditorTarget(entity, entity.GetProperty("Properties")));
        foreach (var entity in entities.EnumerateArray())
        {
            if (!entity.TryGetProperty("Outputs", out var outputs))
                continue;
            foreach (var output in outputs.EnumerateArray())
            {
                string source = entity.TryGetProperty("EditorId", out var sourceValue) && Guid.TryParse(sourceValue.GetString(), out var sourceId) ? "@" + sourceId.ToString("N") : EditorTarget(entity, entity.GetProperty("Properties"));
                if (result.Count >= 4096)
                    throw new InvalidDataException("At most 4096 connections are supported.");
                string target = output.GetProperty("target").GetString();
                if (Guid.TryParse(target, out var destination))
                    target = "@" + destination.ToString("N");
                Guid id = output.GetProperty("id").GetGuid();
                string action = output.GetProperty("output").GetString(), input = output.GetProperty("input").GetString();
                string parameter = output.TryGetProperty("parameter", out var value) ? value.GetString() : "";
                double delay = output.TryGetProperty("delay", out value) ? value.GetDouble() : 0;
                bool once = output.TryGetProperty("once", out value) && value.GetBoolean();
                int? maxFireCount = output.TryGetProperty("maxFireCount", out value) && value.ValueKind != JsonValueKind.Null ? value.GetInt32() : null;
                bool overrideParameter = output.TryGetProperty("overrideParameter", out value) && value.GetBoolean();
                if (id == Guid.Empty || !double.IsFinite(delay) || delay is < 0 or > 86400 || maxFireCount is 0 or < -1 || (parameter?.Length ?? 0) > 16384)
                    throw new InvalidDataException("Invalid level entity output.");
                result.Add(new(id, source, action, target, input, parameter, delay, once, maxFireCount, overrideParameter));
            }
        }
        if (result.Select(c => c.Id).Distinct().Count() != result.Count)
            throw new InvalidDataException("Duplicate entity output IDs.");
        return result;
    }

    internal static Vector[] ReadDopplerPads(JsonElement events)
    {
        var pads = new Vector[8];
        int present = 0;
        foreach (var record in events.EnumerateArray())
        {
            if (record.GetProperty("type").GetInt32() != 0 || record.GetProperty("id").GetInt32() != 0x0D)
                continue;
            int number = record.GetProperty("subtype").GetInt32();
            if (number is < 1 or > 8 || (present & (1 << (number - 1))) != 0) return [];
            pads[number - 1] = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
            present |= 1 << (number - 1);
        }
        return present == 255 ? pads : [];
    }
}
