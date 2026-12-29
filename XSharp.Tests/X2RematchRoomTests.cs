using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class X2PadExportProbe : MMXCore
    {
        internal void Read(ushort stage, byte family, byte id, byte subtype)
        {
            byte[] payload = new byte[0x40000];
            "MEGAMAN X2"u8.CopyTo(payload.AsSpan(0x7FC0));
            payload[0x7FDC] = payload[0x7FDD] = 0xFF;
            Assert.True(LoadNewRom(new MemoryStream(payload)));
            Assert.Equal(2, CheckROM());
            SetLevel(stage, 0);
            eventTable[0].Add(new() { type = family, eventId = id, eventSubId = subtype });
            LoadCheckpoints();
        }
    }

    [Theory]
    [InlineData(12, 1, 0x40, 1, 2)]
    [InlineData(12, 1, 0x40, 4, 5)]
    [InlineData(12, 1, 0x40, 9, 10)]
    [InlineData(12, 1, 0x40, 0, 1)]
    [InlineData(12, 1, 0x40, 10, 1)]
    [InlineData(12, 1, 0x40, 0x89, 1)]
    [InlineData(12, 3, 0x40, 9, 1)]
    [InlineData(12, 1, 0x41, 9, 1)]
    [InlineData(11, 1, 0x40, 9, 1)]
    public void X2RematchRoomExportsOnlyTheReachablePadSelectors(
        ushort stage, byte family, byte id, byte subtype, int count)
    {
        using var probe = new X2PadExportProbe();
        probe.Read(stage, family, id, subtype);
        Assert.Equal(count, probe.CheckpointCount);
    }

    private sealed class RematchSourceFact : FactAttribute
    {
        public RematchSourceFact()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 and build with the supported X2 source.";
        }
    }

    [RematchSourceFact]
    public void X2RematchRoomRecoversAllNineOmittedPointsAndTheSecondPalette()
    {
        var level = PalettePackage("X2", 12);
        var loader = new JsonLevelLoader(level);
        Assert.Equal(10, loader.CheckpointCount);
        Assert.Equal(9, level.AvailableResourceStates.Count());
        loader.ValidateCheckpoint(9);
        Assert.Throws<ArgumentOutOfRangeException>(() => loader.ValidateCheckpoint(10));
        var first = PackageColors(level, level.DefaultResources);
        const string original = "8c2a528d8a678c203a3e025f6e2a668e984fb9eabf001eb32a24257a36a93dea";
        const string moth = "1e5aa00e5616b92e63db53781840a4c1ac98c9fbbf47208ac2534c36596db543";
        for (ushort i = 0; i < 10; i++)
        {
            var expected = new LevelResourceState(i < 2 ? 0 : i, 0, i == 2 ? 1 : 0);
            Assert.Equal(expected, loader.ResourcesFor(i));
            Assert.Equal(new XSharp.Graphics.Color(8, 0, 0), JsonLevelLoader.ReadNativeBackdrop(level.ForResources(expected)));
            var colors = PackageColors(level, expected);
            Assert.Equal(i == 2 ? moth : original, MapDigest(colors));
            Assert.Equal(first[..49], colors[..49]);
            Assert.Equal(first[64..], colors[64..]);
            Assert.Equal(level.Entries["tilemaps/BackgroundTilemap.json"].GetRawText(),
                level.ForResources(expected).Entries["tilemaps/BackgroundTilemap.json"].GetRawText());
        }
        var restart = new JsonLevelLoader(level.ForResources(loader.ResourcesFor(2)), level);
        Assert.Equal(10, restart.CheckpointCount);
        Assert.Equal(new XSharp.Graphics.Color(8, 0, 0), restart.NativeBackdrop);
        PrepareEventSpawning();
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        actions[typeof(Checkpoint).AssemblyQualifiedName!] = new(typeof(Checkpoint)) { Called = true };
        restart.ApplyCheckpoints(engine);
        foreach (var entry in engine.Checkpoints)
        {
            engine.spawnedEntities.Remove(entry.Target);
            FinishSpawn(entry.Target);
        }

        // $00:9D6E selects the four setup bytes. The camera, background and
        // player use separate words from the same record at $06:ABC8.
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        for (int index = 0; index < 10; index++)
        {
            var point = engine.Checkpoints[index].Target;
            int at = image.Length % 32768 + 6 * 32768 + 0x2BC8 + index * 31;
            ushort Word(int offset) => BitConverter.ToUInt16(image, at + offset);
            Assert.Equal(index, point.Point);
            Assert.Equal(new Vector(Word(4), Word(6)), point.CharacterPos);
            Assert.Equal(new Vector(Word(8), Word(10)), point.CameraPos);
            Assert.Equal(new Vector(Word(12), Word(14)), point.BackgroundPos);
            Assert.Equal(new Box(Word(16), Word(20), Word(18) - Word(16) + 256, Word(22) - Word(20) + 224),
                point.Hitbox);
            Assert.Equal(new Vector((short)Word(24), (short)Word(26)), point.ForceBackground);
            Assert.Equal((uint)image[at + 28], point.Scroll);
            Assert.Equal(image[at + 29], point.TeleportCollisionDelay);
        }
        Assert.Equal(1, level.Entries["checkpoints/checkpoints.json"].GetArrayLength());
        Assert.Equal(original, MapDigest(PackageColors(level, level.DefaultResources)));
    }

    [Theory]
    [InlineData("foreign")]
    [InlineData("disabled")]
    [InlineData("other-level")]
    [InlineData("missing-marker")]
    [InlineData("explicit")]
    public void X2RematchRoomDoesNotReplaceUnrelatedOrEditedPackages(string edit)
    {
        var root = PalettePackage("X2", 12);
        var records = LevelPackageTests.Fixture();
        foreach (var key in new[] { "level.json", "checkpoints/checkpoints.json", "events/native.json", "resources/index.json" })
            records[key] = JsonNode.Parse(root.Entries[key].GetRawText())!;
        switch (edit)
        {
            case "foreign": records["level.json"]["sourceSha1"] = new string('0', 40); break;
            case "disabled": records["level.json"]["nativeControllers"] = false; break;
            case "other-level": records["level.json"]["id"] = "X2/custom"; break;
            case "missing-marker": records["events/native.json"][3]!["id"] = 0x41; break;
            case "explicit":
                var points = records["checkpoints/checkpoints.json"].AsArray();
                var authored = points[0]!.DeepClone();
                authored["id"] = 1;
                authored["spawn"]!["x"] = "100";
                points.Add(authored);
                break;
        }
        using var archive = LevelPackageTests.Archive(records);
        var level = LevelPackage.Read(archive);
        Assert.Equal(edit == "explicit" ? 2 : 1, new JsonLevelLoader(level).CheckpointCount);
        Assert.Single(level.AvailableResourceStates);
    }
}
