using System.Buffers.Binary;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.GunVolt;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static LevelPackage SavedGunVoltRows(int stage, Action<JsonArray>? edit = null) =>
        X1EnemyRows(stage, row => row.GetProperty("ClassName").GetString() == "enemy_gunvolt", edit);

    [Theory]
    [InlineData(0, 3)]
    [InlineData(5, 2)]
    [InlineData(6, 7)]
    [InlineData(9, 2)]
    public void X1SavedGunVoltMatchesEveryPackagedOneShotWithoutExplicitLifecycleFlags(int stage, int count)
    {
        var level = SavedGunVoltRows(stage);
        var rows = level.Entries["events/native.json"].EnumerateArray().Where(row =>
            row.GetProperty("type").GetInt32() == 3 && row.GetProperty("id").GetInt32() == 0x29).ToArray();
        Assert.Equal(count, rows.Length);
        var table = X1EventTable(level);
        foreach (var row in rows)
            table[514 + 5 * row.GetProperty("index").GetInt32()] = 1;

        var spent = X1PlacementState.ConsumedEnemies(level, new byte[8192], table);
        Assert.Equal(count, spent.Count);
        foreach (var row in rows)
        {
            var position = new Vector(row.GetProperty("x").GetInt32(), row.GetProperty("y").GetInt32());
            Assert.Equal(new X1PlacementState.Placement(0x29, "enemy_gunvolt"), spent[position]);
        }
    }

    [Theory]
    [InlineData("available")]
    [InlineData("owned")]
    [InlineData("duplicate")]
    [InlineData("repeatable")]
    [InlineData("no-column")]
    [InlineData("unplaced")]
    [InlineData("changed-side")]
    [InlineData("changed-retirement")]
    [InlineData("missing-side")]
    [InlineData("wrong-id")]
    public void X1SavedGunVoltPreservesAvailableAmbiguousAndEditedMarkers(string variant)
    {
        var level = SavedGunVoltRows(0, rows =>
        {
            var props = rows[0]!["Properties"]!;
            switch (variant)
            {
                case "duplicate": rows.Add(rows[0]!.DeepClone()); break;
                case "repeatable": props["Respawnable"] = true; break;
                case "no-column": props["SpawnOnCameraColumn"] = false; break;
                case "unplaced": props["SpawnOnNear"] = false; break;
                case "changed-side": props["SpawnOnlyOnDirection"] = "BOTH"; break;
                case "changed-retirement": props["KillOnOffscreen"] = false; break;
                case "missing-side": props.AsObject().Remove("SpawnOnlyOnDirection"); break;
                case "wrong-id":
                    // The Intro's first Bee Blader is also a one-shot marker.
                    props["origin"]!["x"] = "2804";
                    props["origin"]!["y"] = "320";
                    break;
            }
        });
        var table = X1EventTable(level);
        int offset = 514 + 5 * (variant == "wrong-id" ? 40 : 8);
        if (variant != "available") table[offset] = 1;
        var ram = new byte[8192];
        if (variant == "owned")
        {
            ram[0xE68] = 1;
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0xE68 + 12), (ushort)(0xF800 + offset));
        }
        Assert.Empty(X1PlacementState.ConsumedEnemies(level, ram, table));
    }

    // An authored replacement can retain the original class label and position.
    public sealed class SavedGunVoltReplacement : GunVolt { }

    [Theory]
    [InlineData("consumed")]
    [InlineData("available")]
    [InlineData("renamed")]
    [InlineData("repeatable")]
    [InlineData("duplicate")]
    [InlineData("replacement")]
    public void X1SavedGunVoltRetiresOnlyTheUniqueBuiltInActorBeforeCameraReentry(string variant)
    {
        var level = SavedGunVoltRows(0);
        var table = X1EventTable(level);
        if (variant != "available") table[514 + 8 * 5] = 1;
        var start = Assert.IsType<BizHawkStart>(DemoMovieTests.SavedMovie(0, "|..|............|", x1EventTable: table).BizHawk);
        Assert.True(start.PlayerInitialized);
        Assert.Equal(table, start.X1EventTable.ToArray());

        PrepareEventSpawning();
        PrepareGunVoltPlacement();
        engine.UseOriginalObjectSlots = true;
        Set("customLevel", new JsonLevelLoader(level));
        Target().Origin = (700, 354);
        foreach (var apply in LevelEntityLoader.Prepare(level)) apply(engine);
        var actor = Assert.Single(engine.Entities.OfType<GunVolt>(), e => e.Origin == new Vector(720, 354));
        Assert.True(actor.SpawnOnNear && actor.SpawnOnCameraColumn && !actor.Respawnable);
        if (variant == "renamed") actor.MapClassName = "custom_actor";
        if (variant == "repeatable") actor.Respawnable = true;
        SavedGunVoltReplacement? replacement = null;
        if (variant is "replacement" or "duplicate")
        {
            var type = typeof(SavedGunVoltReplacement);
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
            replacement = engine.Entities.Create<SavedGunVoltReplacement>(new { actor.Origin }).Target;
            replacement.MapClassName = "enemy_gunvolt";
            replacement.Place(false);
            if (variant == "replacement") actor.Unplace();
        }

        engine.RestoreX1EnemyPlacements(start);
        bool eligible = variant is not ("consumed" or "replacement");
        Assert.Equal(eligible, actor.SpawnOnNear);
        Assert.All(engine.Entities.OfType<GunVolt>().Where(e => e != actor), e => Assert.True(e.SpawnOnNear));

        // Cross into column 704 from the admitted side with the player left of 720.
        engine.Camera.SetOrigin(575, 354, false);
        engine.RestartImportedCameraEvents([]);
        Assert.False(actor.Spawning);
        engine.Camera.SetOrigin(576, 354, false);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.Equal(eligible, actor.Spawning);
        if (replacement != null) Assert.True(replacement.Spawning);
    }
}
