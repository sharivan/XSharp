using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1DRexStageTests
{
    private static DRexRoom Enter(PackagedStage stage)
    {
        stage.LoadX1(11, 5, levelTest: true);
        var game = stage.Game;
        var room = Assert.IsType<DRexRoom>(game.Boss);
        for (int t = 0; t < 330; t++) stage.Tick();
        for (int t = 0; t < 900 && !room.Alive; t++)
        {
            game.Player.Invincible = true;
            stage.Tick(Keys.RIGHT);
        }
        Assert.True(room.Alive);
        Assert.Equal(new Vector(4352, 512), game.Camera.LeftTop);
        return room;
    }

    [Fact]
    public void FortressTracksFollowAlignmentAndHealthRelease()
    {
        using var stage = new PackagedStage(false);
        var room = Enter(stage);
        var audio = stage.Game.GetSoundChannelByIndex(3);
        long before = audio.PlaybackRevision;
        var requests = new List<(int, OriginalGame, byte)>();
        int t = 0;
        stage.Game.NativeMusicRequested += (game, cue) => requests.Add((t, game, cue));
        for (t = 1; t <= 248; t++)
        {
            stage.Tick();
            int expected = t switch { < 35 => 0, < 242 => 1, _ => 2 };
            Assert.Equal(expected, requests.Count);
            Assert.Equal(before + expected, audio.PlaybackRevision);
            if (t == 35)
            {
                Assert.Equal(LowerAction.Align, room.Platform.Action);
                Assert.Equal(40, room.Platform.Ticks);
            }
            if (t == 241) Assert.True(room.Platform.Filling);
            if (t == 242)
            {
                Assert.Equal(LowerAction.Pause, room.Platform.Action);
                Assert.Equal(32, room.Platform.Health);
                Assert.False(stage.Game.Player.InputLocked);
            }
        }
        Assert.Equal([(35, OriginalGame.X1, (byte)0x23), (242, OriginalGame.X1, (byte)0x24)], requests);
    }

    [Fact]
    public void JawAppearsAfterSetupAndCoversLowTerrainAtRest()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        var room = Enter(stage);
        for (int t = 0; t <= 245; t++)
        {
            if (t > 0) stage.Tick();
            Assert.True(room.ControlsBackground);
            Assert.Equal(t >= 34, room.BackgroundVisible);
            if (t < 34)
                Assert.Equal(new Vector(t < 17 ? 722 : 978, 408 - t % 17 * 16), room.BackgroundCameraPosition);
            if (t == 34) Assert.Equal(new Vector(978, 152), room.BackgroundCameraPosition);
            if (t == 35) Assert.Equal(new Vector(530, 176), room.BackgroundCameraPosition);
            if (t >= 200) Assert.Equal(new Vector(530, -1), room.BackgroundCameraPosition);
        }

        // At rest the third BG2 scene carries 3,276 opaque pixels, all on
        // the high plane and above low BG1. A two-scene repeat loses them.
        var game = stage.Game;
        var scroll = XSharp.Engine.World.BackgroundLayout.FindScroll();
        Assert.Same(room, scroll);
        Assert.False(scroll.RepeatHorizontally);
        var layout = game.World.BackgroundLayout;
        int ink = 0;
        for (int y = 0; y < 256; y += 8)
        for (int x = 512; x < 1024; x += 8)
        {
            var tile = layout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?[y / 8 % 2, x / 8 % 2];
            if (tile?.Tile == null) continue;
            int opaque = tile.Tile.Data.Count(index => index != 0);
            if (opaque == 0) continue;
            Assert.True(tile.UpLayer);
            Assert.Equal(5, tile.Palette);
            ink += opaque;
        }
        Assert.Equal(3276, ink);
        Assert.Equal(new[] { BaseEngine.LowerPass.Bg2Low, BaseEngine.LowerPass.Obj0,
            BaseEngine.LowerPass.Bg1Low, BaseEngine.LowerPass.Obj1, BaseEngine.LowerPass.Bg2High },
            BaseEngine.LowerPasses(scroll.UpperBackgroundOverTerrain).ToArray());
    }
}
