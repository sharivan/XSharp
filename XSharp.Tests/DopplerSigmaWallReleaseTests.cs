using System.Security.Cryptography;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaLayerTests
{
    private sealed record ReleaseSample(int Release, int Last, int Routine, int Checks, string Geometry);

    public static IEnumerable<object[]> WallChargeReleases()
    {
        for (int edge = 183; edge <= 209; edge++)
        {
            yield return [edge, true];
            if (edge is 183 or 187 or 188 or 200 or 201 or 208 or 209)
                yield return [edge, false];
        }
    }

    [FinalRoom]
    [MemberData(nameof(WallChargeReleases))]
    public void FirstLandingUsesTheMuzzleAndTheFirstInclusiveReceiver(int edge, bool slots)
    {
        var expected = Assert.Single(Read<ReleaseSample[]>("wall"), s => s.Release == edge);
        using var stage = new PackagedStage(slots, nativeCameraBounds: true);
        var game = stage.Game;
        var body = CapturedFight(stage, 11, 0);
        var player = game.Player;
        // The CPU branch starts after the opening. These registers differ
        // from the replay, as does the first full-pixel X coordinate.
        player.Origin = (1857, 2735);
        player.AlignX3LogicClock(0);
        player.AlignX3TaskClock(0);
        game.RNG.UpdateSeed(0);
        var parts = game.Entities.OfType<DopplerSigmaPart>().Where(p => p.Alive).ToArray();
        Entity[] receivers = [body, .. new byte[] { 4, 0, 2 }.Select(k => Assert.Single(parts, p => p.Kind == k))];
        using var stream = new MemoryStream();
        using var trace = new BinaryWriter(stream);
        NativeX3Buster? shot = null;
        DopplerSigmaShot? missile = null;
        int count = 0, owner = -1;
        int end = expected.Routine is 4 or 8 ? expected.Last : edge + 14;
        for (int t = 1; t <= end; t++)
        {
            var input = WallRoute(t, 0) & ~Keys.SHOT;
            stage.Tick(t < edge ? input | Keys.SHOT : input);
            Assert.Equal(11, player.Health.Floor());
            Assert.Equal(t == end && expected.Routine == 8 ? 30 : 32, body.Health.Floor());
            if (t == 183) Assert.Equal(Direction.LEFT, player.Direction);
            if (t == 184 && edge > 183) Assert.Equal(Direction.RIGHT, player.Direction);
            if (t < edge) continue;
            if (t == edge)
            {
                shot = Assert.Single(game.Entities.OfType<NativeX3Buster>(), b => b.Alive && b.WeaponId == 3);
                Assert.Equal(edge == 183 ? Direction.LEFT : Direction.RIGHT, shot.Direction);
                if (edge == 183)
                {
                    missile = Assert.Single(game.Entities.OfType<DopplerSigmaShot>(), s => s.Alive && s.Kind == 6);
                    Assert.Equal(1, missile.Health.Floor());
                }
                continue;
            }
            if (edge == 183)
            {
                // The shot faces the periodic missile on the last leftward
                // release. It passes through the kill and leaves the room.
                Assert.Equal(t == 184, missile!.Alive);
                if (t == 184)
                {
                    Assert.Equal((1812, 2625), (missile.Origin.X.Floor(), missile.Origin.Y.Floor()));
                    Assert.Equal(0, missile.Health.Floor());
                    Assert.True(shot!.OriginalState.CanDamage);
                }
                if (t == 193) Assert.True(shot!.OriginalState is { Routine: 8, State: 4 });
                if (t >= 194) Assert.False(shot!.Alive);
            }
            if (t > expected.Last) continue;
            Assert.True(shot!.Alive);
            Assert.Equal(0xB867, shot.OriginalState.HitboxAddress);
            var bullet = shot.Hitbox.RoundOriginToFloor();
            for (int i = 0; i < receivers.Length; i++)
            {
                var box = receivers[i].Hitbox.RoundOriginToFloor();
                int dx = System.Math.Max((bullet.Left - box.Right).Floor(), (box.Left - bullet.Right).Floor());
                int dy = System.Math.Max((bullet.Top - box.Bottom).Floor(), (box.Top - bullet.Bottom).Floor());
                bool hit = X3BusterControl.Intersects(box, bullet);
                Assert.Equal(dx <= 0 && dy <= 0, hit);
                trace.Write((byte)t);
                trace.Write((byte)i);
                trace.Write((ushort)shot.Origin.X.Floor());
                trace.Write((ushort)shot.Origin.Y.Floor());
                trace.Write((short)dx);
                trace.Write((short)dy);
                trace.Write(hit);
                count++;
                if (!hit) continue;
                Assert.Equal(end, t);
                owner = i;
                break;
            }
            if (t < end || expected.Routine == 2)
                Assert.Equal(edge == 183 && t == 184 ? 6 : 2, shot.OriginalState.Routine);
        }
        Assert.Equal(expected.Routine switch { 8 => 0, 4 => 3, _ => -1 }, owner);
        if (expected.Routine == 0)
            Assert.False(shot!.Alive);
        else
            Assert.Equal(expected.Routine, shot!.OriginalState.Routine);
        Assert.Equal(expected.Checks, count);
        Assert.Equal(expected.Geometry, Convert.ToHexString(SHA256.HashData(stream.ToArray())));
    }
}
