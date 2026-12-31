using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ZeroBusterControlTests
{
    private sealed record Capture(Sweep[] Sweeps, string Muzzles);
    private sealed record Sweep(int Age, bool Right, byte Contact, int Count, string Sha);

    private static Capture Read([CallerFilePath] string file = "")
    {
        var path = Path.Combine(Path.GetDirectoryName(file)!, "..", "docs", "parity", "cloud-reviews",
            "b447-zero-buster.json");
        return JsonSerializer.Deserialize<Capture>(File.ReadAllBytes(path),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })!;
    }

    [Fact]
    public void EveryPilotImageUsesTheNativeMuzzleOrRejectsTheShot()
    {
        using var data = new MemoryStream();
        using var writer = new BinaryWriter(data);
        for (int image = 0; image < 120; image++)
        foreach (bool right in new[] { false, true })
        {
            bool emits = X3BusterControl.TryGunOrigin((2249, 1167), (byte)(image | 128), right,
                out var origin, zero: true);
            writer.Write(emits);
            writer.Write((ushort)origin.X.Floor());
            writer.Write((ushort)origin.Y.Floor());
        }
        Assert.Equal(Read().Muzzles, Convert.ToHexString(SHA256.HashData(data.ToArray())));
    }

    [Fact]
    public void BothSlotsFollowTheSamePlayerThroughLaunchFlightAndContact()
    {
        var reference = Read().Sweeps;
        Assert.Equal(20, reference.Length);
        foreach (var sweep in reference) Compare(sweep);
    }

    private static void Compare(Sweep sweep)
    {
        Vector player = (2249, 1167);
        var first = new X3BusterControl();
        var second = new X3BusterControl();
        bool pair = sweep.Age > 140;
        bool half = sweep.Age is 25 or 152;
        int count = 0;
        var text = new StringBuilder();
        for (int n = 0; n < 48; n++)
        {
            byte pose = !pair ? (byte)49 : n <= 7 ? (byte)84 : n <= 23 ? (byte)85 : n == 24 ? (byte)89 : (byte)90;
            Visit(first, 0, n, pair ? 7 : 0, half ? (byte)1 : (byte)3, pose);
            if (pair) Visit(second, 1, n, 24, 3, pose);
        }
        Assert.False(first.Alive || second.Alive);
        Assert.Equal(sweep.Count, count);
        Assert.Equal((sweep.Age, sweep.Right, sweep.Contact, sweep.Sha),
            (sweep.Age, sweep.Right, sweep.Contact, Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(text.ToString())))));

        void Visit(X3BusterControl shot, int slot, int n, int birth, byte id, byte pose)
        {
            if (n == birth)
            {
                Assert.True(X3BusterControl.TryGunOrigin(player, pose, sweep.Right, out var gun, zero: true));
                shot.Initialize(id, sweep.Right, gun, null, zero: true);
            }
            else if (shot.Alive)
            {
                if (n == 10)
                {
                    if (sweep.Contact == 4) Assert.True(shot.Reflect());
                    else if (sweep.Contact != 0) shot.Hit(sweep.Contact == 6, shot.Origin);
                }
                shot.Step(player, pose, 2121, 1024);
            }
            if (!shot.Alive) return;
            var state = shot.OriginalState;
            Vector offset = shot.Origin - player;
            int[] sample = [n, slot, id, state.Routine, state.State, state.Substate,
                offset.X.Floor(), offset.Y.Floor(), state.AnimationRemaining, state.AnimationFlags,
                state.AnimationFrame, state.AnimationScript,
                state.HitboxAddress == 0xB7FB ? 0 : state.HitboxAddress, shot.DrawRequested ? 1 : 0];
            text.AppendJoin(',', sample).Append('\n');
            count++;
        }
    }
}
