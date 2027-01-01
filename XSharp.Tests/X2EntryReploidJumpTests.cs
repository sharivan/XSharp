using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2EntryReploidJumpTests
{
    [Theory]
    [InlineData(643)]
    [InlineData(644)]
    [InlineData(645)]
    public void TheEarlyActorPassFollowsTheBodyFromReleaseThroughTheJumpSequence(int playerX)
    {
        var player = new X2PlayerDispatchState { Descriptor20 = 0xA153, Flags11 = 66,
            Motion = new X2PlayerDispatchMotion { XRaw = playerX << 8, YRaw = 790 << 8 } };
        var clock = new X2NormalGameplayClock(new(), new(), new(), [64, 128, 32, 8, 4, 1],
            0, 0, 0, player, 520, 700, 0, 0);
        var body = new HangedReploidMotion((643, 924));
        var actors = new X2EntryActors(new byte[8192]);
        actors.Place(new(0, 0x11, 0, 643, 924, 0xFA0C));
        var actor = Assert.IsType<X2EntryReploid>(actors[0]);
        Span<int> handlers = stackalloc int[1];
        var commands = new Queue<byte>();
        static byte Tile(ushort x, ushort y) => y >= 944 ? (byte)0x3B : (byte)0;
        ulong occupied = 0;
        Assert.Equal(1, actors.Visit(clock, Tile, ref occupied, handlers, commands, 0));
        var requests = new List<byte>();
        for (int visit = 0; visit < 240; ++visit)
        {
            byte cue = body.Advance(playerX, at => (CollisionData)Tile((ushort)at.X.Floor(), (ushort)at.Y.Floor()));
            if (cue != 0) requests.Add(cue);
            Assert.Equal(1, actors.Visit(clock, Tile, ref occupied, handlers, commands, 0));
            if (actor.Support.HasValue) actor.VisitSupport(clock);
            Assert.False(actor.Retiring);
            if (cue != 0) Assert.Equal(cue, commands.Dequeue());
            Assert.Empty(commands);
            Assert.Equal(body.Facing == Direction.RIGHT, (actor.Body!.Value.Flags & 64) != 0);
            Assert.Equal(body.State, actor.Action);
            Assert.Equal(body.Step, actor.Step);
            Assert.Equal(body.Origin.X.RawValue >> 8, actor.XRaw);
            Assert.Equal(body.Origin.Y.RawValue >> 8, actor.YRaw);
            Assert.Equal(new X2PlayerAnimationState(body.Animation.Remaining, body.Animation.Flags,
                (byte)(body.Animation.Frame | 128), (ushort)body.Animation.ScriptAddress), actor.Pose);
        }
        Assert.Equal(new byte[] { 8, 9, 8, 9, 8, 9 }, requests);
        Assert.Equal(0UL, occupied);
    }
}
