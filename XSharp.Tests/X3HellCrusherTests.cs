using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private HellCrusher PrepareHellCrusher()
    {
        Floor();
        Target().Origin = (30, 144);
        const string key = nameof(HellCrusher);
        PrepareFacingSprite<HellCrusher>(key, "Body", 2);
        var sheet = engine.GetSpriteSheetByName(key);
        foreach (var name in new[] { "Tracks", "Arm", "Rear", "Front", "Joint", "Drill", "Debris" })
        {
            var sequence = sheet.AddFrameSquence(name);
            for (int i = 0; i < 4; i++)
                sequence.AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        }
        Get<Dictionary<string, int>>("precachedPalettesByName")[key] = 0;
        foreach (var type in new[] { typeof(X3MovieShake), typeof(HellCrusherPart),
            typeof(HellCrusherDrill), typeof(HellCrusherDebris) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        EnableX3ProjectileSlots(0);
        ReserveCarrierRecords(0, effects: true);
        engine.Content.RegisterModule(new X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x30, engine, 0, (128,128), out var placed));
        var body = Assert.IsType<HellCrusher>(placed);
        body.Spawn();
        body.NotifySpawn();
        body.PostSpawn();
        StepGansekiCarrier(body, 5);
        Assert.Equal(HellCrusher.Phase.Waiting, body.Action);
        Assert.False(body.Visible);
        Assert.False(engine.Player.InputLocked);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!
            .SetValue(engine, new LevelResourceState(10, 0, 0));
        StepGansekiCarrier(body, 2);
        Assert.Equal(HellCrusher.Phase.Breaching, body.Action);
        Assert.True(engine.Player.InputLocked);
        StepGansekiCarrier(body, 59);
        Assert.Equal(5, body.Impacts);
        StepGansekiCarrier(body);
        Assert.Equal(6, body.Impacts);
        Assert.Equal(new Vector(384, 144), body.Origin);
        Assert.Equal(new Vector(-2.25, 0), body.Velocity);
        StepGansekiCarrier(body, 106);
        Assert.Equal(HellCrusher.Phase.Entering, body.Action);
        StepGansekiCarrier(body);
        Assert.Equal(new Vector(143.25, 144), body.Origin);
        Assert.Equal(HellCrusher.Phase.Idle, body.Action);
        Assert.False(engine.Player.InputLocked);
        return body;
    }

    [Theory]
    [InlineData(1, -54, HellCrusher.Phase.BackUp)]
    [InlineData(0, -55, HellCrusher.Phase.Raise)]
    [InlineData(-96, -54, HellCrusher.Phase.Charge)]
    [InlineData(-96, 53, HellCrusher.Phase.Charge)]
    [InlineData(-97, 53, HellCrusher.Phase.Recover)]
    [InlineData(-97, 54, HellCrusher.Phase.Raise)]
    public void HellCrusherUsesPlayerSideBeforeHalfOpenAttackRanges(int x, int y, HellCrusher.Phase phase)
    {
        var body = PrepareHellCrusher();
        engine.Player.Origin = body.PixelOrigin + (x,y);
        StepGansekiCarrier(body, 59);
        Assert.Equal(HellCrusher.Phase.Idle, body.Action);
        StepGansekiCarrier(body);
        Assert.Equal(phase, body.Action);
    }

    [Fact]
    public void HellCrusherCanRetractWhenTheProjectilePoolIsFull()
    {
        var body = PrepareHellCrusher();
        engine.Player.Origin = (100, 144);
        StepGansekiCarrier(body, 60);
        Assert.Equal(HellCrusher.Phase.Charge, body.Action);
        StepGansekiCarrier(body, 18);
        Assert.Equal(15, body.ArmPose);
        StepGansekiCarrier(body, 24);
        Assert.Equal(HellCrusher.Phase.Idle, body.Action);
        Assert.Empty(engine.Entities.OfType<HellCrusherDrill>());
        Assert.Equal(11, body.ArmPose);
    }

    [Fact]
    public void HellCrusherResolvesAllReceiverColumnsAndDefersRemoval()
    {
        var body = PrepareHellCrusher();
        for (byte i = 0; i < 38; i++)
        {
            var shot = new GansekiMineAttack(OriginalGame.X3, i) { Alive = true };
            body.Health = 32;
            shot.Hurt(body, 1);
            var expected = XSharp.Bosses.X3.NeonTigerContact.Response(0x19, i);
            Assert.Equal(expected == 128, shot.Reflected);
            Assert.Equal(32 - (expected == 128 ? 0 : expected), body.Health.Floor());
        }
        var saber = new GansekiMineAttack(OriginalGame.X3, 2) { Alive = true };
        saber.Hurt(body, 1);
        saber.Hurt(body, 1);
        Assert.Equal(HellCrusher.Phase.Defeat, body.Action);
        Assert.False(body.MarkedToRemove);
        Assert.True(body.IgnoreShots);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
    }

    private sealed class HellCrusherRomFactAttribute : FactAttribute
    {
        public HellCrusherRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 image.";
        }
    }

    [HellCrusherRomFact]
    public void HellCrusherExporterIncludesEncounterSetAndMatchesSourceRecords()
    {
        string path = Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!;
        var writer = new XSharp.Exporter.LevelWriter();
        writer.Load(path, 7);
        Assert.Contains((10, 0, 0), writer.RequiredResourceStates);
        Assert.Contains((9, 0, 0), writer.RequiredResourceStates);
        var rom = XSharp.Tools.Enemies.RomImage.Load(path);
        void Check(int address, params byte[] expected)
        {
            for (int i = 0; i < expected.Length; i++) Assert.Equal((int)expected[i], rom.Number(address + i, 1));
        }
        Check(0x06E379, 0xB5, 0xA9, 2, 32, 0x19);
        Check(0x06C4AA, 184, 0, 104, 0, 168, 0, 120, 0, 152, 0, 136, 0, 6, 7, 6, 12, 6, 6);
        Check(0x3CA026, 0xAD, 0x18, 0x1F, 0xC9, 10);
        Check(0x3CA05A, 0xA9, 9, 0x8D, 0x18, 0x1F);
        for (byte column = 0; column < 38; column++)
            Check(0x06E855 + column, XSharp.Bosses.X3.NeonTigerContact.Response(0x19, column));
    }
}
