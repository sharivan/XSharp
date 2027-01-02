using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Levels;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1FactoryChuteTests
{
    private static void Position(PackagedStage stage, int left, int playerX, int top = 256, StageVariant variant = StageVariant.Automatic)
    {
        var game = stage.Game;
        stage.LoadX1(4, 1, variant: variant);
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        game.Camera.FocusOn = null!;
        game.Camera.NoConstraints = true;
        game.Camera.StopMoving();
        game.Camera.LeftTop = (left, top);
        game.Player.NoClip = true;
        game.Player.Invincible = true;
        game.Player.Origin = (playerX, top + 144);
        game.Player.Velocity = Vector.NULL_VECTOR;
        game.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
        game.CompleteGameplaySpawns();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FrozenFloorDestroysBothLoadsAfterTheyLeaveTheBelt(bool cargo)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        Position(stage, 4384, 4400, variant: StageVariant.PenguinDefeated);
        stage.Tick();
        game.RNG.UpdateSeed((ushort)(cargo ? 0x102 : 0x100));
        stage.Tick();
        stage.Tick();
        var body = Assert.Single(game.Entities.OfType<FactoryChuteBody>(), b => b.Alive && !b.MarkedToRemove);
        Assert.Equal(cargo, body.Cargo);
        for (int t = 2; t <= 465 && body.Alive && !body.MarkedToRemove; t++)
        {
            if (t == 240) game.Player.Origin = (4425, 400);
            stage.Tick();
        }
        Assert.True(!body.Alive || body.MarkedToRemove,
            $"Body {body.Origin} phase {body.Motion.Phase} terrain {body.Motion.Material:X2} in {game.CurrentStageVariant}");
        Assert.InRange(body.Origin.Y.Floor(), 450, 480);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EntranceHonorsBothDistanceGatesAndLosesAnIntervalOnlyWhenFull(bool slots)
    {
        using var stage = new PackagedStage(slots, nativeCameraBounds: true);
        var game = stage.Game;
        Position(stage, 318, 407, 512);
        stage.Tick();
        var owner = Assert.Single(game.Entities.OfType<FactoryChute>(), o => o.Alive);
        Assert.Equal(446, owner.Origin.X.Floor());
        Assert.Equal(3, owner.Parameter);
        stage.Tick();
        Assert.Equal(1, owner.Remaining);
        game.Player.Origin = (406, 562);
        stage.Tick();
        Assert.Equal(1, owner.Remaining);
        game.Player.Origin = (406, 563);
        if (slots)
        {
            var pool = SnesObjectPoolController.GetOrCreate(game, 0x0E68, 64, 15).Pool;
            for (int i = 0; pool.HasFree; i++)
                Assert.True(pool.TryAllocate(10000 + i, out _));
        }
        stage.Tick();
        Assert.Equal(143, owner.Remaining);
        Assert.Equal(!slots, game.Entities.OfType<FactoryChuteBody>().Any(a => a.Spawning && a.Origin.X == 446));
        game.Camera.LeftTop = (510, 512);
        stage.Tick();
        Assert.True(owner.Alive && !owner.MarkedToRemove);
        game.Camera.LeftTop = (511, 512);
        stage.Tick();
        Assert.True(!owner.Alive || owner.MarkedToRemove);
        stage.Tick(); // finish removal before the next crossing
        Assert.False(owner.Alive);
        game.Camera.LeftTop = (318, 512);
        game.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
        game.CompleteGameplaySpawns();
        stage.Tick();
        Assert.Equal(3, owner.Parameter);
        Assert.True(owner.Alive && !owner.MarkedToRemove);
        Assert.Equal(1, owner.Remaining);
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(1, false)]
    [InlineData(-1, true)]
    [InlineData(1, true)]
    public void PlayerCanKickOffTheCompressorPlateAndColumn(int side, bool column)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        Position(stage, 4384, 4400);
        stage.Tick();
        var press = Assert.Single(game.Entities.OfType<Compressor>(), a => a.Alive);
        press.PressureActorPresent = true;
        for (int i = 0; i < 110 && press.Motion.Mode != 8; i++) stage.Tick();
        Assert.Equal(8, press.Motion.Mode);
        var player = game.Player;
        player.NoClip = false;
        player.Origin = press.Origin.RoundToFloor() + (side * (column ? 19 : 36), column ? 0 : 45);
        player.Velocity = (0, 1);
        var toward = side < 0 ? Keys.RIGHT : Keys.LEFT;
        for (int i = 0; i < 3; i++) stage.Tick(toward);
        Assert.Equal(side < 0 ? Direction.RIGHT : Direction.LEFT, player.GetWallJumpDir());
        for (int i = 0; i < 6; i++) stage.Tick(toward | Keys.JUMP);
        Assert.True(player.Velocity.Y < 0 && player.Velocity.X * side > 0);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(-1)]
    public void PlayerCanRideAndKickOffBothSides(int side)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        Position(stage, 4384, 4400);
        stage.Tick();
        game.RNG.UpdateSeed(0x102);
        stage.Tick();
        for (int t = 1; t <= 41; t++) stage.Tick();
        var body = Assert.Single(game.Entities.OfType<FactoryChuteBody>(), a => a.Alive && a.Cargo);
        var player = game.Player;
        player.NoClip = false;
        player.Origin = body.Origin.RoundToFloor() + (side * 22, side == 0 ? -31 : -11);
        player.Velocity = (0, 1);
        Keys direction = side switch { -1 => Keys.RIGHT, 1 => Keys.LEFT, _ => Keys.NONE };
        for (int t = 42; t <= 56; t++)
        {
            stage.Tick(direction | (t == 45 && side != 0 ? Keys.JUMP : Keys.NONE));
            if (side == 0 && t >= 43)
            {
                Assert.Equal(380, player.Origin.Y.Floor());
                Assert.Equal(body.Origin.X.Floor() - 1, player.Origin.X.Floor());
                Assert.Equal(Direction.DOWN, body.GetPlayerSolidContact(player).BlockingSides);
            }
            if (side != 0 && t == 43)
                Assert.Equal(side < 0 ? Direction.RIGHT : Direction.LEFT, player.GetWallJumpDir());
        }
        if (side != 0)
        {
            Assert.True(player.Origin.Y < 390);
            Assert.True(player.Velocity.X * side > 0);
        }
    }

    [Theory]
    [InlineData(4384, 4400, 4464, 4576, false, 193, 232, 235, 361)]
    [InlineData(4384, 4400, 4464, 4576, true, 185, 223, 227, 361)]
    [InlineData(4640, 4656, 4720, 4818, false, 160, 195, 198, 329)]
    [InlineData(4640, 4656, 4720, 4818, true, 152, 185, 190, 329)]
    [InlineData(4928, 5136, 5072, 4978, false, 150, 185, 188, 329)]
    [InlineData(4928, 5136, 5072, 4978, true, 143, 176, 181, 329)]
    public void LiveBeltTriggersPressWithoutPlayer(int left, int playerX, int x, int pressX, bool cargo,
        int trigger, int convert, int impact, int impactY)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        Position(stage, left, playerX);
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        void Draw(Sprite actor)
        {
            raster.StartActorPlane();
            actor.Render(null!);
            Assert.Contains(raster.Scanout(), b => b != 0);
        }
        stage.Tick();
        var owner = Assert.Single(game.Entities.OfType<FactoryChute>(), a => a.Alive && a.Origin.X == x);
        Assert.Equal(1, owner.Remaining);
        var press = Assert.Single(game.Entities.OfType<Compressor>(), p => p.Alive && p.Origin.X == pressX);
        game.RNG.UpdateSeed((ushort)(cargo ? 0x102 : 0x100));
        stage.Tick();
        Assert.Equal(240, owner.Remaining);
        var body = Assert.Single(game.Entities.OfType<FactoryChuteBody>(), a => a.Spawning && a.Origin.X == x);
        Assert.Equal(cargo, body.Cargo);
        int first = 0, compressed = 0, landed = 0;
        List<(int, int, int)> shots = [];
        for (int t = 1; t <= impact + 8; t++)
        {
            stage.Tick();
            foreach (var shot in game.Entities.OfType<FactoryChuteShot>())
            {
                if (shot.Spawning)
                    shots.Add((t, shot.Origin.X.Floor(), shot.Origin.Y.Floor()));
                if (shot.Alive && shot.Visible && shot.Origin.X == (x switch { 4464 => 4475, 4720 => 4731, _ => 5060 }))
                {
                    Assert.Equal(x == 5072 ? Direction.RIGHT : Direction.LEFT, shot.Direction);
                    Draw(shot);
                }
            }
            if (t == 50 || t == convert + 6) Draw(body);
            if (press.Motion.Mode == 4 && first == 0) first = t;
            if (body.Motion.Converted) compressed = t;
            if (press.Motion.RequestsImpact) landed = t;
            if (t == 1) Assert.True(body.Visible);
        }
        Assert.Equal((trigger, convert, impact, impactY), (first, compressed, landed, press.Origin.Y.Floor()));
        (int, int, int)[] expected = (cargo, x) switch
        {
            (true, _) => [],
            (_, 4464) => [(119, 4475, 412), (222, 4527, 412)],
            (_, 4720) => [(114, 4731, 380)],
            _ => [(114, 5060, 380)]
        };
        Assert.Equal(expected, shots);
    }

    [Theory]
    [InlineData(446, false, 0, 144, "0B99B57C12620983AEC012F6D02D93479E990D7263C8F84C23698BA3C259DCA0")]
    [InlineData(446, true, 0, 144, "C1A2B3588E304FF469631A23CFF985C311752BE90298EBEDD5116DCE4E086D81")]
    [InlineData(878, false, 0, 144, "56366041D8686CCD92EC8DD71D7F06C58037552F77584B4D0918DB1A72B47FD8")]
    [InlineData(878, true, 0, 144, "AE6C0087868AAA5E79BB20F27F46AC6EE6B4E2719E28AC72C916308E7196B0DF")]
    [InlineData(1230, false, 0, 144, "38F81E2D8C2E6B9F66B3BF9345E3A2A8CC6C5E7316003B0779B8FF6E0E7CBEC3")]
    [InlineData(1230, true, 0, 144, "6A425F2160C71ED8E7F31F0D60F0B584A98067730C47C4F856F863E16D5A6A08")]
    [InlineData(1422, false, 0, 144, "25EBB135519E2217D1D05F29C4E7514D86C45A55F82D9EF21358BD71DBA54294")]
    [InlineData(1422, true, 0, 144, "DB61F2139F210903B340EDCACC20AED574A43295455768F5B47713038FDF0983")]
    [InlineData(1504, false, 0, 144, "3FB47703DCB62B390FF38AF66B108FA63A41046EA7C94FF4049E1EF0FD8D213C")]
    [InlineData(1504, true, 0, 144, "B0F83E9D34F2510308B9D721BFAEA80C8A247F4BDEEA8906B9AEE9C3314B0168")]
    [InlineData(1712, false, 0, 144, "E9FD65105D8962EEAE2A27DCA78CE1A5E26BEE48AB27FE93DB9D9C7C23B3715A")]
    [InlineData(1712, true, 0, 144, "E1523ADB34B50339D8BC5ED4F5366A26ED438D971ECB3C478756E74C184FF006")]
    [InlineData(4464, false, 232, 484, "40B8D96A644968AEAAF0652F4EEC0CA7D59A3DE872A13A170653C987DA1617D6")]
    [InlineData(4464, true, 223, 484, "9D60BAAEA9FE5D079DA62BAED2D335E5BFFF88E9AB7F2DFD2491EA18C00F78B9")]
    [InlineData(4720, false, 195, 485, "30EF378DE336AF5FAB05E45BF08372B71B619482862D826E6A02CBAE4B61A441")]
    [InlineData(4720, true, 185, 485, "261B32971267670CD031F744DD4445332CC9AF11624D8F39393B9C284D17EE56")]
    [InlineData(5072, false, 185, 421, "6B4FBF4D98B023045D1AC14420C5C35F3EA4D58DC37BBCA88B5E56392897E2C6")]
    [InlineData(5072, true, 176, 422, "4984301346BFD918913BF49D98078F6E0E4058F6DC4AB0AE4ED5177E2A3C5A83")]
    public void ChildTrajectoryOnThePackagedConveyors(int x, bool cargo, int press, int release, string expected)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX1(4, 1);
        var layout = stage.Game.World.ForegroundLayout;
        var child = new FactoryChuteMotion((x, press == 0 ? 523 : 265), cargo);
        byte Material(X1TerrainSample sample) =>
            (byte)(layout.GetMapFrom(new Vector(sample.X, sample.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);
        using var buffer = new MemoryStream();
        using var writer = new BinaryWriter(buffer);
        for (int t = 1; t < release; t++)
        {
            child.Advance(x == 5072 ? 5136 : x - 64, Material, _ => t == press);
            writer.Write((byte)child.Phase);
            writer.Write((byte)(child.Origin.X.RawValue >> 8));
            writer.Write((ushort)child.Origin.X.Floor());
            writer.Write((byte)(child.Origin.Y.RawValue >> 8));
            writer.Write((ushort)child.Origin.Y.Floor());
            writer.Write(child.Horizontal);
            writer.Write(child.Upward);
            writer.Write((byte)(child.Palette * 2 | (child.FacingRight ? 64 : 0)));
            writer.Write((byte)(cargo ? 69 : 66));
            writer.Write((byte)child.Frame);
            writer.Write(child.Material);
            writer.Write((ushort)child.Descriptor);
        }
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(buffer.ToArray())));
    }
}
