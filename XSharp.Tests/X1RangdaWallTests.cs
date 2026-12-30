using Moq;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1RangdaWallTests
{
    [Fact]
    public void TheIntegerClampDoesNotReplaceTheLargerWallProbe()
    {
        // Probe both sides of the inclusive bounds on the original scan 181.
        foreach (bool east in new[] { false, true })
        foreach (bool floor in new[] { false, true })
        foreach (int y in new[] { 103, 206, 207, 216 })
        foreach (int dx in new[] { -1, 0, 1 })
        {
            int edge = east ? 5339 : 5155;
            var wall = new Vector(east ? 5355 : 5139, 103);
            var side = east ? Direction.RIGHT : Direction.LEFT;
            int px = edge + dx;
            var (offset, flags) = RangdaWall.Contact(wall, east, px, floor, Consts.HITBOX + new Vector(px, y));
            bool clamped = east ? dx >= 0 : dx <= 0;
            Assert.Equal(clamped ? edge + (floor ? 0 : east ? 1 : -1) : px, px + offset);
            Assert.Equal(clamped ? side : Direction.NONE, flags.BlockingSides);
            Assert.Equal(y <= 206 ? side : Direction.NONE, flags.WallJumpSide);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ClosingEdgeCarriesXAndProvidesAWallJump(bool east)
    {
        using var level = new PackagedStage(originalSlots: true, keepFrames: true);
        level.LoadX1(10, 3);
        var game = level.Game;
        for (int t = 0; t < 2600; t++)
        {
            level.Tick(game.BossBattle ? Keys.NONE : Keys.RIGHT);
            if (game.Player is { Alive: true } player) player.GodMode = true;
            if (game.Entities.OfType<RangdaWall>().Count(w => w.Alive) == 2) break;
        }
        var room = Assert.IsType<RangdaRoom>(game.Boss);
        var x = game.Player;
        Assert.Equal(RangdaRoom.Stage.Closing, room.Phase);
        var walls = game.Entities.OfType<RangdaWall>().Where(w => w.Alive).OrderBy(w => w.Origin.X.Floor()).ToArray();
        Assert.Equal(2, walls.Length);
        var wall = walls[east ? 1 : 0];
        var toward = east ? Keys.RIGHT : Keys.LEFT;
        int side = east ? -1 : 1;
        for (int t = 0; t < 4; t++) level.Tick();
        x.Origin = (wall.Origin.X + side * 16, wall.Origin.Y - 16);
        x.Velocity = (0, 2);
        bool behind = false, front = false;
        int slides = 0, jumps = 0;
        bool pressed = false;
        foreach (var actor in walls)
        {
            var pose = actor.CurrentAnimation;
            var frame = actor.SpriteSheet.GetFrameSequence(pose.FrameSequenceName)[pose.CurrentFrame];
            var image = Assert.IsType<LevelReaderTests.MemoryTexture>(frame.Texture);
            // Group $9B image $1C stacks eleven copies of tile $02.
            // Mask the extra low bits in the RGB expansion on the atlas.
            Assert.Equal((16, 176), (image.Width, image.Height));
            for (int row = 0; row < 11; row++)
            {
                uint Pixel(int column) => BitConverter.ToUInt32(image.Bytes, row * 16 * image.Pitch + 4 * column) & 0xFFF8F8F8;
                Assert.Equal(0xFF607890u, Pixel(0));
                Assert.Equal(0xFF283048u, Pixel(7));
                Assert.Equal(0xFFE0E8F0u, Pixel(14));
            }
            Assert.Equal(actor == walls[1], pose.Mirrored ||
                actor.MirrorAnimationFromDirection && actor.Direction != actor.DefaultDirection);
        }
        for (int t = 0; t < 18; t++)
        {
            Keys input = toward;
            if (slides >= 3 && !pressed) { input |= Keys.JUMP; pressed = true; }
            level.TickAndRender(input);
            foreach (var actor in walls)
            {
                var animation = actor.CurrentAnimation;
                var texture = actor.SpriteSheet.GetFrameSequence(animation.FrameSequenceName)[animation.CurrentFrame].Texture;
                Assert.Single(Mock.Get(game).Invocations, c => c.Method.Name == nameof(BaseEngine.RenderSprite)
                    && ReferenceEquals(c.Arguments[0], texture));
                var xOffset = actor.Origin.X.Floor() - room.RoomLeft;
                bool covered = actor == walls[0] ? xOffset >= 24 : xOffset <= 231;
                Assert.Equal(covered ? 1 : 0, actor.Layer);
                Assert.Equal((byte?)(covered ? 3 : 2), actor.OriginalObjectPriority);
                front |= covered;
                behind |= !covered;
            }
            if (x.WallSliding) slides++;
            if (x.WallJumping) jumps++;
            if (t == 0)
            {
                Assert.Equal(wall.Origin.X.Floor() + side * 15, x.Origin.X.Floor());
                Assert.Equal(east ? Direction.RIGHT : Direction.LEFT, wall.GetPlayerSolidContact(x).WallJumpSide);
            }
        }
        Assert.True(behind && front);
        Assert.True(slides >= 3);
        Assert.True(jumps > 0);
    }
}
