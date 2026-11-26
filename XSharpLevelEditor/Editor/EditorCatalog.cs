using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine.Entities;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Enemies.Common;
using XSharp.LevelEditing;

namespace XSharp.Editor;

internal sealed record CatalogItem(string Name, string ClassName, string Group, EntityClassSchema? Schema, JsonObject Defaults)
{ public override string ToString() => Name; }

internal static class EditorCatalog
{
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
            string shortName = name[(name.IndexOf('_') + 1)..]; var type = types.FirstOrDefault(t => Normalize(t.Name) == Normalize(shortName));
            var defaults = new JsonObject();
            if (name == "original_object") { defaults["id"] = 1; defaults["subid"] = 0; }
            if (name == "trigger_checkpoint") defaults["id"] = 0;
            if (name == "trigger_camera_lock") { defaults["boundingBox"] = new JsonObject { ["origin"] = ProjectTemplate.Position(0, 0), ["mins"] = ProjectTemplate.Position(0, 0), ["maxs"] = ProjectTemplate.Position(256, 224) }; defaults["extensions"] = new JsonArray(); }
            if (name == "trigger_change_dynamic_property") { defaults["prop"] = "palette"; defaults["orientation"] = "VERTICAL"; defaults["forward"] = 0; defaults["backward"] = 0; }
            if (name == "logic_script") { defaults["script"] = ""; defaults["enabled"] = true; }
            if (name == "ambient_generic") defaults["sound"] = "";
            if (name == "boss_door") defaults["secondDoor"] = false;
            result.Add(new(name, name, name.StartsWith("enemy_") ? "Legacy enemies" : name.StartsWith("boss_") ? "Bosses" : "Engine", EntitySchema.Describe(name, type ?? typeof(Entity)), defaults));
        }
        foreach (var assembly in assemblies.Where(a => a.GetName().Name!.StartsWith("XSharp.Enemies.")))
            foreach (var type in assembly.GetTypes())
            {
                if (type.GetProperty("Definitions", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) is not IEnumerable<EnemyDefinition> definitions) continue;
                foreach (var d in definitions)
                    result.Add(new($"{d.Art.Game}: {d.ActorType.Name} [0x{d.Art.EventId:X2}]", "original_object", d.Art.Game,
                        EntitySchema.Describe("original_object", d.ActorType), new JsonObject { ["id"] = d.Art.EventId, ["subid"] = 0, ["game"] = d.Art.Game }));
            }
        var registry = new EnemyContentRegistry();
        IGameContentModule[] content = [new XSharp.Enemies.X1.X1EnemiesModule(), new XSharp.Enemies.X2.X2EnemiesModule { EnableAclanda = true }, new XSharp.Enemies.X3.X3EnemiesModule(), new XSharp.Objects.X1.X1ObjectsModule(), new XSharp.Objects.X2.X2ObjectsModule(), new XSharp.Bosses.X1.X1BossesModule()];
        foreach (var module in content) registry.RegisterModule(module);
        foreach (var placement in registry.RegisteredObjects)
        {
            if (!placement.Subtype.HasValue && result.Any(c => c.Defaults["game"]?.ToString() == placement.Game.ToString() && c.Defaults["id"]?.ToString() == placement.EventId.ToString())) continue;
            string label = (placement.Game, placement.EventId, placement.Subtype) switch
            {
                (OriginalGame.X1, 0x2F, 1) => "RideArmor", (OriginalGame.X1, 0x2B, _) => "MineCart", (OriginalGame.X1, 0x3D, _) => "BoomerKuwangerElevator",
                (OriginalGame.X1, 0x10, _) => "SineFaller", (OriginalGame.X2, 0x09, _) => "Scriver", (OriginalGame.X2, 0x5B, _) => "Aclanda", (OriginalGame.X2, 0x62, _) => "LiftPlatform",
                _ => $"Object 0x{placement.EventId:X2}"
            };
            var actor = types.FirstOrDefault(t => t.Name == label);
            result.Add(new($"{placement.Game}: {label} [0x{placement.EventId:X2}]", "original_object", placement.Game.ToString(), EntitySchema.Describe("original_object", actor ?? typeof(Entity)),
                new JsonObject { ["id"] = placement.EventId, ["subid"] = placement.Subtype ?? 0, ["game"] = placement.Game.ToString() }));
        }
        foreach (var item in result)
        {
            if (item.ClassName == "logic_script") item.Defaults["script"] = "";
            if (item.ClassName == "ambient_generic") { item.Defaults["file"] = ""; item.Defaults["channel"] = 3; item.Defaults["startSilent"] = true; }
        }
        string Category(CatalogItem item)
        {
            string game = item.Defaults["game"]?.ToString() ?? "";
            string ns = item.Schema?.Type.Namespace ?? "";
            if (game.Length != 0) return game + (ns.Contains("Boss") ? "/Bosses" : ns.Contains("Objects") ? "/Objects" : "/Enemies");
            if (item.ClassName.StartsWith("boss_")) return "X1/Bosses";
            if (item.ClassName.StartsWith("enemy_")) return item.ClassName == "enemy_scriver" ? "X2/Enemies" : "X1/Enemies";
            if (item.ClassName.StartsWith("trigger_") || ns.Contains("Triggers")) return "Engine/Triggers";
            if (item.ClassName.StartsWith("func_") || item.ClassName.StartsWith("prop_")) return "Engine/Objects";
            if (item.ClassName == "ambient_generic") return "Engine/Audio";
            if (ns.Contains("Items") || item.ClassName.EndsWith("recover")) return "Engine/Pickups";
            return "Engine/Logic";
        }
        return result.Select(item => item with { Group = Category(item) }).OrderBy(x => x.Group).ThenBy(x => x.Name).ToArray();
    }
}
