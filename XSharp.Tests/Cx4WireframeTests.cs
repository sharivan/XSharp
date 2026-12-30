using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class Cx4WireframeTests
{
    private const string Virus = "Objects/X3/DopplerVirus.bin";

    private sealed class WithVirus : FactAttribute
    {
        public WithVirus()
        {
            if (!typeof(Cx4WireframeTests).Assembly.GetManifestResourceNames().Contains(Virus))
                Skip = "Requires the two X3 wireframe tables.";
        }
    }

    [Fact]
    public void AContinuationReusesTheEndpointAndTheSecondListPreservesBothPlanes()
    {
        byte[] source = [0x80, 10, 0x80, 10, 1, 0xFF, 0xFF, 0x80, 10, 2, 0, 0, 0, 0, 0, 0];
        var plane = new byte[2304];
        Array.Fill(plane, (byte)255);
        Cx4Wireframe.Draw(source, 0x8000, 2, 0, 112, plane);
        const int mid = 6 * 192 + 6 * 16;
        Assert.Equal(128, plane[mid]);
        Assert.Equal(128, plane[mid + 1]);
        Assert.Equal(2, plane.Count(b => b != 0));
        plane[0] = 17;
        Cx4Wireframe.Draw(source, 0x8000, 1, 0, 112, plane, append: true);
        Assert.Equal(17, plane[0]);
        Assert.Equal(128, plane[mid + 1]);
        Cx4Wireframe.Draw(source, 0x8000, 1, 0, 112, plane);
        Assert.Equal(0, plane[0]);
        Assert.Equal(0, plane[mid + 1]);
    }

    [Fact]
    public void AContinuationNeedsAnEndpointInItsOwnList()
    {
        byte[] source = [0xFF, 0xFF, 0x80, 5, 1, 0, 0, 0, 0, 0, 0];
        var plane = new byte[2304];
        Assert.Throws<InvalidDataException>(() =>
            Cx4Wireframe.Draw(source, 0x8000, 1, 0, 1, plane, append: true));
        source[0] = 0x80;
        Assert.Throws<InvalidDataException>(() => Cx4Wireframe.Draw(source, 0x8000, 1, 0, 1, plane));
    }

    [WithVirus]
    public void BothListsMatchTheDeviceForEveryRotationAndRetreatSize()
    {
        using var input = GetType().Assembly.GetManifestResourceStream(Virus)!;
        var data = new byte[1365];
        input.ReadExactly(data);
        Assert.Equal(-1, input.ReadByte());
        var plane = new byte[2304];
        using var evidence = new MemoryStream();
        void Check(int angle, int scale)
        {
            evidence.WriteByte((byte)angle);
            evidence.WriteByte((byte)scale);
            for (int i = 2; i <= 6; i += 4)
            {
                int start = BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(i));
                Cx4Wireframe.Draw(data.AsSpan(10 + start - 0xE02C), start, data[i + 2],
                    (byte)angle, (byte)scale, plane, append: i != 2);
                evidence.Write(SHA256.HashData(plane));
            }
        }

        for (int scale = 1; scale <= 112; scale++) Check((scale * 3) & 127, scale);
        for (int angle = 83; angle < 128; angle += 3) Check(angle, 112);
        for (int scale = 112; scale >= 0; scale--) Check(0, scale);
        Assert.Equal(240 * 66, evidence.Length);
        Assert.Equal("6B2CA5E2C29255F091D56F521DBABD08DAFDFAA44D994A6D482B0AFEAD693BA2",
            Convert.ToHexString(SHA256.HashData(evidence.ToArray())));
    }
}
