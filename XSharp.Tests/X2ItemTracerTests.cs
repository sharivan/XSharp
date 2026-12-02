using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Exporter;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ItemTracerTests
{
    private static string Root => Path.Combine(AppContext.BaseDirectory, "Fixtures", "ItemTracer");
    private static Vector Position(int x, int y)
    {
        return new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    }

    [Fact]
    public void OriginalScannerMatchesEveryRecordedMotionClockTargetAndVisibilityUpdate()
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "manifest.json")));
        var bytes = File.ReadAllBytes(Path.Combine(Root, "item-tracer.csv"));
        Assert.Equal(receipt.RootElement.GetProperty("traceSha256").GetString(), Convert.ToHexString(SHA256.HashData(bytes)));
        var control = new X2ItemTracerControl();
        int compared = 0, homing = 0, beeps = 0;
        foreach (string line in File.ReadLines(Path.Combine(Root, "item-tracer.csv")).Skip(1))
        {
            var fields = line.Split(',');
            foreach (string actor in fields[14].Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                byte[] raw = Convert.FromHexString(actor.Split(':')[1]);
                if (raw[10] != 2)
                    continue;
                int U(int at) => raw[at] | raw[at + 1] << 8;
                int Signed(int at) => unchecked((short) U(at));
                int Point(int at) => (raw[at] | raw[at + 1] << 8 | raw[at + 2] << 16);
                if (compared == 0)
                    control.Initialize(Position(int.Parse(fields[10], CultureInfo.InvariantCulture), int.Parse(fields[11], CultureInfo.InvariantCulture)), true);
                else
                    control.Step((32, 808), int.Parse(fields[12]), int.Parse(fields[13]));
                var state = control.Snapshot;
                Assert.True(control.Alive);
                Assert.Equal(raw[1], state.Routine);
                Assert.Equal(raw[2], state.Phase);
                Assert.Equal(raw[59], state.Timer);
                Assert.Equal(Position(Point(4), Point(7)), control.Origin);
                Assert.Equal(Position(Signed(26), -Signed(28)), control.Velocity);
                Assert.Equal(raw[15], control.Flags);
                Assert.Equal(raw[23] & 127, control.Image);
                Assert.Equal(U(20), state.Script);
                Assert.Equal(raw[19], state.Remaining);
                Assert.Equal((raw[14] & 1) != 0 && (raw[16] & 64) == 0, control.Visible);
                if (state.Phase >= 2)
                    Assert.Equal(new Vector(U(55), U(57)), state.Target);
                if (state.Phase == 2)
                    homing++;
                if (control.SoundRequested.HasValue)
                    beeps++;
                var resumed = new X2ItemTracerControl();
                resumed.Restore(state);
                control = resumed;
                compared++;
            }
        }
        Assert.Equal(302, compared);
        Assert.Equal(60, homing);
        Assert.Equal(7, beeps);
        control.Step(null, 0, 784);
        Assert.False(control.Alive);
    }

    [Fact]
    public void MissingTargetsKeepScanningAndChosenTargetPositionDoesNotFollowTheEntity()
    {
        var control = new X2ItemTracerControl();
        control.Initialize((128, 128), false);
        for (int i = 0; i < 62; i++)
            control.Step(null, -128, 0);
        Assert.Equal((byte) 0, control.Snapshot.Phase);
        Assert.Equal(0, control.Snapshot.Timer);
        control.Step((30, 80), -128, 0);
        Assert.Equal(new Vector(30, 80), control.Snapshot.Target);
        control.Step((200, 200), -128, 0);
        Assert.Equal(new Vector(30, 80), control.Snapshot.Target);
        var invalid = control.Snapshot with
        {
            Remaining = 0
        };
        Assert.Throws<ArgumentException>(() => control.Restore(invalid));
    }

    [Theory]
    [InlineData((byte) 0, 0)]
    [InlineData((byte) 1, 1)]
    [InlineData((byte) 2, 0)]
    public void ExporterRegeneratesOnlyTheX2NativeHintActorAsAnIntelligibleEntity(byte game, int expected)
    {
        var writer = new LevelWriter();
        using var loader = new HintLoader(writer, game);
        loader.LoadEventsToEngine();
        using var stream = new MemoryStream();
        writer.Save(stream, false);
        stream.Position = 0;
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
        using var input = archive.GetEntry("entities/entities.json")!.Open();
        using var json = JsonDocument.Parse(input);
        Assert.Equal(expected, json.RootElement.GetArrayLength());
        if (expected != 0)
        {
            var entity = json.RootElement[0];
            Assert.Equal("info_item_tracer_target", entity.GetProperty("ClassName").GetString());
            Assert.Equal(new Vector(32, 808), XSharp.Engine.IO.JsonLevelLoader.Position(entity.GetProperty("Properties").GetProperty("origin")));
        }
    }
    private sealed class HintLoader : XSharp.Exporter.MegaEDX.MMXCoreLoader
    {
        internal HintLoader(LevelWriter writer, byte game) : base(writer)
        {
            typeof(XSharp.MegaEDX.MMXCore).GetProperty("Type")!.SetValue(this, game);
            eventTable[0].Add(new()
            {
                type = 1,
                eventId = 0x3B,
                xpos = 32,
                ypos = 808
            });
            eventTable[0].Add(new()
            {
                type = 1,
                eventId = 0x3A,
                xpos = 64,
                ypos = 808
            });
        }
    }

    [Fact]
    public void AFreeWeaponRemainsValidWhileNegativeCostsAreRejected()
    {
        new SpecialWeaponDefinition("scanner", "Scanner", 1, 0) { AcceptEnergyDrops = false }.Validate();
        Assert.Throws<ArgumentException>(() => new SpecialWeaponDefinition("scanner", "Scanner", 1, -1).Validate());
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    public void LegacyHintMigrationRespectsTheAuthoredNativeControllerOptOut(bool enabled, int count)
    {
        var entries = LevelPackageTests.Fixture();
        entries["level.json"]["game"] = "X2";
        entries["level.json"]["nativeControllers"] = enabled;
        entries["events/native.json"] = System.Text.Json.Nodes.JsonNode.Parse("""[{"type":1,"id":59,"x":32,"y":64}]""")!;
        using var stream = LevelPackageTests.Archive(entries);
        var loader = new XSharp.Engine.IO.JsonLevelLoader(XSharp.Engine.IO.LevelPackage.Read(stream));
        loader.ApplyEntities(engine);
        Assert.Equal(count, engine.Entities.OfType<XSharp.Engine.Entities.Logical.ItemTracerTarget>().Count());
    }
}
