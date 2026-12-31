using System.Security.Cryptography;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3MaohDoorTests
{
    [MacRoomFact]
    public void TheLastDoorHandsOffToTheAutomaticWalkBeforeTheGiantRises() => CheckEntrance(true);

    [MacRoomFact]
    public void TheAutomaticWalkAlsoWorksWithUnrestrictedObjectSlots() => CheckEntrance(false);

    private static void CheckEntrance(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true) { IncludePlayerBanks = true };
        stage.LoadX3(0, 2);
        var game = stage.Game;
        var x = game.Player;
        for (int wait = 0; wait < 450 && !x.Alive; ++wait)
            stage.Tick();
        Assert.True(x.Alive);
        var plane = Assert.Single(game.Entities.OfType<ParallaxPlane>());
        var room = Assert.Single(game.Entities.OfType<MaohStage>());
        Assert.False(room.Alive);
        using var positions = new MemoryStream();
        using var camera = new MemoryStream();
        using var p = new BinaryWriter(positions);
        using var c = new BinaryWriter(camera);
        // $04:9216 has already run one downward step when the host
        // publishes the living player. Follow the same input from here.
        for (int t = 3; t <= 1034; t++)
        {
            Keys held = t < 480 ? Keys.RIGHT : Keys.NONE;
            if (t is >= 60 and < 225 && (t - 60) % 25 < 23)
                held |= Keys.JUMP;
            if (t is >= 809 and <= 938) stage.TickAndRender(held);
            else stage.Tick(held);
            p.Write(x.Origin.X.RawValue >> 8);
            p.Write(x.Origin.Y.RawValue >> 8);
            c.Write(game.WorldCameraLeftTop.X.Floor());
            c.Write(game.WorldCameraLeftTop.Y.Floor());
            if (x.CrossingBossDoor)
                Assert.True(plane.BackgroundDarkness == 0 && !plane.ControlsBackground,
                    $"Door darkened on {t}, X {x.Origin}, camera {game.Camera.LeftTop}, level {plane.BackgroundDarkness}.");
            if (t is 405 or 486) Assert.True(x.CrossingBossDoor && room.Alive);
            if (t is >= 487 and < 1034)
            {
                Assert.True(game.BossBattle && game.BossIntroducing && x.InputLocked && !x.CrossingBossDoor,
                    $"Wrong owner at {t}, X {x.Origin}, camera {game.Camera.LeftTop}.");
                Assert.Equal(t >= 620, room.UsesBossPlane);
                Assert.Equal(t >= 809, room.RoomReady);
                Assert.Equal(t is < 488 or >= 491 ? 376 : 0, x.Velocity.X.RawValue >> 8);
            }
            if (t is >= 487 and <= 491) Assert.Equal(6683 << 8, x.Origin.X.RawValue >> 8);
            if (t is >= 647) Assert.Equal((6912 << 8) + 32, x.Origin.X.RawValue >> 8);
            if (t is >= 809 and <= 967)
                Assert.Equal(1136 + System.Math.Max(0, t - 810), plane.BackgroundCameraPosition.Y.Floor());
        }

        // CPU receipts in tools/parity/test_x3_maoh_approach.py.
        Assert.Equal("a9d727d1e49800bddc0663c4f5ee56fb6193f2d014c47044fc914e49bf1a6e5c",
            Convert.ToHexStringLower(SHA256.HashData(positions.ToArray())));
        Assert.Equal("fd9edcd9a018de6c4d2592f57d8daa01e3afe46476cf320040a7e3a4ec578856",
            Convert.ToHexStringLower(SHA256.HashData(camera.ToArray())));
        Assert.False(game.BossIntroducing || x.InputLocked || x.Invincible);
        Assert.True(game.BossBattle);
        // Start the same attack as native_x3_maoh_floor.controls. Other
        // seeds can knock X away before the leftward jump.
        game.RNG.UpdateSeed(0x5034);
        var bounds = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
        Assert.Equal((6656, 6912), (bounds.EffectiveBounds.MinX, bounds.EffectiveBounds.MaxX));
        for (int t = 1035; t <= 1075; ++t)
        {
            var input = t < 1065 ? Keys.NONE : Keys.JUMP;
            if (t >= 1065 && x.Origin.X.Floor() > 6911) input |= Keys.LEFT;
            stage.Tick(input);
            Assert.Equal((6784, 6912), (bounds.EffectiveBounds.MinX, bounds.EffectiveBounds.MaxX));
            Assert.Equal((t >= 1066 ? 6656 : 6784, 6912), (bounds.RequestedBounds.MinX, bounds.RequestedBounds.MaxX));
            Assert.Equal(6784, game.Camera.Left.Floor());
            Assert.Equal(3648, plane.BackgroundCameraPosition.X.Floor());
        }
        Assert.Equal((1769128, 88048), (x.Origin.X.RawValue >> 8, x.Origin.Y.RawValue >> 8));
    }
}
