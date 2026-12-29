using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using XSharp.Bosses.X3;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class VoltKurageilTests
{
    private static readonly byte[] Bank = Load();
    private static readonly byte[] Packet = Bank[^0x480..];
    private static byte[] Load()
    {
        using var source = typeof(VoltKurageilTests).Assembly.GetManifestResourceStream("Objects/X3/VoltKurageil.bin")!;
        using var buffer = new MemoryStream();
        source.CopyTo(buffer);
        return buffer.ToArray();
    }

    private static int Read(int address, bool single)
    {
        int i = address - VoltKurageilControl.Script;
        return single ? Packet[i] : Packet[i] + (Packet[i + 1] << 8);
    }

    [Fact]
    public void EntranceWaitsForTheRoomTransitionBeforeStartingTheWalk()
    {
        var c = VoltKurageilControl.EnterChamber();
        Assert.Equal(32, c.Timer);
        for (int i = 1; i <= 32; i++)
        {
            var step = c.Advance(new(249, 160), Read);
            Assert.Equal(0, step.Sound);
            Assert.False(step.Started);
            Assert.Equal(KurageilPhase.Entrance, c.Phase);
            Assert.Equal(32 - i, c.Timer);
            Assert.Equal(0, c.Fill);
            Assert.False(c.Fighting);
        }
        c.Advance(new(249, 160), Read);
        Assert.Equal(KurageilPhase.Approach, c.Phase);
        Assert.Equal(0, c.Timer);
    }

    private static VoltKurageilControl Start()
    {
        var c = new VoltKurageilControl();
        c.Advance(new(248, 160), Read);
        Assert.Equal(KurageilPhase.Approach, c.Phase);
        c.Advance(new(249, 160), Read);
        Assert.Equal(KurageilPhase.Transition, c.Phase);
        Assert.Equal(32, c.Timer);
        Assert.False(c.Fighting);
        // $3C:B729 installs the five ports before the 32-visit transition.
        for (int i = 1; i <= 32; i++)
        {
            var step = c.Advance(default, Read);
            Assert.Equal(0, step.Sound);
            Assert.False(step.Started);
            Assert.Equal(KurageilPhase.Transition, c.Phase);
            Assert.Equal(32 - i, c.Timer);
            Assert.Equal(0, c.Fill);
            Assert.False(c.Fighting);
        }
        var enter = c.Advance(default, Read);
        Assert.Equal(0, enter.Sound);
        Assert.False(enter.Started);
        Assert.Equal(KurageilPhase.Fill, c.Phase);
        Assert.Equal(2, c.Timer);
        Assert.Equal(0, c.Fill);
        for (int i = 1; i <= 64; i++)
        {
            var step = c.Advance(default, Read);
            Assert.Equal(i % 2 == 0 ? 0x15 : 0, step.Sound);
            Assert.Equal(i / 2, c.Fill);
        }
        Assert.False(c.Advance(default, Read).Started);
        Assert.True(c.Advance(default, Read).Started);
        Assert.Equal(30, c.Timer);
        return c;
    }

    // Check the attachment submitted on each visit
    // independently of the post-script state and the BG2 patch.
    [Theory]
    [InlineData(-8, KurageilPort.UpperLeft, 0)]
    [InlineData(0, KurageilPort.UpperRight, 1)]
    public void UpperPortSubmitsItsLastPoseBeforeRetiring(int dx, KurageilPort port, int patch)
    {
        var c = Start();
        for (int i = 0; i < 29; i++) c.Advance(new(256, 170), Read);
        for (int tick = 0; tick <= 295; tick++)
        {
            var step = c.Advance(new(256 + dx, 279), Read);
            int? transfer = tick switch { 0 => patch, 294 => patch + 5, _ => null };
            Assert.Equal(transfer, step.Patch);
            Assert.Equal(tick == 67 ? KurageilShot.Spiral : KurageilShot.None, step.Shot);
            Assert.Equal(tick < 294 ? port : KurageilPort.None, c.Port);
            Assert.Equal(tick < 295 ? port : KurageilPort.None, c.SubmittedPort);
            if (tick == 295) continue;
            int image = tick < 66 ? tick / 6 : tick < 234 ? 11 : 10 - (tick - 234) / 6;
            Assert.Equal(image, c.SubmittedFrame);
        }
    }

    [Theory]
    [InlineData(-1, -1, KurageilPort.UpperLeft, 0, 5)]
    [InlineData(0, -1, KurageilPort.UpperRight, 1, 6)]
    [InlineData(63, 0, KurageilPort.Bottom, 4, 9)]
    [InlineData(-63, 0, KurageilPort.Bottom, 4, 9)]
    [InlineData(-64, 0, KurageilPort.LowerLeft, 2, 7)]
    [InlineData(64, 0, KurageilPort.LowerRight, 3, 8)]
    public void PortTracksPlayerThenHoldsUntilClosing(int dx, int dy, KurageilPort port, int open, int close)
    {
        var c = Start();
        for (int i = 0; i < 29; i++) c.Advance(new(256, 170), Read);
        Assert.Equal(256, c.X);
        Assert.Equal(open, c.Advance(new(256 + dx, 280 + dy), Read).Patch);
        Assert.Equal(port, c.Port);
        int homing = 0, spirals = 0, returns = 0, previous = 0;
        int? patch = null;
        for (int i = 1; i <= 500 && c.Port != KurageilPort.None; i++)
        {
            var step = c.Advance(new(48, 109), Read, i > 200);
            Assert.Equal(256, c.X);
            if (step.Patch.HasValue) patch = step.Patch;
            switch (step.Shot)
            {
                case KurageilShot.Homing:
                    Assert.Equal(5 - homing, step.Index);
                    if (homing > 0) Assert.Equal(32, i - previous);
                    previous = i;
                    Assert.Equal(0x50, step.Sound);
                    homing++;
                    break;
                case KurageilShot.Spiral:
                    Assert.Equal(0x38, step.Sound);
                    spirals++;
                    break;
                case KurageilShot.Returning:
                    returns++;
                    break;
            }
            if (i == 200 && returns > 0) Assert.Equal(KurageilPhase.Returning, c.Phase);
        }
        Assert.Equal(port == KurageilPort.Bottom ? 6 : 0, homing);
        Assert.Equal(port is KurageilPort.UpperLeft or KurageilPort.UpperRight ? 1 : 0, spirals);
        Assert.Equal(port is KurageilPort.LowerLeft or KurageilPort.LowerRight ? 1 : 0, returns);
        Assert.Equal(close, patch);
        Assert.Equal(KurageilPhase.Tracking, c.Phase);
        Assert.Equal(112, c.Timer);
    }

    [Theory]
    [InlineData(0, 160)]
    [InlineData(500, 368)]
    public void TrackingStaysInsideNativeLimits(int x, int bound)
    {
        var c = Start();
        for (int i = 0; i < 2400; i++) c.Advance(new(x, 261), Read, true);
        Assert.Equal(bound, c.X);
        c.Defeat();
        Assert.Equal(KurageilPort.None, c.Port);
        Assert.Equal(default, c.Advance(default, Read));
        Assert.False(c.Fighting);
    }

    [Theory]
    [InlineData(0, 19, 19)]
    [InlineData(1, 19, 19)]
    [InlineData(2, 34, 30)]
    [InlineData(3, 34, 30)]
    [InlineData(4, 32, 30)]
    public void OpeningAndClosingWriteTheSameBackgroundAddresses(int id, int addresses, int changes)
    {
        var opened = ReadPatch(id);
        var closed = ReadPatch(id + 5);
        Assert.Equal(addresses, opened.Count);
        Assert.Equal(opened.Keys, closed.Keys);
        Assert.Equal(changes, opened.Count(entry => closed[entry.Key] != entry.Value));

        static System.Collections.Generic.SortedDictionary<int, int> ReadPatch(int i)
        {
            var result = new System.Collections.Generic.SortedDictionary<int, int>();
            var table = Packet.AsSpan(0x18C);
            int offset = System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(table[(2 * i)..]) - 0xC984;
            while (table[offset] != 0)
            {
                int size = table[offset++];
                Assert.Equal(0, size & 1);
                int destination = System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(table[offset..]);
                offset += 2;
                for (int word = 0; word < size / 2; word++, offset += 2)
                    result.Add(destination + word, System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(table[offset..]));
            }
            return result;
        }
    }

    [Fact]
    public void BackgroundAnchorAndAllSixPixelBuffersMatchIndependentRomDecode()
    {
        using var reader = new BinaryReader(new MemoryStream(Bank));
        reader.BaseStream.Position = Bank.Length - 0x480 - 2048 - 4800 - 32;
        var colors = Engine.NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(4800);
        var pages = VoltKurageilControl.BackgroundPages(reader.ReadBytes(2048), Packet.AsSpan(0x18C));
        string[] expected =
        [
            "a6177297dc721cabba4ae8ca75bab0cd93b6a054453264b201981a955e1907d1",
            "0bbd022484724758d4164c08bb796a9869bf208a9ab95456650157395648a323",
            "91feb9a0419ed35eefc3c6253be74c64325c1bca29bf070763267f8cea7abd41",
            "6c43734df9d3d5fff5bc71fa808026d0614552d3b0b6ed200592ccfd2af6a469",
            "f5c67ef611ab0f5e565063af3dd52a35f4cb544e65425347bdf234a0194631b7",
            "978fd19ecfde4c72e802d971494e254df7f3b060872d6479b51ffc0620e90959"
        ];
        Assert.Equal(expected.Length, pages.Length);
        for (int i = 0; i < pages.Length; i++)
        {
            var frame = Engine.NativeObjectArt.ReadBackgroundPage(pages[i], colors, tiles, 0x1AD, 128, 107);
            Assert.Equal((64, 43, 128, 144), (frame.X, frame.Y, frame.Width, frame.Height));
            var pixels = System.Runtime.InteropServices.MemoryMarshal.AsBytes(frame.Pixels.AsSpan());
            Assert.Equal(expected[i], Convert.ToHexStringLower(SHA256.HashData(pixels)));
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LowerShotReversesOnImpactAndSignalsAfterFortyMoreUpdates(bool right)
    {
        var shot = new KurageilShotControl();
        shot.Start(KurageilShot.Returning, right, new(right ? 256 : 254, 308), 0, right ? 8 : 24);
        var start = shot.Origin;
        static bool Wall(Vector p) => p.X < 128 || p.X >= 384;
        for (int i = 1; i <= 15; i++) shot.Advance(default, 0, Wall);
        var corrected = start + (right ? -3 : 2, 0);
        Assert.Equal(corrected + (right ? 60 : -60, 0), shot.Origin);
        for (int i = 0; i < 15; i++) shot.Advance(default, 0, Wall);
        Assert.Equal(corrected, shot.Origin);
        Assert.Equal(40, shot.Timer);
        for (int i = 0; i < 40; i++)
        {
            Assert.False(shot.Done);
            shot.Advance(default, 0, _ => false);
        }
        Assert.True(shot.Done);
        Assert.Equal(corrected + (right ? -30 : 30, 10), shot.Origin);
    }

    // $3C:BD19 and $3C:BD2F use the same facing bit. The upper
    // muzzles point inward, with a one-pixel asymmetry on the third shot.
    [Theory]
    [InlineData(false, 0, -25, -34, 3)]
    [InlineData(false, 1, -17, -34, 14)]
    [InlineData(false, 2, -21, -27, 24)]
    [InlineData(true, 0, 25, -34, 14)]
    [InlineData(true, 1, 17, -34, 3)]
    [InlineData(true, 2, 21, -26, 24)]
    public void SpiralStaysAtTheOpenMuzzleUntilArmed(bool right, int index, int dx, int dy, int sector)
    {
        var boss = new VoltKurageilControl();
        var center = boss.Position(KurageilPort.None);
        var port = right ? KurageilPort.UpperRight : KurageilPort.UpperLeft;
        var shot = new KurageilShotControl();
        shot.Start(KurageilShot.Spiral, right, boss.Position(port), index, 8);
        Assert.Equal(sector, shot.Angle);
        Assert.Equal(center + (dx, dy), shot.Origin);
        for (int i = 0; i < 48; i++)
        {
            shot.Advance(default, 0, _ => false);
            Assert.Equal(center + (dx, dy), shot.Origin);
        }
    }

    [Fact]
    public void SpiralDelaysAndMissileSteersOneSectorEveryFourthUpdate()
    {
        var shot = new KurageilShotControl();
        shot.Start(KurageilShot.Spiral, true, new(293, 261), 2, 8);
        for (int i = 0; i < 48; i++) shot.Advance(default, 0, _ => false);
        Assert.Equal(new Vector(277, 254), shot.Origin);
        shot.Advance(default, 0, _ => false);
        Assert.Equal(new Vector(278, 254), shot.Origin);
        Assert.Equal(25, shot.Angle);
        shot = new();
        shot.Start(KurageilShot.Homing, false, new(256, 354), 5, 0);
        Assert.Equal(new Vector(244, 344), shot.Origin);
        for (byte i = 1; i <= 3; i++) shot.Advance(new(512, 344), i, _ => false);
        Assert.Equal(26, shot.Angle);
        shot.Advance(new(512, 344), 4, _ => false);
        Assert.Equal(27, shot.Angle);
        shot.Advance(default, 5, _ => true);
        Assert.True(shot.Done);
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 USA image.";
        }
    }

    [SourceFact]
    public void DispatchAndReceiverMatchTheSuppliedGame()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(0x3CB5FD, rom.LogicEntry(VoltKurageilControl.Event).Entry);
        Assert.Equal(0x08CC01, rom.Number(rom.Number(0x00F8D8 + 2 * 0x1A, 2) + 1, 3));
        Check(0x3CB5FD, 0x8D2, "BF78EF29A1F3570ACA7948BAFE3EBA148A695BCA454456097FFA99D4C4B68A7D");
        Check(0x08CC01, 0x2FE, "7DC1050985496C80A9C621BAAF1334B375B6245DC0B8A08D9F5508CA3EB7A688");
        Check(0x06C92C, 0x68, "1E31463AB85C316A7DB5B3B26A3390FB18053C0CEE804B3B35582DF238B01B0E");
        Check(0x06D417, 0x52, "BD3CFE17013F86442B88E14607D1780E309293EA3463F2362048E8C1FB6E4C16");
        var c = new VoltKurageilControl();
        for (int i = 1; i <= 5; i++)
        {
            int offset = 0x06C95E + 4 * i;
            Assert.Equal(new Vector(c.X + (short)rom.Number(offset, 2), VoltKurageilControl.Y +
                (short)rom.Number(offset + 2, 2)), c.Position((KurageilPort)i));
        }
        int row = 0x06E4A5 + rom.Number(0x06E4A5 + 2 * 0x1A, 2);
        for (int i = 0; i < 38; i++) Assert.Equal(rom.Number(row + i), VoltKurageilControl.Damage(i));
        Assert.True(rom.Read(0x3FAD3A, 0x18C).SequenceEqual(Packet[..0x18C]));
        Assert.True(rom.Read(0x06C984, 0x2F4).SequenceEqual(Packet[0x18C..]));
        void Check(int address, int length, string expected) =>
            Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(rom.Read(address, length))));
    }
}
