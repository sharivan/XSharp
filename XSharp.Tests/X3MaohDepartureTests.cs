using System.Security.Cryptography;
using XSharp.Bosses.X3;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using Xunit;
using static XSharp.Bosses.X3.MaohDepartureControl;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3MaohDepartureTests
{
    [MacRoomFact]
    public void TheFixedActorsDialogueIsIndependentOfTheMacScript()
    {
        using var text = typeof(X3EnemiesModule).Assembly.GetManifestResourceStream("Objects/X3/MaohExit.bin");
        Assert.NotNull(text);
        Assert.Equal(190, text.Length);
        Assert.Equal("1019f87331596864bbdd47249873cbb90a27238cd0786aabdc13406d43e8e98b",
            Convert.ToHexStringLower(SHA256.HashData(text)));
    }

    [MacRoomFact]
    public void TheFixedSlotChoosesTheOppositeSideAndWaitsForTextBeforeLeaving()
    {
        using var bank = typeof(X3EnemiesModule).Assembly.GetManifestResourceStream("Objects/X3/ZeroBody.bin")!;
        var script = new byte[0x3FD0E8 - Scripts];
        bank.Seek(-script.Length, SeekOrigin.End);
        bank.ReadExactly(script);
        int Read(int address, bool one) => one ? script[address - Scripts]
            : System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(script.AsSpan(address - Scripts));
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(0, 2);
        var marker = Assert.Single(stage.Game.Entities.OfType<MaohStage>());
        Assert.Equal((6784, 384), (marker.Origin.X.Floor(), marker.Origin.Y.Floor()));
        Assert.False(marker.Alive);
        foreach (int x in new[] { 32, 127, 128, 224 })
        {
            var actor = new MaohDepartureControl();
            int resume = x == 127 ? 24 : 390;
            var messages = new List<int>();
            var sounds = new List<(int, int)>();
            int height = 0;
            for (int t = 1; t <= resume + 85; t++)
            {
                actor.Advance(stage.Game.World.ForegroundLayout, (6784, 256), 6784 + x,
                    t >= 24 && t < resume, t % 3 != 0, Read);
                if (actor.RequestMessage) messages.Add(t);
                if (actor.Cue != 0) sounds.Add((t, actor.Cue));
                Assert.Equal(x >= 128, actor.Right);
                Assert.Equal(6784 + x + (actor.Right ? -48 : 48), actor.Origin.X.Floor());
                Step expected = t switch
                {
                    < 15 => Step.Drop,
                    < 23 => Step.Land,
                    _ when t < resume => Step.Talk,
                    _ when t < resume + 60 => Step.Stand,
                    _ when t < resume + 68 => Step.Prepare,
                    _ when t < resume + 84 => Step.Beam,
                    _ when t == resume + 84 => Step.Leave,
                    _ => Step.Done
                };
                Assert.True(expected == actor.Phase, $"X={x}, t={t}, expected {expected}, actual {actor.Phase} at {actor.Origin}");
                if (t is >= 15 and <= 22)
                    Assert.Equal(new byte[] { 61, 61, 66, 65, 64, 63, 62, 0 }[t - 15], actor.Image);
                if (t == 15) height = actor.Origin.Y.RawValue >> 8;
                if (t == 23) Assert.Equal(60, actor.Wait);
                if (t is >= 15 && t <= resume + 68)
                    Assert.Equal((375 << 8) + 20, actor.Origin.Y.RawValue >> 8);
                if (t > resume + 68 && t <= resume + 84)
                    Assert.Equal(height - (t - resume - 68) * 2726, actor.Origin.Y.RawValue >> 8);
                Assert.Equal(t < resume + 83, actor.Submitted);
            }
            Assert.Equal([23], messages);
            Assert.Equal([(1, 0x10), (resume + 60, 0x11), (resume + 68, 0x10)], sounds);
        }
    }
}
