using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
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

    private (HellCrusher Body, HellCrusherPart Tracks, X3ContactTarget Player) PrepareTrackRush()
    {
        var body = PrepareHellCrusher();
        var player = CreateX3ContactTarget();
        typeof(Sprite).GetField("spriteCollider", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .SetValue(player, new XSharp.Engine.Collision.SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        player.Origin = (30, 144);
        StepGansekiCarrier(body, 60);
        Assert.Equal(HellCrusher.Phase.Recover, body.Action);
        var tracks = engine.Entities.OfType<HellCrusherPart>().Single(p => !p.IsArm);
        tracks.NotifySpawn();
        tracks.PostSpawn();
        StepGansekiCarrier(tracks);
        // Step the body while X is clear of the torso. The base still
        // holds its old position until the separate track slot runs.
        StepGansekiCarrier(body);
        return (body, tracks, player);
    }

    [Theory]
    [InlineData(19, -22, 6, 0, Direction.LEFT, false)]
    [InlineData(-19, -22, -6, 0, Direction.RIGHT, true)]
    [InlineData(0, 30, 0, 2, Direction.UP, false)]
    [InlineData(0, 31, 0, 1, Direction.UP, false)]
    [InlineData(0, 32, 0, 0, Direction.NONE, false)]
    [InlineData(26, 0, 0, 0, Direction.LEFT, true)]
    [InlineData(27, 0, 0, 0, Direction.NONE, true)]
    [InlineData(-60, 0, 0, 0, Direction.NONE, true)]  // front moves into range
    [InlineData(46, 0, 0, 0, Direction.NONE, false)] // rear moves out of range
    public void HellCrusherTracksPushBeforeTestingTheMovingEnds(int x, int y, int dx, int dy, Direction side, bool hit)
    {
        var (_, tracks, player) = PrepareTrackRush();
        var start = tracks.Origin + (x + 0.25, y + 0.75);
        player.Origin = start;
        StepGansekiCarrier(tracks);
        Assert.Equal(start + (dx, dy), player.Origin);
        Assert.Equal(new PlayerSolidContact(side), tracks.GetPlayerSolidContact(player));
        if (hit) Assert.Equal(2, Assert.Single(player.Contacts));
        else Assert.Empty(player.Contacts);
    }

    [Theory]
    [InlineData(-30, 0, false)] // one pixel clear
    [InlineData(-29, 0, true)]  // exact support
    [InlineData(-28, -1, true)]
    [InlineData(-23, -2, true)] // capped vertical push
    public void HellCrusherTracksSampleBeforeTravelAndPreserveRiderFractions(int y, int correction, bool supported)
    {
        var (body, tracks, player) = PrepareTrackRush();
        var start = tracks.Origin;
        player.Origin = start + (0.25, y + 0.75);
        StepGansekiCarrier(tracks);
        Assert.Equal(start - (3, 0), tracks.Origin);
        Assert.Equal(start + (supported ? -2.75 : 0.25, y + 0.75 + correction), player.Origin);
        IPlayerSolidContactSource platform = tracks;
        Assert.Equal(new PlayerSolidContact(supported ? Direction.DOWN : Direction.NONE), platform.GetPlayerSolidContact(player));
        Assert.Empty(player.Contacts);
        if (supported)
        {
            player.Origin = tracks.Origin + (0.25, -28.25);
            StepGansekiCarrier(body);
            StepGansekiCarrier(tracks);
            Assert.Equal(start - (5, 0), tracks.Origin);
            Assert.Equal(tracks.Origin + (0.25, -28.25), player.Origin);
        }
        player.NoClip = true;
        var previous = player.Origin;
        StepGansekiCarrier(body);
        StepGansekiCarrier(tracks);
        Assert.Equal(previous, player.Origin);
        Assert.Equal(default, platform.GetPlayerSolidContact(player));
    }

    private static void SetCrusherPlayerState(Player player, PlayerState state) =>
        typeof(Player).GetField("state", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .SetValue(player, state);

    [Fact]
    public void HellCrusherWaitDetachesWallSlideUntilHorizontalClockExpires()
    {
        var body = PrepareHellCrusher();
        var player = engine.Player;
        var shake = Assert.Single(engine.Entities.OfType<X3MovieShake>());
        while (shake.CameraShakeActive) shake.AdvancePulse();
        SetCrusherPlayerState(player, PlayerState.WALL_SLIDE);
        player.Velocity = (0, 1);
        var start = player.Origin;
        engine.BeginX3ImpactShake(false, 20);
        StepGansekiCarrier(body);
        Assert.Null(engine.GetPlayerControlSource(player));
        engine.BeginX3ImpactShake(true, 4);
        var pulse = engine.Entities.OfType<X3MovieShake>().Single(e => !e.MarkedToRemove);
        Assert.Equal(Vector.NULL_VECTOR, pulse.CameraShakeOffset);
        StepGansekiCarrier(body);
        Assert.Equal(start, player.Origin);
        Assert.Equal(new Vector(0, 1), player.Velocity);
        var source = engine.GetPlayerControlSource(player);
        Assert.Same(body, source);
        var first = source!.AdvancePlayerControl(player);
        Assert.Equal(new PlayerControlFrame(Vector.NULL_VECTOR, Vector.NULL_VECTOR, PlayerState.FALL, true), first);
        player.Velocity = first.Velocity;
        SetCrusherPlayerState(player, first.Pose);
        for (int i = 1; i <= 3; i++)
        {
            pulse.AdvancePulse();
            StepGansekiCarrier(body);
            Assert.Same(source, engine.GetPlayerControlSource(player));
            var frame = source.AdvancePlayerControl(player);
            var speed = new Vector(0, FixedSingle.FromSubpixels(64 * i));
            Assert.Equal(i == 3 ? Vector.NULL_VECTOR : speed, frame.Motion);
            Assert.Equal(i == 3 ? PlayerState.STAND : PlayerState.FALL, frame.Pose);
            player.Velocity = frame.Velocity;
        }
        Assert.True(pulse.CameraShakeActive); // Vertical channel still running.
        Assert.Null(engine.GetPlayerControlSource(player));
    }

    [Theory]
    [InlineData(PlayerState.WALL_JUMP, false, false)]
    [InlineData(PlayerState.FALL, false, false)]
    [InlineData(PlayerState.STAND, false, false)]
    [InlineData(PlayerState.WALL_SLIDE, true, false)]
    [InlineData(PlayerState.WALL_SLIDE, false, true)]
    public void HellCrusherWaitChecksActionAndPlayerProtection(PlayerState state, bool god, bool noclip)
    {
        var body = PrepareHellCrusher();
        var player = engine.Player;
        player.GodMode = god;
        player.NoClip = noclip;
        SetCrusherPlayerState(player, state);
        engine.BeginX3ImpactShake(true, 60);
        StepGansekiCarrier(body);
        Assert.Null(engine.GetPlayerControlSource(player));
        Assert.False(player.InputLocked);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HellCrusherDropsOnlyItsOwnWaitOnDefeatOrGodMode(bool godMode)
    {
        var body = PrepareHellCrusher();
        var player = engine.Player;
        SetCrusherPlayerState(player, PlayerState.WALL_SLIDE);
        engine.BeginX3ImpactShake(true, 60);
        StepGansekiCarrier(body);
        Assert.Same(body, engine.GetPlayerControlSource(player));
        var first = body.AdvancePlayerControl(player);
        SetCrusherPlayerState(player, first.Pose);
        if (godMode)
        {
            player.GodMode = true;
            Assert.Null(engine.GetPlayerControlSource(player));
            StepGansekiCarrier(body);
            player.GodMode = false;
        }
        else
        {
            var saber = new GansekiMineAttack(OriginalGame.X3, 2) { Alive = true };
            saber.Hurt(body, 1);
            saber.Hurt(body, 1);
            Assert.Equal(HellCrusher.Phase.Defeat, body.Action);
            Assert.Same(body, engine.GetPlayerControlSource(player));
            Assert.Equal(new PlayerControlFrame(Vector.NULL_VECTOR, Vector.NULL_VECTOR, PlayerState.STAND, true),
                body.AdvancePlayerControl(player));
        }
        Assert.Null(engine.GetPlayerControlSource(player));
        Assert.False(player.InputLocked);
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
        Check(0x06C496, 0, 0, 20, 16, 0);
        Check(0x3CA4D9, 0xA9, 0x80, 0x85, 0x2C, 0x22, 0xAE, 0xBF, 4);
        Check(0x3CA4E9, 0xA5, 0x2C, 0x89, 1, 0xF0, 4, 0x22, 0x7F, 0xC0, 4);
        Check(0x06C4AA, 184, 0, 104, 0, 168, 0, 120, 0, 152, 0, 136, 0, 6, 7, 6, 12, 6, 6);
        Check(0x00D9BB, 0x20, 0x59, 0xDC);
        Check(0x00D9C8, 0x20, 0xA0, 0xDA);
        Check(0x39B4ED, 0xA9, 60, 0x22, 0x77, 0xD5, 4);
        Check(0x3CA210, 0x20, 0x84, 0xA8);
        Check(0x3CA884, 0xA5, 0x3C, 0xF0, 12, 0xAD, 0x89, 0x1E, 0xD0, 28, 0x64, 0x3C, 0x22, 0xEF, 0xD1, 4);
        Check(0x3CA894, 0xAD, 0x89, 0x1E, 0xF0, 16, 0xAD, 0xDA, 9, 0xC9, 0x12, 0xD0, 9, 0xA9, 1, 0x85, 0x3C, 0x22, 0xCA, 0xD1, 4);
        Check(0x3CA026, 0xAD, 0x18, 0x1F, 0xC9, 10);
        Check(0x3CA05A, 0xA9, 9, 0x8D, 0x18, 0x1F);
        for (byte column = 0; column < 38; column++)
            Check(0x06E855 + column, XSharp.Bosses.X3.NeonTigerContact.Response(0x19, column));
    }
}
