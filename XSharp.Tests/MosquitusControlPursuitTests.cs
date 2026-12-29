using System.Security.Cryptography;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class MosquitusControlTests
{
    [ProgramFact]
    public void OnlyZeroEntersThePursuitAndLandingDoesNotAdvanceThePose()
    {
        var read = Program();
        foreach (bool zero in new[] { false, true })
        {
            var body = new MosquitusControl();
            for (int i = 0; i < 75; i++) body.AdvanceEntry(Camera, Player, false, () => 0x5E, read);
            body.BeginCombat(Player, 16, false, false, _ => false, (o, _) => (o, 0), () => 0, read);
            body.FinishCombat(true, true, read);
            Assert.Equal(MosquitusPhase.Defeat, body.Phase);
            int seed = 0x275E, sparks = 0;
            byte Random()
            {
                int high = (seed * 3 >> 8) & 255;
                seed = (high << 8) | ((seed + high) & 255);
                return (byte)seed;
            }
            // The room's left wall ends at 2575. The floor starts at
            // 1968. $ED48 measures a 28 by 18 radius with four pixels
            // of reach. Side correction precedes the vertical sample.
            static (Vector, int) Probe(Vector position, Vector velocity)
            {
                int contact = 0;
                if (position.X.Floor() - 28 < 2576)
                {
                    position += (2576 + 28 - position.X.Floor(), 0);
                    contact = 2;
                }
                if (velocity.Y >= 0 && position.Y.Floor() + 18 + 4 >= 1968)
                {
                    position += (0, 1968 - 19 - position.Y.Floor());
                    contact |= 4;
                }
                return (position, contact);
            }
            using var output = new MemoryStream();
            using var writer = new BinaryWriter(output);
            int end = zero ? 294 : 1;
            for (int t = 1; t <= end; t++)
            {
                Random();
                bool common = body.AdvancePursuit(zero, (2610, 1943), Probe, Random, read);
                Assert.Equal(t == end, common);
                Assert.Equal(zero && common, body.ReturningZero);
                if (t == 259) Assert.Equal((2604, 0), (body.Origin.X.Floor(), body.Velocity.X.RawValue));
                if (body.Spark) sparks++;
                writer.Write((byte)(body.Origin.X.RawValue >> 8));
                writer.Write((ushort)body.Origin.X.Floor());
                writer.Write((byte)(body.Origin.Y.RawValue >> 8));
                writer.Write((ushort)body.Origin.Y.Floor());
                writer.Write((byte)body.Flags);
                writer.Write((byte)body.Remaining);
                writer.Write((ushort)body.Script);
                writer.Write((short)(body.Velocity.X.RawValue >> 8));
                writer.Write((short)(-body.Velocity.Y.RawValue >> 8));
                writer.Write((byte)body.Timer);
                writer.Write((byte)body.Pulses);
                writer.Write((byte)body.Escape);
            }
            Assert.Equal(2, body.Escape);
            Assert.Equal(30, body.Timer);
            Assert.Equal(zero ? 73 : 0, sparks);
            if (!zero) continue;
            Assert.Equal(0x71CA, seed);
            Assert.Equal(218, body.Remaining);
            Assert.Equal("7A4AFB1467726F38BF2C9BFE30C625B4E3DBC95FF271CE358139F62B8BD18A66",
                Convert.ToHexString(SHA256.HashData(output.ToArray())));
        }
    }
}
