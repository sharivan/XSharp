using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.Enemies.X3;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X3GenjiboRoomOnlyPlacesTheProjector()
    {
        engine.Content.RegisterModule(new X3EnemiesModule());
        var carrier = engine.Content.GetDefaultActorType(OriginalGame.X3, 0x2C);
        Assert.NotNull(carrier);
        Assert.Equal("Genjibo", carrier.Name);
        Assert.True(typeof(Enemy).IsAssignableFrom(carrier));
        Assert.True(typeof(IX3RoomDoorLock).IsAssignableFrom(carrier));
        Assert.Null(engine.Content.GetDefaultActorType(OriginalGame.X3, 0x4F));
    }

    private sealed class ProjectionTarget : Player
    {
        public bool Grounded { get; set; } = true;
        public override bool Landed => Grounded;
    }

    private Genjibo StartGenjibo()
    {
        Floor();
        var layout = engine.World.ForegroundLayout;
        for (int x = 0; x < 256; x += 16)
            layout.AddMap((x, 176), CollisionData.SOLID);
        for (int y = 0; y < 176; y += 16)
        {
            layout.AddMap((0, y), CollisionData.SOLID);
            layout.AddMap((240, y), CollisionData.SOLID);
        }
        engine.Camera.LeftTop = (0, 0);
        PrepareFacingSprite<Genjibo>(nameof(Genjibo), "Original", 11);
        foreach (var type in new[] { typeof(Shurikein), typeof(ProjectionTarget) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var player = engine.Entities.Create<ProjectionTarget>().Target;
        player.Alive = true;
        player.Health = 32;
        player.Origin = (32, 159);
        player.CheckTouchingEntities = false;
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.Content.RegisterModule(new X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x2C, engine, 0, (160, 128), out var placed));
        var body = Assert.IsType<Genjibo>(placed);
        body.Spawn();
        body.NotifySpawn();
        body.PostSpawn();
        StepGansekiCarrier(body);
        Assert.False(((IX3RoomDoorLock)body).BlocksRoomDoor);
        Assert.False(player.InputLocked);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!
            .SetValue(engine, new LevelResourceState(4, 0, 0));
        StepGansekiCarrier(body);
        Assert.True(((IX3RoomDoorLock)body).BlocksRoomDoor);
        Assert.True(player.InputLocked);
        Assert.True(body.ControlsPlayer(player));
        return body;
    }

    private Shurikein ProjectStar()
    {
        var carrier = StartGenjibo();
        StepGansekiCarrier(carrier, 240);
        var star = Assert.Single(engine.Entities.OfType<Shurikein>());
        star.NotifySpawn();
        star.PostSpawn();
        Assert.True(star.ControlsPlayer(engine.Player));
        Assert.False(carrier.ControlsPlayer(engine.Player));
        Assert.True(((IX3RoomDoorLock)star).BlocksRoomDoor);
        Assert.False(((IX3RoomDoorLock)carrier).BlocksRoomDoor);
        return star;
    }

    [Fact]
    public void X3GenjiboDescendsBrakesAndProjectsExactlyOnceOnTheMarkedPose()
    {
        var carrier = StartGenjibo();
        Assert.Equal((byte)4, carrier.ReleasedQueue);
        Assert.Equal((byte)2, carrier.OriginalObjectPriority);
        Assert.Equal((byte)6, carrier.OriginalObjectPalette);
        foreach (var (steps, y, pose) in new (int, int, int)[]
        {
            (60, -32, 0), (1, -30, 1), (70, 110, 0), (1, 112, 2), (15, 127, 6),
            (60, 127, 6), (2, 127, 8), (1, 127, 9), (29, 127, 7)
        })
        {
            StepGansekiCarrier(carrier, steps);
            Assert.Equal(new Vector(160, y), carrier.PixelOrigin);
            Assert.Equal(pose, carrier.Pose);
            Assert.Empty(engine.Entities.OfType<Shurikein>());
        }
        StepGansekiCarrier(carrier);
        var star = Assert.Single(engine.Entities.OfType<Shurikein>());
        Assert.Equal(new Vector(160, 159), star.PixelOrigin);
        Assert.Equal(10, carrier.Pose);
        star.NotifySpawn();
        star.PostSpawn();
        StepGansekiCarrier(carrier, 91);
        Assert.Equal((byte)6, carrier.Pose);
        StepGansekiCarrier(carrier, 16);
        Assert.Equal(new Vector(160, 112), carrier.PixelOrigin);
        Assert.Equal(new Vector(0, -2), carrier.Velocity);
        StepGansekiCarrier(carrier, 75);
        Assert.True(carrier.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<Shurikein>());
        Assert.True(star.ControlsPlayer(engine.Player));
        Assert.True(engine.Player.InputLocked);
    }

    [Fact]
    public void X3ShurikeinWaitsForFloorAndHoldsInputUntilProjectionIsAligned()
    {
        var star = ProjectStar();
        var player = (ProjectionTarget)engine.Player;
        player.Grounded = false;
        StepGansekiCarrier(star, 2);
        Assert.Equal(159, star.Origin.Y.Floor());
        Assert.False(star.CheckTouchingEntities);
        player.Grounded = true;
        StepGansekiCarrier(star);
        Assert.Equal(new Vector(160, 151), star.Origin);
        Assert.Equal(18, star.Health.Floor());
        StepGansekiCarrier(star, 60);
        Assert.False(star.Visible);
        StepGansekiCarrier(star);
        Assert.True(star.CheckTouchingEntities);
        Assert.Equal(0, star.ScaleFactor);
        StepGansekiCarrier(star, 48);
        Assert.Equal(48, star.ScaleFactor);
        Assert.Equal(16, star.Angle);
        StepGansekiCarrier(star, 38);
        Assert.Equal(0, star.Angle);
        Assert.Equal(120, star.Timer);
        StepGansekiCarrier(star, 119);
        Assert.True(player.InputLocked);
        StepGansekiCarrier(star);
        Assert.False(player.InputLocked);
        Assert.True(((IX3RoomDoorLock)star).BlocksRoomDoor);
        Assert.Equal(Shurikein.Phase.StartSpin, star.Action);
        StepGansekiCarrier(star, 61);
        Assert.Equal(123, star.Angle);
        Assert.Equal(new Vector(160, 151), star.PixelOrigin);
        StepGansekiCarrier(star);
        Assert.Equal(new Vector(156, 151), star.PixelOrigin);
        Assert.Equal(new Vector(-4, 0), star.Velocity);
    }

    [Fact]
    public void X3ShurikeinLandsWithoutReversingOnSimultaneousSideAndBottomProbes()
    {
        var star = ProjectStar();
        StepGansekiCarrier(star, 22169 - 21833);
        var shot = new GansekiMineAttack(OriginalGame.X3, 0) { Alive = true };
        shot.Hurt(star, 1);
        Assert.Equal(17, star.Health.Floor());
        StepGansekiCarrier(star);
        Assert.Equal(Shurikein.Phase.Jump, star.Action);
        Assert.Equal(new Vector(-4, -6), star.Velocity);
        StepGansekiCarrier(star, 23);
        Assert.Equal(new Vector(40, 82), star.PixelOrigin);
        Assert.Equal(1, star.Reflections);
        StepGansekiCarrier(star, 25);
        Assert.Equal(Shurikein.Phase.Roll, star.Action);
        Assert.Equal(new Vector(135, 151), star.PixelOrigin);
        Assert.Equal(new Vector(4, 0), star.Velocity);
        Assert.Equal(1, star.Reflections);
    }

    [Fact]
    public void X3ShurikeinDefeatReleasesDoorOnlyAfterAll240BurstVisits()
    {
        var star = ProjectStar();
        StepGansekiCarrier(star, 268);
        EnableX3ProjectileSlots();
        ReserveCarrierRecords(0, effects: true);
        var saber = new GansekiMineAttack(OriginalGame.X3, 2) { Alive = true };
        saber.Hurt(star, 1);
        saber.Hurt(star, 1);
        Assert.Equal(2, star.Health.Floor());
        StepGansekiCarrier(star, 61);
        saber.Hurt(star, 1);
        Assert.Equal(Shurikein.Phase.Defeat, star.Action);
        Assert.False(star.CheckTouchingEntities);
        Assert.Equal(240, star.Timer);
        for (int i = 0; i < 240; i++)
        {
            Assert.True(((IX3RoomDoorLock)star).BlocksRoomDoor);
            Assert.False(engine.Player.InputLocked);
            StepGansekiCarrier(star);
        }
        Assert.True(star.MarkedToRemove);
        Assert.False(((IX3RoomDoorLock)star).BlocksRoomDoor);
    }

    // Full unpacked two-bit surfaces from the corresponding BSNES VRAM
    // transfers, including a red hit ($37) and the low-HP Y rotation.
    [Theory]
    [InlineData(0, 12, 4, "2F65C00A36250F1821799DFCB8659968827264E4418E777B918FE2203F3FDDB0")]
    [InlineData(0, 64, 48, "17CA858A127E3C7E795452C7BFB1E47FA5702D00087DB97C29ABABD0CF010E3F")]
    [InlineData(0, 55, 48, "6E2FCDD9D1A72725885BCED919496597916B94A8BE7C57C9370306390EEBCFA0")]
    [InlineData(0, 143, 48, "DC683EF05E1C180CD29A2FB24EC8457D92B5F48716DA68F7AABB7F2A5C309D4B")]
    [InlineData(176, 0, 48, "87EC7DC2E45A6B370A6D7D8F448A420395F92B29D1E967A260E63A02A450FFA8")]
    [InlineData(144, 0, 48, "E8833BAE75E1A64EB869CB39D90194E5060D5B321B56CC0FC327C13F3FBF9640")]
    [InlineData(112, 0, 48, "E4A18FA889B498650CD25061AF7B12AC13C95EE33616F084812E7ADFB26F165F")]
    public void X3ShurikeinDrawsBothBitplanesFromTheStageGeometry(int yaw, int angle, int scale, string hash)
    {
        Assert.True(Shurikein.Surface.Available);
        var surface = new byte[96 * 96];
        Shurikein.Surface.Draw(0, yaw, angle, scale, surface);
        Assert.Equal(hash, Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(surface)));
    }

    [Fact]
    public void X3GenjiboDecodesTheBeamAsPartOfTheProjectorAndKeepsItsAnchor()
    {
        using var data = typeof(Genjibo).Assembly.GetManifestResourceStream("Objects/X3/Genjibo.bin")!;
        var art = BaseEngine.ReadObjectGroup(data, maxHeight: 72);
        Assert.Equal(11, art.Frames.Length);
        foreach (var pose in new[] { 9, 10 })
        {
            var frame = art.Frames[pose];
            Assert.Equal(68, frame.Height);
            Assert.Equal(20, frame.Y);
            Assert.Contains(frame.Pixels[^frame.Width..], pixel => pixel != 0);
        }
    }

    [Fact]
    public void X3ShurikeinReadsTheHitMarkerEvenOnTheTemporaryZeroDamageRow()
    {
        var star = ProjectStar();
        StepGansekiCarrier(star, 22119 - 21833);
        var shot = new GansekiMineAttack(OriginalGame.X3, 0) { Alive = true };
        shot.Hurt(star, 1);
        StepGansekiCarrier(star, 50);
        Assert.Equal(17, star.Health.Floor());
        Assert.Equal(Shurikein.Phase.Roll, star.Action);
        shot.Hurt(star, 1);
        StepGansekiCarrier(star);
        Assert.Equal(17, star.Health.Floor());
        Assert.Equal(Shurikein.Phase.Jump, star.Action);
        Assert.Equal(new Vector(-4, -6), star.Velocity);
    }

    [Fact]
    public void X3ShurikeinTransitionsFromEightReflectionsToThePerimeterAndLowHealthHops()
    {
        var star = ProjectStar();
        int frame = 21833;
        // Apply only contacts that affect motion or HP. The engine computes
        // the floor and side checks, all angles and all intervening positions.
        void Through(int target, int x, int y, int angle, int yaw, int column = -1)
        {
            StepGansekiCarrier(star, target - frame);
            frame = target;
            Assert.Equal(new Vector(x, y), star.PixelOrigin);
            Assert.Equal(angle, star.Angle);
            Assert.Equal(yaw, star.Yaw);
            if (column >= 0)
                new GansekiMineAttack(OriginalGame.X3, (byte)column) { Alive = true }.Hurt(star, 1);
        }
        Through(22119, 160, 151, 17, 0, 0);
        Through(22169, 132, 151, 151, 0, 0);
        Through(22237, 211, 151, 63, 0, 0);
        Through(22335, 199, 151, 63, 0, 0);
        Through(22427, 191, 151, 63, 0, 0);
        Through(22476, 71, 151, 163, 0, 0);
        Through(22526, 164, 151, 75, 0);
        Assert.Equal(Shurikein.Phase.Slow, star.Action);
        Through(22539, 164, 151, 127, 0, 0);
        Through(22601, 164, 151, 17, 0, 0);
        Through(22663, 164, 151, 124, 0, 0);
        Through(22739, 164, 151, 238, 0, 0);
        Through(22801, 95, 151, 205, 0, 0);
        Through(22818, 44, 151, 85, 0);
        Through(22854, 44, 44, 117, 0);
        Through(22912, 216, 44, 69, 0);
        Through(22936, 216, 116, 5, 0, 3);
        Through(22949, 216, 152, 109, 0);
        Through(23054, 216, 152, 122, 0, 3);
        Through(23104, 216, 152, 0, 0);
        Assert.Equal(Shurikein.Phase.Tilt, star.Action);
        Through(23180, 216, 152, 0, 111, 3);
        Through(23264, 216, 152, 0, 56);
        Through(23265, 214, 149, 0, 64);
        Through(23286, 172, 151, 0, 232);
        Through(23289, 166, 140, 0, 0, 3);
        Through(23317, 110, 151, 0, 224);
        Through(23356, 46, 151, 0, 24);
        Through(23403, 140, 151, 0, 144);
        Assert.Equal(1, star.Health.Floor());
        Through(23404, 142, 146, 0, 152, 0);
        Assert.Equal(Shurikein.Phase.Defeat, star.Action);
    }

    [Fact]
    public void X3ShurikeinUsesTheSceneOverlayWithTheCurrentColorAndNoSpriteSubmission()
    {
        var star = ProjectStar();
        var sounds = new List<byte>();
        engine.NativeSoundRequested += cue => sounds.Add(cue.Command);
        StepGansekiCarrier(star, 22019 - 21833);
        Assert.Equal(new byte[] { 0xA2, 0xA4 }, sounds.ToArray());
        var mock = Moq.Mock.Get(engine);
        void Draw(int word)
        {
            mock.Invocations.Clear();
            star.Render(null!);
            Assert.DoesNotContain(mock.Invocations, i => i.Method.Name == nameof(BaseEngine.RenderSprite));
            Assert.DoesNotContain(mock.Invocations, i => i.Method.Name == nameof(BaseEngine.FillRectangle));
            ((ISceneOverlayEntity)star).RenderSceneOverlay(null!);
            var lines = mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.FillRectangle)).ToArray();
            Assert.NotEmpty(lines);
            var color = XSharp.Graphics.Color.FromBgra(XSharp.Graphics.Snes.SnesTileRenderer.Color((ushort)word));
            Assert.All(lines, i => Assert.Equal(color, (XSharp.Graphics.Color)i.Arguments[1]));
        }
        Draw(0x7D08);
        new GansekiMineAttack(OriginalGame.X3, 0) { Alive = true }.Hurt(star, 1);
        StepGansekiCarrier(star);
        Draw(0x295E);
        StepGansekiCarrier(star, 2);
        Draw(0x7D08);
    }

    [Fact]
    public void X3ShurikeinOnlySkipsTheTriadFieldWhileTheHitJumpIsAirborne()
    {
        var star = ProjectStar();
        StepGansekiCarrier(star, 22169 - 21833);
        Assert.False(star.IgnoresTriadThunderField);
        new GansekiMineAttack(OriginalGame.X3, 1) { Alive = true }.Hurt(star, 1);
        StepGansekiCarrier(star);
        Assert.True(star.IgnoresTriadThunderField);
        StepGansekiCarrier(star, 48);
        Assert.False(star.IgnoresTriadThunderField);
    }

    [Fact]
    public void X3ShurikeinLosingItsSlotReleasesOnlyTheSceneItOwns()
    {
        var star = ProjectStar();
        var player = engine.Player;
        Assert.True(star.ControlsPlayer(player));
        star.Kill();
        Assert.False(player.InputLocked);
        Assert.False(star.ControlsPlayer(player));
    }
}
