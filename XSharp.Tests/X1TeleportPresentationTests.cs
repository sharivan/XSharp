using Moq;
using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe BeginX1Teleport(int floor, byte delay)
    {
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.World.ForegroundLayout.AddMap((128, floor), CollisionData.SOLID);
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(engine.PlayerPhysics);
        player.Origin = (128, 0);
        player.BeginTeleport(delay);
        return player;
    }

    [Theory]
    [InlineData(176, 8)]  // Penguin Stage begin
    [InlineData(128, 14)] // Intro first highway
    public void X1TeleportDrawsBothLandingTicksAndKeepsTheStandRequest(int floor, byte delay)
    {
        using var sheet = X2LadderSheet();
        var player = BeginX1Teleport(floor, delay);
        int descent = (floor - 16) / 8;
        for (int i = 0; i < descent; i++)
        {
            player.Tick(Keys.NONE, true);
            Assert.Equal(PlayerState.SPAWN, player.State);
            CheckX2StandingCell(player, sheet, "Spawn", 0);
        }

        // The raw animation remains one step ahead. Inspect the texture
        // sent to RenderSprite twice to catch a draw that spends a tick.
        for (int i = 0; i < 8; i++)
        {
            player.Tick(Keys.NONE, true);
            Assert.Equal(PlayerState.SPAWN_END, player.State);
            Assert.Equal(new Vector(128, floor - 17), player.Origin);
            Assert.Equal((FixedSingle)8, player.Velocity.Y);
            Assert.Equal(i + 2, player.CurrentAnimation.CurrentFrame);
            CheckX2StandingCell(player, sheet, "SpawnEnd", i + 1);
            CheckX2StandingCell(player, sheet, "SpawnEnd", i + 1);
        }

        player.Tick(Keys.NONE, true);
        Assert.True(player.Standing);
        Assert.Null(player.X1LandingPresentation);
        Assert.Equal(new Player.X1RequestPose(62, "SpawnEnd", 7), player.X1RequestPresentation);
        Assert.Equal((byte)255, player.X1MovementRequestTicks);
        CheckX2StandingCell(player, sheet, "SpawnEnd", 7);
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.PreWalking);
        Assert.Null(player.X1LandingPresentation);
        Assert.Equal(new Player.X1RequestPose(0, "Stand", 0), player.X1RequestPresentation);
        CheckX2StandingCell(player, sheet, "Stand", 0);
    }

    [Fact]
    public void X1TeleportUsesTheRecordedBeamClockAndLandingScript()
    {
        using var sheet = X2LadderSheet();
        using var trace = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", "penguin-stage-begin", "native", "scene.bin.gz")), CompressionMode.Decompress);
        var ram = new byte[8192];
        for (int i = 0; i <= 129; i++)
            trace.ReadExactly(ram);
        var player = BeginX1Teleport(176, 8);
        var gun = typeof(Player).GetMethod("GetX1ControllerGunPose", BindingFlags.Instance | BindingFlags.NonPublic)!;
        for (int step = 0; step <= 28; step++)
        {
            if (step != 0)
            {
                player.Tick(Keys.NONE, true);
                trace.ReadExactly(ram);
            }

            bool beam = step <= 20;
            Assert.Equal((byte)0x22, ram[0xBAA]);
            var pose = new Player.X1LandingPose(ram[0xBBF], ram[0xBBB], beam ? "Spawn" : "SpawnEnd",
                beam ? 0 : step - 20, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xBBC)));
            Assert.Equal(pose, player.X1LandingPresentation);
            Assert.Null(gun.Invoke(player, null));
            CheckX2StandingCell(player, sheet, pose.Sequence, pose.Index);
            Assert.Equal(pose, player.X1LandingPresentation);
        }
    }

    [Theory]
    [InlineData("x1", 3)]
    [InlineData("x2", 2)]
    [InlineData("x3", 2)]
    public void X1TeleportLeavesOtherProfilesOnTheirOwnLandingCell(string profile, int expectedIndex)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerProfile = PlayerProfile.FromName(profile);
        var player = BeginSpongeTeleport();
        Assert.Null(player.X1LandingPresentation);
        player.SetFiringPose(PlayerState.SPAWN_END, Direction.RIGHT, 3);
        Assert.Null(player.X1LandingPresentation);
        CheckX2StandingCell(player, sheet, "SpawnEnd", expectedIndex);
    }

    private sealed class TeleportPaletteEffect : Entity, IPlayerPaletteEffect
    {
        public string GetPlayerPaletteName(Player player) => "landing-test";
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    [Fact]
    public void X1TeleportUsesTheSamePoseAndPaletteForTheArmorOverlay()
    {
        using var sheet = X2LadderSheet();
        using var armor = new DashSheet();
        engine.BuildPlayerArmorGraphics(sheet, armor);
        PrepareX2Boots("x1-strict");
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X1));
        var player = BeginX1Teleport(128, 14);
        var palette = Mock.Of<Palette>();
        Set("precachedPalettes", new List<Palette> { palette });
        Set("precachedPalettesByName", new Dictionary<string, int> { ["landing-test"] = 0 });
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var type = typeof(TeleportPaletteEffect);
        actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var effect = engine.Entities.Create<TeleportPaletteEffect>().Target;
        effect.Alive = true;
        for (int step = 0; step < 16; step++)
            player.Tick(Keys.NONE, true);

        var cell = sheet.GetFrameSequence("SpawnEnd")[2];
        Assert.True(engine.TryGetPlayerArmorLayers(cell, engine.PlayerArmorEquipment, out var layers));
        Assert.NotNull(layers.Legs);
        var calls = Mock.Get(engine).Invocations;
        calls.Clear();
        player.DrawPose();
        var draws = calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
        Assert.Equal(2, draws.Length);
        Assert.Same(cell.Texture, draws[0].Arguments[0]);
        Assert.Same(layers.Legs.Texture, draws[1].Arguments[0]);
        Assert.All(draws, draw => Assert.Same(palette, draw.Arguments[1]));
    }

    [Fact]
    public void X1TeleportLeavesShortCustomAtlasRowsUnchanged()
    {
        // The default physics-only sheet has four frames in each row.
        var player = BeginX1Teleport(128, 14);
        Assert.Null(player.X1LandingPresentation);
        player.SetFiringPose(PlayerState.SPAWN_END, Direction.RIGHT, 3);
        Assert.Null(player.X1LandingPresentation);
    }

    [Fact]
    public void X1TeleportDoesNotProjectTheOutgoingBeam()
    {
        using var sheet = X2LadderSheet();
        engine.PlayerProfile = PlayerProfile.X1Strict;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.StartTeleporting(false);
        for (int i = 0; i < 10; i++)
        {
            Assert.Null(player.X1LandingPresentation);
            CheckX2StandingCell(player, sheet, "PreTeleporting", i);
            player.Tick(Keys.NONE, true);
        }
        Assert.True(player.Teleporting);
        Assert.Null(player.X1LandingPresentation);
        CheckX2StandingCell(player, sheet, "Spawn", 0);
    }
}
