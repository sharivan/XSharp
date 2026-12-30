using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Entities.Enemies.Bosses.Bosspider;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1RomFactAttribute : FactAttribute
{
    public X1RomFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
            Skip = "Set XSHARP_TEST_ROM_X1 to the original headerless X1 USA ROM to verify source tables.";
    }
}

public class BosspiderRomTests
{
    private static byte[] OriginalRom()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", Convert.ToHexString(SHA1.HashData(rom)));
        return rom;
    }

    private static short Word(byte[] rom, int offset)
    {
        return BinaryPrimitives.ReadInt16LittleEndian(rom.AsSpan(offset, 2));
    }

    [X1RomFact]
    public void AllTwelveAnimationSelectorsIncludeTheNativeDurationsFlagsAndBackBranches()
    {
        byte[] rom = OriginalRom();
        Assert.Equal(0x9C, BosspiderAnimation.Commands.Length);
        Assert.Equal(rom.AsSpan(0x17E52D, 0x9C).ToArray(), BosspiderAnimation.Commands.ToArray());
    }

    [X1RomFact]
    public void RouteCoordinatesAndSpeedBandsMatchUsaRomTables()
    {
        byte[] rom = OriginalRom();
        for (int index = 0; index < 4; index++)
            Assert.Equal(Word(rom, 0x3565C + index * 2) - 0x1600, Bosspider.GetLaneX(3 - index));
        for (int row = 0; row < 8; row++)
            Assert.Equal(Word(rom, 0x35692 + row * 2), Bosspider.GetBridgeY(row));
        foreach (var (index, health) in new[] { (0, 32), (1, 15), (2, 7) })
            Assert.Equal(FixedSingle.FromSubpixels(Word(rom, 0x356A2 + index * 2)), Bosspider.GetTravelSpeed(health));
    }

    [X1RomFact]
    public void PetitpiderLaunchTuplesMatchUsaRomTables()
    {
        byte[] rom = OriginalRom();
        for (int index = 0; index < 4; index++)
        {
            int offset = 0x35664 + index * 10;
            var velocity = new Vector(FixedSingle.FromSubpixels(Word(rom, offset + 2)), -FixedSingle.FromSubpixels(Word(rom, offset)));
            var position = new Vector(Word(rom, offset + 6), Word(rom, offset + 4));
            Assert.Equal(velocity, Petitpider.GetSpawnVelocity(index));
            Assert.Equal(position, Petitpider.GetSpawnOffset(index));
            Assert.Equal(Word(rom, offset + 8), Petitpider.GetSpawnVariant(index));
        }
    }

    [X1RomFact]
    public void HitboxesMatchUsaRomTables()
    {
        byte[] rom = OriginalRom();
        var closed = new Box(((sbyte) rom[0x35652], (sbyte) rom[0x35653]), (-rom[0x35654], -rom[0x35655]), (rom[0x35654], rom[0x35655]));
        var open = new Box(((sbyte) rom[0x35657], (sbyte) rom[0x35658]), (-rom[0x35659], -rom[0x3565A]), (rom[0x35659], rom[0x3565A]));
        var child = new Box(((sbyte) rom[0x343D7], (sbyte) rom[0x343D8]), (-rom[0x343D9], -rom[0x343DA]), (rom[0x343D9], rom[0x343DA]));
        Assert.Equal(closed, Bosspider.HITBOX);
        Assert.Equal(open, Bosspider.OPEN_HITBOX);
        Assert.Equal(child, Petitpider.HITBOX);
    }

    [X1RomFact]
    public void MovementSoundCounterAndBothCenteredQueueBranchesMatchTheUsaRom()
    {
        byte[] rom = OriginalRom();
        int Offset(int address) => ((address >> 16) & 0x7F) * 0x8000 + (address & 0x7FFF);
        Assert.Equal(Convert.FromHexString("A904852F"), rom.AsSpan(Offset(0x82DBDF), 4).ToArray());
        byte[] loop = Convert.FromHexString("A52FD00AA94322CD8880A904852FC62F");
        foreach (int address in new[] { 0x82DDB8, 0x82DDFE })
            Assert.Equal(loop, rom.AsSpan(Offset(address), loop.Length).ToArray());
    }
}
