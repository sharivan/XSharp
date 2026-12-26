using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // $00:DE3A scans a newly exposed strip. The first three rows occupy
    // (384,1152). Hold the other axis fixed so it cannot cause admission.
    [Theory]
    [InlineData(126, 1024, 127, 1024, false)]
    [InlineData(127, 896, 128, 896, false)]
    [InlineData(127, 897, 128, 897, true)]
    [InlineData(127, 1184, 128, 1184, true)]
    [InlineData(127, 1185, 128, 1185, false)]
    [InlineData(416, 1024, 415, 1024, true)]
    [InlineData(417, 1024, 416, 1024, false)]
    [InlineData(385, 1024, 384, 1024, false)]
    [InlineData(256, 879, 256, 880, false)]
    [InlineData(256, 880, 256, 881, true)]
    [InlineData(256, 911, 256, 912, true)]
    [InlineData(256, 912, 256, 913, false)]
    [InlineData(256, 1153, 256, 1152, false)]
    [InlineData(256, 1154, 256, 1153, true)]
    [InlineData(256, 1185, 256, 1184, true)]
    [InlineData(256, 1186, 256, 1185, false)]
    public void X3HornetCheckpointScansOnlyExposedEntranceRows(int oldX, int oldY, int x, int y, bool admitted)
    {
        using var zip = OpenCameraPackage("01");
        var rows = ReadHornetEntry(zip, "events/native.json").EnumerateArray().Take(4);
        var scan = new CameraEventScanner();
        scan.Reset((ushort)oldX, (ushort)oldY);
        var matches = CameraEventScanner.InScanOrder(scan.Step((ushort)x, (ushort)y), rows,
            row => (row.GetProperty("x").GetUInt16(), row.GetProperty("y").GetUInt16()));
        // Include the fourth (camera lock) record in the same column.
        Assert.Equal(admitted ? new[] { 0x0333, 0x0433, 0x0533, 0 } : Array.Empty<int>(),
            matches.Select(row => row.GetProperty("subtype").GetInt32() << 8 | row.GetProperty("id").GetInt32()));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3HornetCheckpointGatesAllThreeAdmittedProgramsByPlayer(bool limited)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = limited;
        foreach (var type in new[] { typeof(PaletteAnimation), typeof(X3CameraBoundsController) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        using var zip = OpenCameraPackage("01");
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        fixture["events/native.json"] = JsonSerializer.SerializeToNode(ReadHornetEntry(zip, "events/native.json"));
        foreach (var row in ReadHornetEntry(zip, "entities/entities.json").EnumerateArray())
        {
            if (row.GetProperty("ClassName").GetString() != "env_palette_animation") continue;
            var properties = row.GetProperty("Properties");
            if (JsonLevelLoader.Position(properties.GetProperty("origin")) != new Vector(384, 1152)) continue;
            string path = properties.GetProperty("Program").GetString()!;
            fixture[path] = JsonSerializer.SerializeToNode(ReadHornetEntry(zip, path));
            fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(row));
        }
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
        var player = Target();
        using var colors = new AnimationPalette("hornet");
        engine.ForegroundPalette = engine.BackgroundPalette = colors;
        var programs = engine.Entities.OfType<PaletteAnimation>().OrderBy(p => p.Program).ToArray();
        Assert.Equal(3, programs.Length);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(255, 1152, false); // left 127, top 1024
        scanner.OnCameraUpdated();
        Assert.All(programs, p => Assert.False(p.Spawning));
        engine.Camera.SetOrigin(256, 1152, false);
        scanner.OnCameraUpdated();
        for (int i = 0; i < programs.Length; i++)
        {
            Assert.True(programs[i].Spawning && programs[i].DeferCameraAdmission);
            if (limited) Assert.Equal(0x1818 + 32 * i, (int)programs[i].CameraEventSlotAddress);
            FinishSpawn(programs[i]);
        }

        // $02:FE77 initializes the slots and returns before the first write.
        Visit(384, 1024, 0, 0);
        engine.Camera.SetOrigin(3228, 1928, false);
        scanner.OnCameraUpdated();
        Assert.Equal(new Vector(3100, 1800), engine.Camera.LeftTop);
        Visit(255, 256, 0, 0);
        Visit(256, 255, 0, 0);
        Visit(2943, 1534, 0, 0);
        Visit(256, 1535, 0, 0);

        // Seed logical HP without invoking the player's death sequence.
        typeof(Sprite).GetMethod("InitializeHealth", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(player, [(FixedSingle)0]);
        Assert.True(player.Alive);
        Visit(384, 1024, 0, 0);
        Assert.All(colors.Pixels, color => Assert.Equal(default, color));
        player.Health = 1;

        // $02:FEEF checks both axes on every visit. Freeze one tick before
        // the second write, then re-enter without moving the camera back.
        Visit(256, 256, 0, 16);
        Assert.True(programs[0].MatchesClock(0, 16, 0x38, 4));
        Assert.True(programs[1].MatchesClock(0, 16, 0x82, 15));
        Assert.True(programs[2].MatchesClock(0, 16, 0xD8, 4));
        Assert.Equal(23, colors.Pixels.Count(color => color.ToBgra() != 0));
        int[] destinations = [28, 65, 108];
        var first = destinations.Select(colors.GetColor).ToArray();
        Assert.All(first, color => Assert.NotEqual(default, color));
        for (int remaining = 15; remaining > 0; remaining--)
            Visit(2942, 1534, 0, remaining);
        Visit(2943, 1439, 0, 1);
        Visit(2943, 1439, 0, 1);
        Assert.Equal(first, destinations.Select(colors.GetColor));
        Visit(2942, 1439, 1, 16);
        for (int i = 0; i < first.Length; i++)
            Assert.NotEqual(first[i], colors.GetColor(destinations[i]));

        void Visit(int x, int y, int frame, int remaining)
        {
            player.Origin = (x, y);
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            foreach (var program in programs)
            {
                program.PreThink();
                program.DoFrame();
                program.PostThink();
                Assert.Equal((frame, remaining), (program.AnimationFrame, program.Remaining));
                Assert.True(program.Alive && !program.MarkedToRemove);
            }
        }
    }

    [Fact]
    public void X3HornetCheckpointSettlesTheSecondCameraInEightVisits()
    {
        using var zip = OpenCameraPackage("01");
        var checkpoint = ReadHornetEntry(zip, "checkpoints/checkpoints.json")[1];
        Vector Read(string field) => JsonLevelLoader.Position(checkpoint.GetProperty(field));
        Assert.Equal(new Vector(2880, 1280), Read("spawn"));
        var camera = Read("camera");
        var offset = Read("forceBackground");
        var background = Read("background");
        Assert.Equal(new Vector(2816, 1280), camera);
        Assert.Equal(new Vector(-512, -32), offset);
        Assert.Equal(new Vector(1024, 512), background);
        for (int i = 1; i <= 9; i++)
        {
            background = BackgroundFollow.Advance(background, camera, offset, BackgroundFollowMode.Half);
            Assert.Equal(new Vector(1024 - 16 * System.Math.Min(i, 8), 512 + 16 * System.Math.Min(i, 6)), background);
        }
    }
}
