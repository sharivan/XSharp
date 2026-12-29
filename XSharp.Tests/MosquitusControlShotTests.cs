using System.Security.Cryptography;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class MosquitusControlTests
{
    // test_x3_mosquitus_projectiles.py runs $00:DC59 and reads the first
    // $1318 row after every visit. The sprite upload flag is not a pose.
    private static void WriteShot(BinaryWriter writer, MosquitusShotControl shot)
    {
        writer.Write((byte)(shot.Retiring ? 4 : 2));
        writer.Write((byte)shot.Step);
        writer.Write((byte)(shot.Origin.X.RawValue >> 8));
        writer.Write((ushort)shot.Origin.X.Floor());
        writer.Write((byte)(shot.Origin.Y.RawValue >> 8));
        writer.Write((ushort)shot.Origin.Y.Floor());
        writer.Write((byte)shot.Flags);
        writer.Write((byte)shot.Remaining);
        writer.Write((ushort)shot.Script);
        writer.Write((byte)shot.Image);
        if (shot.Kind == MosquitusAttack.Returning)
        {
            writer.Write((short)(shot.Velocity.X.RawValue >> 8));
            writer.Write((short)(-shot.Velocity.Y.RawValue >> 8));
        }
        writer.Write((byte)shot.Timer);
        writer.Write((byte)(shot.Kind == MosquitusAttack.Returning ? shot.Angle : shot.CellType));
    }

    [ProgramFact]
    public void TheOutboundShotTurnsAfterContactAndTheReturnSteersBeforeMoving()
    {
        var read = Program();
        Vector owner = (2687, 1856);
        static (Vector, int) Probe(Vector position, Vector velocity)
        {
            int flags = 0;
            if (position.X.Floor() - 8 < 2576)
            {
                position += (2584 - position.X.Floor(), 0);
                flags = 2;
            }
            if (velocity.Y >= 0 && position.Y.Floor() + 8 + 4 >= 1968)
            {
                position += (0, 1959 - position.Y.Floor());
                flags |= 4;
            }
            return (position, flags);
        }

        foreach (var (right, turn, done, digest) in new[]
        {
            (false, 38, 58, "F214CBC7B777FA888AE1FD4DCCA8265B8B7000C203A5E8DCDC1C261CFDD60C0D"),
            (true, 73, 128, "14C1DFC55577E954B564CA76A8A580243133E23244FF6FE7949DEAA160724A1A")
        })
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            var shot = new MosquitusShotControl();
            shot.Start(owner, default, MosquitusAttack.Returning, right, 7, 0, read);
            WriteShot(writer, shot);
            for (int visit = 2; visit <= done; visit++)
            {
                bool result = shot.Fly((right ? 2800 : 2588, 1916), owner, Probe,
                    _ => false, p => System.Math.Abs(p.X.Floor() - 2687) <= 36 &&
                        System.Math.Abs(p.Y.Floor() - 1856) <= 26, read);
                WriteShot(writer, shot);
                Assert.Equal(visit >= turn, shot.Returning);
                Assert.Equal(visit == done, result);
            }
            Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
        }
    }

    [ProgramFact]
    public void EachFloorProgramRestoresTheCellAtItsOwnLastMarker()
    {
        var read = Program();
        foreach (var (kind, done, digest) in new[]
        {
            (MosquitusAttack.FirstPair, 511, "119E4CCE634E6BE280BD6E2E480BD83BB89CAB5F181D71D45F7E18F6FA448C77"),
            (MosquitusAttack.SecondPair, 2111, "42DE307D15777B3597748C6A2C2B46F9603DA336EE3B4B6EDB1D663119831717"),
            (MosquitusAttack.ThirdPair, 410, "CE818EF01AD6846523121D0B80F721EC8C712D900EB57588649137C274A4892A")
        })
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            var shot = new MosquitusShotControl();
            shot.Start((2752, 1968), default, kind, false, 0, 3, read);
            WriteShot(writer, shot);
            for (int visit = 2; visit <= done; visit++)
            {
                shot.AdvanceCell(read);
                WriteShot(writer, shot);
                Assert.Equal(kind == MosquitusAttack.ThirdPair && visit is 146 or 402, shot.CreateDrops);
                Assert.Equal(visit == done, shot.Retiring);
                Assert.Equal(visit == done, shot.Restore);
            }
            Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
        }
    }

    [ProgramFact]
    public void AChildKeepsItsFractionAndCountsPressesInsideThirtyVisitWindows()
    {
        var read = Program();
        foreach (int count in new[] { 7, 8 })
        {
            var shot = new MosquitusShotControl();
            shot.StartDrop((2752, 1970), (0.25, 0.5), 0, 192, read);
            Assert.Equal(new Vector(1.75, -4.75), shot.Velocity);
            shot.AdvanceDrop(false, (p, _) => (p, 0), _ => false, default, read);
            Assert.Equal(new Vector(2754, 1956), shot.Origin);
            shot.AdvanceDrop(false, (p, _) => (p, 4), _ => false, default, read);
            Assert.Equal((4, 180), (shot.Step, shot.Timer));
            shot.AdvanceDrop(false, (p, _) => (p, 0), _ => true, (2750.75, 1951.75), read);
            Assert.True(shot.Holding);
            Assert.Equal(new Vector(2750, 1951), shot.HeldPlayer);
            for (int i = 0; i < 30; i++)
            {
                Assert.True(shot.Holding);
                shot.AdvanceDrop(i < count, (p, _) => (p, 0), _ => false, default, read);
            }
            Assert.Equal(count == 7, shot.Holding);
            if (count != 7) continue;
            for (int i = 0; i < 30; i++)
                shot.AdvanceDrop(i == 0, (p, _) => (p, 0), _ => false, default, read);
            Assert.True(shot.Holding);
        }
    }
}
