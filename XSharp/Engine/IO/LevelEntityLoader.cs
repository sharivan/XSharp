using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.IO;

internal static class LevelEntityLoader
{
    private static readonly Dictionary<string, Action<BaseEngine, ushort, Vector>> Factories = new(StringComparer.Ordinal)
    {
        ["big_ammo_recover"] = (engine, subid, origin) => engine.AddBigAmmoRecover(origin),
        ["big_health_recover"] = (engine, subid, origin) => engine.AddBigHealthRecover(origin),
        ["boss_armored_armadillo"] = (engine, subid, origin) => engine.AddArmoredArmadillo(subid, origin),
        ["boss_boomer_kuwanger"] = (engine, subid, origin) => engine.AddBoomerKuwanger(origin),
        ["boss_bosspider"] = (engine, subid, origin) => engine.Content.TryCreate(Content.OriginalGame.X1, 0x63, engine, subid, origin, out _),
        ["boss_chill_penguin"] = (engine, subid, origin) => engine.AddChillPenguin(origin),
        ["boss_drex"] = (engine, subid, origin) => engine.AddDRex(subid, origin),
        ["boss_flame_mammoth"] = (engine, subid, origin) => engine.AddFlameMammoth(origin),
        ["boss_jedi_sigma"] = (engine, subid, origin) => engine.AddJediSigma(origin),
        ["boss_launch_octupus"] = (engine, subid, origin) => engine.AddLaunchOctupus(subid, origin),
        ["boss_rangda_bangda"] = (engine, subid, origin) => engine.AddRangdaBangda(subid, origin),
        ["boss_ride_armor_vile"] = (engine, subid, origin) => engine.AddRideArmorVile(subid, origin),
        ["boss_spirk_mandrill"] = (engine, subid, origin) => engine.AddSparkMandrill(subid, origin),
        ["boss_sting_chameleon"] = (engine, subid, origin) => engine.AddStingChameleon(subid, origin),
        ["boss_vile"] = (engine, subid, origin) => engine.AddVile(subid, origin),
        ["enemy_amenhopper"] = (engine, subid, origin) => engine.AddAmenhopper(subid, origin),
        ["enemy_armor_soldier"] = (engine, subid, origin) => engine.AddArmorSoldier(subid, origin),
        ["enemy_axe_max"] = (engine, subid, origin) => engine.AddAxeMax(subid, origin),
        ["enemy_ball_devoux"] = (engine, subid, origin) => engine.AddBallDeVoux(subid, origin),
        ["enemy_batton_bone_g"] = (engine, subid, origin) => engine.AddBattonBoneG(subid, origin),
        ["enemy_bee_blader"] = (engine, subid, origin) => engine.AddBeeBlader(subid, origin),
        ["enemy_bomb_been"] = (engine, subid, origin) => engine.AddBombBeen(subid, origin),
        ["enemy_compressor"] = (engine, subid, origin) => engine.AddCompressor(subid, origin),
        ["enemy_crusher"] = (engine, subid, origin) => engine.AddCrusher(subid, origin),
        ["enemy_death_rogumer_cannon"] = (engine, subid, origin) => engine.AddDeathRogumerCannon(subid, origin),
        ["enemy_dig_labour"] = (engine, subid, origin) => engine.AddDigLabour(subid, origin),
        ["enemy_dodge_blaster"] = (engine, subid, origin) => engine.AddDodgeBlaster(subid, origin),
        ["enemy_dripping_lava"] = (engine, subid, origin) => engine.AddDrippingLava(subid, origin),
        ["enemy_flame_pillar"] = (engine, subid, origin) => engine.AddFlamePillar(subid, origin),
        ["enemy_flammingle"] = (engine, subid, origin) => engine.AddFlammingle(subid, origin),
        ["enemy_gulpfer"] = (engine, subid, origin) => engine.AddGulpfer(subid, origin),
        ["enemy_gunvolt"] = (engine, subid, origin) => engine.AddGunVolt(subid, origin),
        ["enemy_hoganmer"] = (engine, subid, origin) => engine.AddHoganmer(subid, origin),
        ["enemy_hotarion"] = (engine, subid, origin) => engine.AddHotarion(subid, origin),
        ["enemy_kamminger"] = (engine, subid, origin) => engine.AddJamminger(subid, origin),
        ["enemy_ladder_yadder"] = (engine, subid, origin) => engine.AddLadderYadder(subid, origin),
        ["enemy_lift_cannon"] = (engine, subid, origin) => engine.AddLiftCannon(subid, origin),
        ["enemy_mad_pecker"] = (engine, subid, origin) => engine.AddMadPecker(subid, origin),
        ["enemy_mega_tortoise"] = (engine, subid, origin) => engine.AddMegaTortoise(subid, origin),
        ["enemy_metall_c15"] = (engine, subid, origin) => engine.AddMetallC15(subid, origin),
        ["enemy_missiles"] = (engine, subid, origin) => engine.AddMissiles(subid, origin),
        ["enemy_mole_borer"] = (engine, subid, origin) => engine.AddMoleBorer(subid, origin),
        ["enemy_planty"] = (engine, subid, origin) => engine.AddPlanty(subid, origin),
        ["enemy_ray_field"] = (engine, subid, origin) => engine.AddRayField(subid, origin),
        ["enemy_ray_trap"] = (engine, subid, origin) => engine.AddRayTrap(subid, origin),
        ["enemy_raybit"] = (engine, subid, origin) => engine.AddRayBit(subid, origin),
        ["enemy_road_attacker"] = (engine, subid, origin) => engine.AddRoadAttacker(subid, origin),
        ["enemy_rolling_gabyoall"] = (engine, subid, origin) => engine.AddRollingGabyoall(subid, origin),
        ["enemy_rush_roader"] = (engine, subid, origin) => engine.AddRushRoader(subid, origin),
        ["enemy_scriver"] = (engine, subid, origin) => engine.Content.TryCreate(Content.OriginalGame.X2, 0x09, engine, subid, origin, out _),
        ["enemy_sky_claw"] = (engine, subid, origin) => engine.AddSkyClaw(subid, origin),
        ["enemy_snow_ball"] = (engine, subid, origin) => engine.AddSnowball(subid, origin),
        ["enemy_snow_shooter"] = (engine, subid, origin) => engine.AddSnowShooter(subid, origin),
        ["enemy_spiky"] = (engine, subid, origin) => engine.AddSpiky(subid, origin),
        ["enemy_tombot"] = (engine, subid, origin) => engine.AddTombot(subid, origin),
        ["enemy_turn_cannon"] = (engine, subid, origin) => engine.AddTurnCannon(subid, origin),
        ["func_bk_elevator"] = (engine, subid, origin) => engine.AddBKElevator(subid, origin),
        ["func_capsule"] = (engine, subid, origin) => engine.AddCapsule(subid, origin),
        ["func_coil"] = (engine, subid, origin) => engine.AddCoil(subid, origin),
        ["func_igloo"] = (engine, subid, origin) => engine.AddIgloo(subid, origin),
        ["heart_tank"] = (engine, subid, origin) => engine.AddHeartTank(origin),
        ["life_up"] = (engine, subid, origin) => engine.AddLifeUp(origin),
        ["miniboss_thunder_slimer"] = (engine, subid, origin) => engine.AddThunderSlimer(subid, origin),
        ["prop_hover_platform"] = (engine, subid, origin) => engine.AddHoverPlatform(subid, origin),
        ["prop_prision_capsule"] = (engine, subid, origin) => engine.AddPrisionCapsule(subid, origin),
        ["prop_probe8201u"] = (engine, subid, origin) => engine.AddProbe8201U(subid, origin),
        ["small_ammo_recover"] = (engine, subid, origin) => engine.AddSmallAmmoRecover(origin),
        ["small_health_recover"] = (engine, subid, origin) => engine.AddSmallHealthRecover(origin),
        ["sub_tank"] = (engine, subid, origin) => engine.AddSubTank(origin),
        ["vehicle_minecart"] = (engine, subid, origin) => engine.AddMineCart(subid, origin),
        ["enemy_jamminger"] = (engine, subid, origin) => engine.AddJamminger(subid, origin),
        ["boss_spark_mandrill"] = (engine, subid, origin) => engine.AddSparkMandrill(subid, origin)
    };

    internal static IReadOnlyList<Action<BaseEngine>> Prepare(LevelPackage package)
    {
        var result = new List<Action<BaseEngine>>();
        var scripts = new Dictionary<string, (string Language, string Source)>(StringComparer.Ordinal);
        var fileLanguages = new Dictionary<string, string>(StringComparer.Ordinal);
        if (package.Entries.TryGetValue("scripts/scripts.json", out var definitions))
            foreach (var definition in definitions.EnumerateArray())
            {
                string id = definition.GetProperty("id").GetString();
                string language = definition.TryGetProperty("language", out var lang) ? lang.GetString() : "lua";
                bool inline = definition.TryGetProperty("source", out var sourceValue);
                bool file = definition.TryGetProperty("file", out var fileValue);
                if (inline == file) throw new InvalidDataException("A script must declare exactly one source or file.");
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
                    || !scripts.TryAdd(id, (language, source))) throw new InvalidDataException("Invalid or duplicate level script.");
                result.Add(engine => engine.PrecacheScript(id, source, language));
            }
        // File paths are usable asset IDs. Lua is inferred only when no manifest language was declared.
        foreach (var pair in package.ScriptSources)
        {
            if (!fileLanguages.TryGetValue(pair.Key, out string language))
            {
                if (!pair.Key.EndsWith(".lua", StringComparison.OrdinalIgnoreCase)) continue;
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
        if (!package.Entries.TryGetValue("entities/entities.json", out var entities))
            return result;
        foreach (var entity in entities.EnumerateArray())
        {
            string name = entity.GetProperty("ClassName").GetString();
            var properties = entity.GetProperty("Properties");
            if (name == "ambient_generic")
            {
                var sound = LevelSoundDefinition.Read(properties);
                int channel = properties.TryGetProperty("channel", out var channelValue) ? channelValue.GetInt32() : 3;
                if (channel is < 0 or > 7) throw new InvalidDataException("Invalid ambient sound channel.");
                bool silent = properties.TryGetProperty("startSilent", out var silentValue) && silentValue.GetBoolean();
                string target = properties.TryGetProperty("targetname", out var targetValue) ? targetValue.GetString() : null;
                result.Add(engine =>
                {
                    sound.Precache(engine);
                    Entities.Logical.AmbientGeneric entity = engine.Entities.Create<Entities.Logical.AmbientGeneric>(new
                    {
                        SoundName = sound.Name, Channel = channel, StartSilent = silent, StopTime = sound.StopTime, LoopTime = sound.LoopTime
                    });
                    if (target != null) entity.TargetName = target;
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
                    Entities.Logical.PointConsole logger = engine.Entities.Create<Entities.Logical.PointConsole>(new { Message = message, Severity = severity });
                    if (target != null) logger.TargetName = target;
                    logger.Spawn();
                });
            }
            else if (name == "logic_script")
            {
                string id = properties.GetProperty("script").GetString();
                if (id == null || !scripts.ContainsKey(id)) throw new InvalidDataException("logic_script references a missing script asset.");
                string target = properties.TryGetProperty("targetname", out var targetName) ? targetName.GetString() : null;
                string think = properties.TryGetProperty("thinkfunction", out var thinkName) ? thinkName.GetString() : "Think";
                bool enabled = !properties.TryGetProperty("enabled", out var enabledValue) || enabledValue.GetBoolean();
                bool levelEvents = properties.TryGetProperty("levelEvents", out var eventValue) && eventValue.GetBoolean();
                result.Add(engine =>
                {
                    var script = engine.AddLogicScript(id, target);
                    script.ThinkFunction = think;
                    // Spawn is deferred: initialize Enabled through init parameters to survive PostSpawn reset.
                    script.StartEnabled = enabled;
                    script.ReceiveLevelEvents = levelEvents;
                });
            }
            else if (name == "original_object")
            {
                ushort id = properties.GetProperty("id").GetByte();
                ushort subtype = properties.GetProperty("subid").GetByte();
                var position = JsonLevelLoader.Position(properties.GetProperty("origin"));
                result.Add(engine => engine.AddObjectEvent(id, subtype, position));
            }
            else if (name == "boss_door")
            {
                bool second = properties.GetProperty("secondDoor").GetBoolean();
                var position = JsonLevelLoader.Position(properties.GetProperty("origin"));
                result.Add(engine => engine.AddBossDoor(second ? (byte)0x80 : (byte)0, position));
            }
            else if (name == "trigger_change_dynamic_property")
            {
                var position = JsonLevelLoader.Position(properties.GetProperty("origin"));
                var prop = properties.GetProperty("prop").GetString() switch
                {
                    "objectTile" => Entities.Triggers.DynamicProperty.OBJECT_TILE,
                    "backgroundTile" => Entities.Triggers.DynamicProperty.BACKGROUND_TILE,
                    "palette" => Entities.Triggers.DynamicProperty.PALETTE,
                    _ => throw new InvalidDataException("Unknown dynamic level property.")
                };
                var orientation = Enum.Parse<Entities.Triggers.SplitterTriggerOrientation>(properties.GetProperty("orientation").GetString(), true);
                int forward = properties.GetProperty("forward").GetInt32(), backward = properties.GetProperty("backward").GetInt32();
                result.Add(engine => engine.AddChangeDynamicPropertyTrigger(position, prop, forward, backward, orientation));
            }
            else if (Factories.TryGetValue(name, out var factory))
            {
                var origin = JsonLevelLoader.Position(properties.GetProperty("origin"));
                ushort subid = properties.TryGetProperty("subid", out var value) ? value.GetUInt16() : (ushort)0;
                result.Add(engine => factory(engine, subid, origin));
            }
            else if (name == "trigger_checkpoint")
            {
                ushort point = properties.GetProperty("id").GetUInt16();
                if (!package.Entries.TryGetValue("checkpoints/checkpoints.json", out var checkpoints) || point >= checkpoints.GetArrayLength())
                    throw new InvalidDataException("Checkpoint trigger references a missing checkpoint.");
                var origin = JsonLevelLoader.Position(properties.GetProperty("origin"));
                result.Add(engine => engine.AddCheckpointTrigger(point, origin));
            }
            else if (name == "trigger_camera_lock")
            {
                var box = properties.TryGetProperty("boundingBox", out var value) ? value : properties.GetProperty("boudingBox");
                var bounds = JsonLevelLoader.Bounds(box);
                var extensions = properties.GetProperty("extensions").EnumerateArray().Select(JsonLevelLoader.Position).ToArray();
                result.Add(engine => engine.AddCameraLockTrigger(bounds, extensions));
            }
            else
            {
                throw new InvalidDataException($"Entity '{name}' is not supported by independent level packages.");
            }
        }
        return result;
    }
}
