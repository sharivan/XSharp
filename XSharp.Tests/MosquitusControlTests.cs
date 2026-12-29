using System.Security.Cryptography;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class MosquitusControlTests
{
    private sealed class ProgramFact : FactAttribute
    {
        public ProgramFact()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Requires the private X3 USA program.";
        }
    }

    private static Func<int, bool, int> Program()
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        int header = image.Length & 32767;
        return (address, single) =>
        {
            int offset = header + (address >> 16 & 127) * 32768 + (address & 32767);
            return single ? image[offset] : image[offset] | image[offset + 1] << 8;
        };
    }

    private static readonly Vector Camera = (2560, 1792);
    private static readonly Vector Player = (2610, 1951);

    private static void WriteBody(BinaryWriter writer, MosquitusControl body)
    {
        writer.Write((byte)body.Phase);
        writer.Write((byte)body.Action);
        writer.Write((byte)body.Step);
        writer.Write((byte)(body.Origin.X.RawValue >> 8));
        writer.Write((ushort)body.Origin.X.Floor());
        writer.Write((byte)(body.Origin.Y.RawValue >> 8));
        writer.Write((ushort)body.Origin.Y.Floor());
        writer.Write((byte)body.Flags);
        writer.Write((byte)(body.FacingRight ? 0x69 : 0x29));
        writer.Write((byte)body.Remaining);
        writer.Write((ushort)body.Script);
        writer.Write((byte)body.Image);
        writer.Write((short)(body.Velocity.X.RawValue >> 8));
        writer.Write((short)(-body.Velocity.Y.RawValue >> 8));
        writer.Write((byte)body.VerticalChange);
        writer.Write((byte)body.HorizontalChange);
        writer.Write((byte)body.Steering);
        writer.Write((byte)body.Latch);
        writer.Write((byte)body.Timer);
        writer.Write((byte)body.Pulses);
        writer.Write((byte)body.Escape);
        writer.Write((byte)body.Window);
        writer.Write((byte)body.HeldType);
    }

    [ProgramFact]
    public void EntryAndCaptureMatchTheActiveRoomIncludingSubpixelsAndTheDrainClock()
    {
        var read = Program();
        var body = new MosquitusControl();
        using var output = new MemoryStream();
        using var writer = new BinaryWriter(output);
        var pulses = new List<int>();
        int hp = 16;
        bool Contact(Vector position) =>
            System.Math.Abs(position.X.Floor() - Player.X.Floor()) < 34 &&
            System.Math.Abs(position.Y.Floor() - (Player.Y.Floor() - 1)) < 32;
        for (int t = 1; t <= 452; t++)
        {
            if (body.Phase == MosquitusPhase.Entry)
            {
                Assert.Equal(t >= 32, body.AdvanceEntry(Camera, Player, false, () => 0x5E, read));
                Assert.Equal(t == 1, body.Lock);
                Assert.Equal(t == 32, body.SpawnHelper);
                Assert.Equal(t == 75, body.Release);
            }
            else
            {
                body.BeginCombat(Player, hp, false, false, Contact, (o, _) => (o, 0), () => 0, read);
                if (body.Drain != 0)
                {
                    hp -= body.Drain;
                    pulses.Add(t);
                }
                body.FinishCombat(false, false, read);
            }
            if (t >= 32) WriteBody(writer, body);
            if (t == 75) Assert.Equal("C7C4317467FAE209C8F411A9C2DB720B44DAC2544C6DCED7E0A2A62577DD80E8",
                Convert.ToHexString(SHA256.HashData(output.ToArray())));
            if (t == 166) Assert.Equal("D2384E9BACA7C7885F49A5B3EBAB350B50E9FC9F93DDF899993E9E8C96D7EC9F",
                Convert.ToHexString(SHA256.HashData(output.ToArray())));
        }
        Assert.Equal(new[] { 183, 272, 362, 452 }, pulses);
        Assert.True(body.Release);
        Assert.Equal(6, body.Action);
        Assert.False(body.Captured);
        Assert.Equal("768AFCEDE5EDFAD00E1B4F0C3233EBE2B8671C83F50EF7724557C0DA32A5A837",
            Convert.ToHexString(SHA256.HashData(output.ToArray())));
    }

    [ProgramFact]
    public void TheThirtyVisitEscapeWindowCountsNewInputsAndDoesNotAccumulateFailedWindows()
    {
        var read = Program();
        var body = new MosquitusControl();
        Assert.False(body.AdvanceEntry(Camera, Player, true, () => 0, read));
        Assert.False(body.Lock);
        Assert.Equal(0, body.Action);
        for (int i = 0; i < 75; i++) body.AdvanceEntry(Camera, Player, false, () => 0x5E, read);
        for (int i = 0; i < 150 && !body.Captured; i++)
        {
            body.BeginCombat(Player, 32, false, false, _ => true, (o, _) => (o, 0), () => 0, read);
            body.FinishCombat(false, false, read);
        }
        Assert.True(body.Captured);
        for (int i = 0; i < 60; i++)
        {
            body.BeginCombat(Player, 32, i % 30 < (i < 30 ? 7 : 8), false, _ => true, (o, _) => (o, 0), () => 0, read);
            body.FinishCombat(false, false, read);
            Assert.Equal(i < 59, body.Captured);
            if (i == 29) Assert.Equal((0, 30), (body.Escape, body.Window));
        }
        Assert.True(body.Release);
    }
}
