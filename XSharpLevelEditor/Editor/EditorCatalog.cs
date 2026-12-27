using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Enemies.Common;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.LevelEditing;

namespace XSharp.Editor;

internal sealed record CatalogItem(string Name, string ClassName, string Group, EntityClassSchema? Schema, JsonObject Defaults)
{
    public string ToolboxLabel => ClassName == "prop_sprite" ? "prop_sprite (Aseprite animation, .xanim)" : Name;
    public EntityClassDefinition? Definition
    {
        get; init;
    }
    public EnemyDefinition? Art
    {
        get; init;
    }
    public override string ToString()
    {
        return Name;
    }
}

internal static class EditorCatalog
{
    // These fields are required by the runtime adapter even at their default.
    private static readonly JsonObject dynamicTriggerDefaults = new()
    {
        ["prop"] = "palette",
        ["orientation"] = "VERTICAL",
        ["forward"] = 0,
        ["backward"] = 0
    };

    internal static KeyValuePair<string, JsonNode?> RequiredDefault(string className, string name) =>
        className == "trigger_change_dynamic_property"
            ? dynamicTriggerDefaults.FirstOrDefault(p => p.Key.Equals(name, StringComparison.OrdinalIgnoreCase))
            : default;

    public static IReadOnlyList<CatalogItem> Load()
    {
        // Read metadata without constructing an actor or initializing engine/render/audio devices.
        string[] modules = ["XSharp.Enemies.X1", "XSharp.Enemies.X2", "XSharp.Enemies.X3", "XSharp.Objects.X1", "XSharp.Objects.X2", "XSharp.Bosses.X1"];
        var assemblies = modules.Select(Assembly.Load).Append(typeof(Entity).Assembly).ToArray();
        var schemas = EntitySchema.Classes(assemblies).ToDictionary(s => s.ClassName, StringComparer.Ordinal);
        var types = assemblies.SelectMany(a => a.GetTypes()).Where(t => !t.IsAbstract && typeof(Entity).IsAssignableFrom(t)).ToArray();
        string Normalize(string text) => text.Replace("_", "").ToLowerInvariant();
        var result = schemas.Values.Select(s => new CatalogItem(s.ClassName, s.ClassName, "Engine", s, new())).ToList();
        foreach (string name in EntitySchema.BuiltinClassNames.Distinct().Where(n => !schemas.ContainsKey(n)))
        {
            if (name == "original_object")
                continue;
            string shortName = name[(name.IndexOf('_') + 1)..];
            var type = types.FirstOrDefault(t => Normalize(t.Name) == Normalize(shortName) || Normalize(t.Name) == Normalize(name));
            string corrected = name switch
            {
                "enemy_kamminger" or "enemy_jamminger" => "Jamminger",
                "boss_spirk_mandrill" => "SparkMandrill",
                "func_bk_elevator" => "BoomerKuwangerElevator",
                "enemy_metall_c15" => "MetallC15",
                "sub_tank" => "SubTankItem",
                "trigger_checkpoint" => "CheckpointTriggerOnce",
                _ => ""
            };
            if (corrected.Length != 0)
                type = types.FirstOrDefault(t => t.Name == corrected) ?? type;
            var defaults = new JsonObject();
            if (name == "trigger_checkpoint")
                defaults["id"] = 0;
            if (name == "logic_script")
            {
                defaults["script"] = "";
                defaults["enabled"] = true;
            }
            if (name == "ambient_generic")
                defaults["sound"] = "";
            if (name == "boss_door")
                defaults["secondDoor"] = false;
            var schema = EntitySchema.Describe(name, type ?? typeof(Entity));
            if (name == "trigger_checkpoint")
            {
                // This package form already has a numeric id. Do not expose a second destination.
                schema = schema with { Properties = schema.Properties.Where(p => p.Name != "Checkpoint").ToArray() };
            }
            result.Add(new(name, name, name.StartsWith("enemy_") ? "Legacy enemies" : name.StartsWith("boss_") ? "Bosses" : "Engine", schema, defaults));
        }
        foreach (var assembly in assemblies.Where(a => a.GetName().Name!.StartsWith("XSharp.Enemies.")))
            foreach (var type in assembly.GetTypes())
            {
                if (type.GetProperty("Definitions", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) is not IEnumerable<EnemyDefinition> definitions)
                    continue;
                foreach (var d in definitions)
                    result.Add(Native(d.ActorType, d.Art.Game.ToUpperInvariant(), d.Art.EventId, 0) with
                    {
                        Art = d
                    });
            }
        var registry = new EnemyContentRegistry();
        IGameContentModule[] content = [new XSharp.Enemies.X1.X1EnemiesModule(), new XSharp.Enemies.X2.X2EnemiesModule { EnableAclanda = true }, new XSharp.Enemies.X3.X3EnemiesModule(), new XSharp.Objects.X1.X1ObjectsModule(), new XSharp.Objects.X2.X2ObjectsModule(), new XSharp.Bosses.X1.X1BossesModule()];
        foreach (var module in content)
            registry.RegisterModule(module);
        foreach (var placement in registry.RegisteredObjects)
        {
            if (!placement.Subtype.HasValue && result.Any(c => c.Definition?.Defaults["game"]?.ToString() == placement.Game.ToString() && c.Definition?.Defaults["id"]?.ToString() == placement.EventId.ToString()))
                continue;
            string label = (placement.Game, placement.EventId, placement.Subtype) switch
            {
                (OriginalGame.X1, 0x2F, 1) => "RideArmor",
                (OriginalGame.X1, 0x2B, _) => "MineCart",
                (OriginalGame.X1, 0x3D, _) => "BoomerKuwangerElevator",
                (OriginalGame.X1, 0x10, _) => "SineFaller",
                (OriginalGame.X2, 0x09, _) => "Scriver",
                (OriginalGame.X2, 0x5B, _) => "Aclanda",
                (OriginalGame.X2, 0x2F, 1) => "RabbitRideArmor",
                (OriginalGame.X2, 0x62, _) => "LiftPlatform",
                (OriginalGame.X1, 0x2D, _) => "BattonM501",
                (OriginalGame.X1, 0x68, _) => "MadPecker",
                (OriginalGame.X1, 0x63, _) => "Bosspider",
                _ => $"Object 0x{placement.EventId:X2}"
            };
            var actor = types.FirstOrDefault(t => t.Name == label);
            if (actor != null)
                result.Add(Native(actor, placement.Game.ToString(), placement.EventId, placement.Subtype ?? 0));
        }
        result.Add(Native(typeof(XSharp.Enemies.X1.GroundSineFaller), "X1", 0x10, 1));
        result.Add(Native(typeof(XSharp.Enemies.X1.BattonBone), "X1", 0x2D, 1));
        result.Add(Native(typeof(XSharp.Enemies.X3.HeadGunnerCustomer), "X3", 0x18, 0x80));
        result.Add(Native(typeof(XSharp.Enemies.X3.VictoroidCustomer), "X3", 0x1E, 1));
        // Legacy engine actors are not part of the optional rosters. Their source-derived
        // dispatch metadata makes imported native placements editable by the same public name.
        var legacy = JsonSerializer.Deserialize<LegacyPlacement[]>(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Assets/Entities/LegacyPlacements.json")), LevelProject.JsonOptions)!;
        foreach (var placement in legacy)
        {
            if (result.Any(c => c.Definition?.Defaults["game"]?.ToString() == placement.Game && LevelSettingsEditor.Number(c.Definition.Defaults["id"]) == placement.Id))
                continue;
            var actor = types.FirstOrDefault(t => t.Name == placement.Actor);
            if (actor == null)
                continue;
            var named = Native(actor, placement.Game, placement.Id, 0);
            var existing = result.FirstOrDefault(c => c.ClassName == named.ClassName) ?? result.FirstOrDefault(c => c.Schema?.Type == actor);
            if (existing != null)
            {
                named.Definition!.Name = existing.ClassName;
                named = named with
                {
                    Name = existing.ClassName,
                    ClassName = existing.ClassName
                };
            }
            result.Add(named);
        }
        foreach (var item in result)
        {
            // Attribute-discovered types also use the package loader's special keys.
            if (item.ClassName == "trigger_camera_lock")
            {
                item.Defaults["boundingBox"] = LevelSettingsEditor.Box(new(0, 0, 256, 224));
                item.Defaults["extensions"] = new JsonArray();
            }
            if (item.ClassName == "trigger_change_dynamic_property")
            {
                foreach (var (key, value) in dynamicTriggerDefaults)
                    item.Defaults[key] = value?.DeepClone();
            }
            if (item.ClassName == "logic_script")
                item.Defaults["script"] = "";
            if (item.ClassName == "ambient_generic")
            {
                item.Defaults["file"] = "";
                item.Defaults["channel"] = 3;
                item.Defaults["startSilent"] = true;
            }
        }
        string Category(CatalogItem item)
        {
            string game = item.Definition?.Defaults["game"]?.ToString() ?? item.Defaults["game"]?.ToString() ?? "";
            string ns = item.Schema?.Type.Namespace ?? "";
            if (item.ClassName == "vehicle_rabbit_ride_armor")
                return "X2/Objects";
            if (item.ClassName == "enemy_rideroid_g")
                return "X2/Enemies";
            if (game.Length != 0)
                return game + (ns.Contains("Boss") ? "/Bosses" : ns.Contains("Objects") ? "/Objects" : "/Enemies");
            if (item.ClassName.StartsWith("boss_"))
                return "X1/Bosses";
            if (item.ClassName.StartsWith("enemy_"))
                return item.ClassName == "enemy_scriver" ? "X2/Enemies" : "X1/Enemies";
            if (item.ClassName.StartsWith("trigger_") || ns.Contains("Triggers"))
                return "Engine/Triggers";
            if (item.ClassName.StartsWith("func_") || item.ClassName.StartsWith("prop_"))
                return "Engine/Objects";
            if (item.ClassName == "ambient_generic")
                return "Engine/Audio";
            if (ns.Contains("Items") || item.ClassName.EndsWith("recover"))
                return "Engine/Pickups";
            return "Engine/Logic";
        }
        // Named module entries supersede historical aliases with the same public classname.
        return result.GroupBy(c => c.ClassName).Select(g => g.FirstOrDefault(c => c.Definition != null) ?? g.First())
            .Select(item => item with { Group = Category(item) }).OrderBy(x => x.Group).ThenBy(x => x.Name).ToArray();
    }
    private sealed class LegacyPlacement
    {
        public string Game { get; set; } = "";
        public int Id
        {
            get; set;
        }
        public string Actor { get; set; } = "";
    }
    private static CatalogItem Native(Type actor, string game, int id, int subtype)
    {
        string prefix = actor.Namespace?.Contains("Boss") == true ? "boss_" : actor.Namespace?.Contains("Objects") == true
            ? actor.Name is "RideArmor" or "RabbitRideArmor" or "MineCart" ? "vehicle_" : "func_" : "enemy_";
        string name = prefix + System.Text.RegularExpressions.Regex.Replace(actor.Name, "([a-z0-9])([A-Z])", "$1_$2").ToLowerInvariant();
        if (actor.Name is "RabbitRideArmor" or "RideroidG")
        {
            bool vehicle = actor.Name == "RabbitRideArmor";
            var schema = EntitySchema.Describe(name, actor);
            if (!vehicle)
                schema = schema with { Properties = schema.Properties.Where(p => p.Name != "ArmorOnly").ToArray() };
            return new(name, name, game, schema, new())
            {
                Definition = new()
                {
                    Name = name,
                    RuntimeClass = name,
                    Defaults = new() { [vehicle ? "OffsetFromApproach" : "StartsMounted"] = false }
                }
            };
        }
        if (actor.Name is "Aclanda" or "GunVolt" or "Scriver")
        {
            if (actor.Name == "GunVolt") name = "enemy_gunvolt";
            var properties = actor.Name == "GunVolt" ? new JsonObject
            {
                ["KillOnOffscreen"] = (subtype & 128) == 0,
                ["SpawnOnlyOnDirection"] = (subtype & 128) != 0 ? "BOTH" : "RIGHT, BOTH_VERTICAL"
            } : new JsonObject { ["FacesRight"] = (subtype & 64) != 0 };
            if (actor.Name == "Scriver") properties["WaitForProximity"] = (subtype & 15) != 0;
            return new(name, name, game, EntitySchema.Describe(name, actor), new())
            {
                Definition = new()
                {
                    Name = name,
                    RuntimeClass = name,
                    Defaults = properties
                }
            };
        }
        return new(name, name, game, EntitySchema.Describe(name, actor), new())
        {
            Definition = new()
            {
                Name = name,
                RuntimeClass = "original_object",
                Defaults = new()
                {
                    ["game"] = game,
                    ["id"] = id,
                    ["subid"] = subtype
                },
                KeyValues = EditorNativeKeyValues.For(actor)
            }
        };
    }
    internal static CatalogItem? Resolve(ProjectEntity entity, LevelProject project, IReadOnlyList<CatalogItem> catalog)
    {
        if (entity.ClassName != "original_object")
        {
            var item = catalog.FirstOrDefault(c => c.ClassName == entity.ClassName);
            if (item != null) return item;
            // Imported aliases retain their authored class name. The runtime
            // class supplies the schema for selectors, inputs and forwarded events.
            string? runtime = project.EntityClasses.FirstOrDefault(c => c.Name == entity.ClassName)?.RuntimeClass;
            return runtime is null or "original_object" ? null : catalog.FirstOrDefault(c => c.ClassName == runtime);
        }
        string game = entity.Properties["game"]?.ToString() ?? project.Metadata["game"]?.ToString() ?? "X1";
        string? id = entity.Properties["id"]?.ToString();
        int subtype = (int) LevelSettingsEditor.Number(entity.Properties["subid"]);
        if (game.Equals("X2", StringComparison.OrdinalIgnoreCase) && id == "47")
            return subtype switch
            {
                1 => catalog.FirstOrDefault(c => c.ClassName == "vehicle_rabbit_ride_armor"),
                0 or 0x80 => catalog.FirstOrDefault(c => c.ClassName == "enemy_rideroid_g"),
                _ => null
            };
        if (game.Equals("X1", StringComparison.OrdinalIgnoreCase) && id == "41")
            return catalog.FirstOrDefault(c => c.ClassName == "enemy_gunvolt");
        if (game.Equals("X2", StringComparison.OrdinalIgnoreCase) && id == "91" && (subtype & 15) == 0)
            return catalog.FirstOrDefault(c => c.ClassName == "enemy_aclanda");
        if (game.Equals("X2", StringComparison.OrdinalIgnoreCase) && id == "9")
            return catalog.FirstOrDefault(c => c.ClassName == "enemy_scriver");
        string? variant = (game.ToUpperInvariant(), id, subtype) switch
        {
            ("X1", "16", > 0) => "enemy_ground_sine_faller",
            ("X1", "45", > 0) => "enemy_batton_bone",
            ("X3", "24", _) when (subtype & 128) != 0 => "enemy_head_gunner_customer",
            ("X3", "30", 1) => "enemy_victoroid_customer",
            _ => null
        };
        if (variant != null)
            return catalog.First(c => c.ClassName == variant);
        if (game.Equals("X1", StringComparison.OrdinalIgnoreCase) && id == "104")
            id = "30"; // Original Mad Pecker alias event.
        var candidates = catalog.Where(c => c.Definition?.Defaults["id"]?.ToString() == id && string.Equals(c.Definition.Defaults["game"]?.ToString(), game, StringComparison.OrdinalIgnoreCase));
        return candidates.FirstOrDefault(c => LevelSettingsEditor.Number(c.Definition!.Defaults["subid"]) == subtype)
            ?? candidates.FirstOrDefault(c => LevelSettingsEditor.Number(c.Definition!.Defaults["subid"]) == 0);
    }
    internal static void ResolveImportedClasses(LevelProject project, IReadOnlyList<CatalogItem> catalog)
    {
        // Earlier editor saves used one Rideroid G adapter for all three
        // placements. Expand that definition before splitting its instances.
        var legacyPilot = project.EntityClasses.FirstOrDefault(c => c.Name == "enemy_rideroid_g" &&
            c.RuntimeClass == "original_object" && c.Defaults["id"]?.ToString() == "47" &&
            string.Equals(c.Defaults["game"]?.ToString(), "X2", StringComparison.OrdinalIgnoreCase));
        if (legacyPilot != null)
        {
            foreach (var entity in project.Entities.Where(e => e.ClassName == legacyPilot.Name))
            {
                entity.Properties = EntityClassKeyValues.RuntimeProperties(entity, legacyPilot);
                entity.RuntimeProperties = new();
                entity.ClassName = "original_object";
            }
            project.EntityClasses.Remove(legacyPilot);
        }
        foreach (var entity in project.Entities.Where(e => e.ClassName == "original_object"))
        {
            var properties = entity.Properties;
            string game = properties["game"]?.ToString() ?? project.Metadata["game"]?.ToString() ?? "X1";
            if (game.Equals("X3", StringComparison.OrdinalIgnoreCase) && properties["id"]?.ToString() == "38" &&
                properties["subid"] != null && Engine.Parity.X3VerticalLiftControl.IsPlacement((int)LevelSettingsEditor.Number(properties["subid"])))
            {
                int route = (int)LevelSettingsEditor.Number(properties["subid"]) & 0x7F;
                entity.ClassName = "func_vertical_lift";
                properties["Travel"] = Engine.Parity.X3VerticalLiftControl.Travel(route);
                properties["Narrow"] = LevelSettingsEditor.Number(project.Metadata["stageId"]) == 1;
                properties["RequiresProgress"] = route == 4;
                properties["SpawnOnNear"] = true;
                properties["Respawnable"] = true;
                foreach (string key in new[] { "game", "id", "subid" }) properties.Remove(key);
                continue;
            }
            var item = Resolve(entity, project, catalog);
            if (item?.Definition == null)
                continue;
            entity.ClassName = item.ClassName;
            if (item.ClassName is "vehicle_rabbit_ride_armor" or "enemy_rideroid_g")
            {
                if (item.ClassName == "vehicle_rabbit_ride_armor")
                    properties["OffsetFromApproach"] ??= true;
                else
                    properties["StartsMounted"] ??= LevelSettingsEditor.Number(properties["subid"]) == 0x80;
                foreach (string key in new[] { "game", "id", "subid" })
                    properties.Remove(key);
                if (project.EntityClasses.All(c => c.Name != item.ClassName))
                    project.EntityClasses.Add(LevelProject.Clone(item.Definition));
                continue;
            }
            if (item.ClassName is "enemy_gunvolt" or "enemy_aclanda" or "enemy_scriver")
            {
                int subtype = (int) LevelSettingsEditor.Number(entity.Properties["subid"]);
                if (item.ClassName == "enemy_gunvolt")
                {
                    entity.Properties["KillOnOffscreen"] = (subtype & 128) == 0;
                    entity.Properties["SpawnOnlyOnDirection"] = (subtype & 128) != 0 ? "BOTH" : "RIGHT, BOTH_VERTICAL";
                }
                else
                    entity.Properties["FacesRight"] = (subtype & 64) != 0;
                if (item.ClassName == "enemy_scriver")
                {
                    entity.Properties["WaitForProximity"] = (subtype & 15) != 0;
                    // Retain noncanonical source flags on legacy projects for round trips.
                    if ((subtype & ~0x41) != 0)
                        entity.RuntimeProperties["subid"] = subtype;
                }
                foreach (string key in new[] { "game", "id", "subid" })
                    entity.Properties.Remove(key);
                if (project.EntityClasses.All(c => c.Name != item.ClassName))
                    project.EntityClasses.Add(LevelProject.Clone(item.Definition));
                continue;
            }
            foreach (string key in new[] { "game", "id", "subid" })
                if (entity.Properties.TryGetPropertyValue(key, out var value))
                {
                    entity.RuntimeProperties[key] = value?.DeepClone();
                    entity.Properties.Remove(key);
                }
            if (project.EntityClasses.All(c => c.Name != item.ClassName))
                project.EntityClasses.Add(LevelProject.Clone(item.Definition));
        }
    }
}
