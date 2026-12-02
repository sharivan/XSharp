using System.Reflection;
using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CapsulePaletteTests
{
    private static X3CapsulePalettes.Packet Packet()
    {
        using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules/ArmorCapsulePalettesX3.json"));
        return X3CapsulePalettes.Read(stream);
    }

    [Fact]
    public void PulseProgramsRetainBothBanksAndTheirSourceAliases()
    {
        var packet = Packet();
        foreach (int id in new[] { 0xD6, 0xD8, 0xDA, 0xDC, 0x162, 0x164, 0x166, 0x168 })
        {
            var program = Assert.Single(packet.Programs, p => p.Resource == id);
            Assert.Equal(new[] { 0xF0, 0x90 }, program.Writes.Select(w => w.Destination));
            Assert.All(program.Writes, row => Assert.Equal(16, row.Colors.Length));
        }
        foreach (var (first, alias) in new[] { (0xD8, 0xDC), (0x164, 0x168) })
        {
            var a = packet.Programs.Single(p => p.Resource == first);
            var b = packet.Programs.Single(p => p.Resource == alias);
            Assert.Equal(a.DescriptorAddress, b.DescriptorAddress);
            Assert.Equal(a.Writes.SelectMany(w => w.Colors), b.Writes.SelectMany(w => w.Colors));
        }
        var offset = packet.Programs.Single(p => p.Resource == 0x40);
        Assert.Equal(0x30, offset.DestinationOffset);
        Assert.Equal(0xB0, Assert.Single(offset.Writes).Destination);
        Assert.Equal(0x0CA460, offset.Writes[0].SourceAddress);
    }

    [Fact]
    public void BankSelectionDoesNotRecolorHologramWhenBeamPulsesOrDiscardThePlayerBankOnSceneReset()
    {
        var control = new X3CapsulePaletteControl();
        control.Apply(0xA0); control.Apply(0x100); control.Apply(0x164);
        Assert.Equal(0xA0, control.SceneResource);
        Assert.Equal((ushort)0x164, control.PlayerResource); Assert.Equal((ushort)0x164, control.BeamResource);
        control.Apply(0xE4);
        Assert.Equal(0xE4, control.SceneResource);
        Assert.Equal((ushort)0x164, control.PlayerResource); Assert.Equal((ushort)0x164, control.BeamResource);
        Assert.Throws<ArgumentOutOfRangeException>(() => control.Apply(0x165));
        Assert.Equal((ushort)0x164, control.BeamResource);
    }

    [Fact]
    public void PlayerProjectionPreservesAuthoredIndicesAndTheOtherSixteenColors()
    {
        var row = Packet().Programs.Single(p => p.Resource == 0x100).Writes[0];
        var player = X3CapsulePalettes.Colors(row, true);
        var native = X3CapsulePalettes.Colors(row);
        Assert.Equal(32, player.Length); Assert.Equal(16, native.Length);
        for (int i = 1; i < 16; i++)
        {
            int target = i switch { 1 => 13, 13 => 1, _ => i };
            Assert.Equal((row.Colors[i] & 31) << 3, player[target].R);
            Assert.Equal((row.Colors[i] >> 5 & 31) << 3, player[target].G);
            Assert.Equal((row.Colors[i] >> 10 & 31) << 3, player[target].B);
            Assert.Equal(255, player[target].A);
        }
        Assert.Equal(Player.PALETTE.Skip(16), player.Skip(16));
        Assert.Equal(0, player[0].A); Assert.Equal(0, native[0].A);
        // Native A0 is the source's cyan-white retirement ramp, not E4.
        var retire = X3CapsulePalettes.Colors(Packet().Programs.Single(p => p.Resource == 0xA0).Writes[0]);
        Assert.Equal(255, retire[1].R); Assert.Equal(255, retire[1].G); Assert.Equal(255, retire[1].B);
        Assert.True(retire[15].R < retire[1].R);
    }

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)] [InlineData(3)]
    public void InvalidPalettePacketCannotBePrepared(int corruption)
    {
        var packet = Packet();
        if (corruption == 0) packet.RomSha1 = "unknown";
        if (corruption == 1) packet.Programs[4].Writes[1].Destination = 0x80;
        if (corruption == 2) packet.Programs[0].Writes[0].Colors = new ushort[15];
        if (corruption == 3) packet.Programs[0].DestinationOffset = 0;
        using var stream = new MemoryStream(JsonSerializer.SerializeToUtf8Bytes(packet));
        Assert.Throws<InvalidDataException>(() => X3CapsulePalettes.Read(stream));
    }

    private static RomImage Synthetic(Action<Action<int, byte[]>> prepare)
    {
        var data = new byte[0x300000];
        void Set(int address, byte[] bytes) => bytes.CopyTo(data, ((address >> 16) & 127) * 32768 + (address & 32767));
        prepare(Set);
        return (RomImage)typeof(RomImage).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic,
            null, [typeof(byte[]), typeof(RomProfile)], null)!.Invoke([data, RomImage.Profiles.Single(p => p.Game == "x3")]);
    }

    [Fact]
    public void ExtractorWalksEveryDescriptorAndAppliesOffsetToEveryDestination()
    {
        var rom = Synthetic(set =>
        {
            set(0x868180 + 0x40, [0, 0x84]);
            set(0x868400, [3, 0, 0xA4, 0x80, 2, 0x10, 0xA4, 0x90, 0]);
            set(0x0CA400, [1, 0, 2, 0, 3, 0]); set(0x0CA410, [4, 0, 5, 0]);
        });
        var resource = X3CapsulePaletteExporter.Read(rom, 0x40, 0x30);
        Assert.Equal(0x868400, resource.DescriptorAddress);
        Assert.Equal(new[] { 0xB0, 0xC0 }, resource.Writes.Select(w => w.Destination));
        Assert.Equal(new ushort[] { 1, 2, 3 }, resource.Writes[0].Colors);
        Assert.Equal(new ushort[] { 4, 5 }, resource.Writes[1].Colors);
        Assert.Equal(0x868404, resource.Writes[1].DescriptorAddress);
        Assert.Throws<InvalidDataException>(() => X3CapsulePaletteExporter.Read(rom, 0x41));
    }

    [Fact]
    public void ExtractorRejectsWritesOutsideCgram()
    {
        var rom = Synthetic(set =>
        {
            set(0x868180, [0, 0x84]); set(0x868400, [16, 0, 0xA4, 0xF8, 0]);
        });
        Assert.Throws<InvalidDataException>(() => X3CapsulePaletteExporter.Read(rom, 0));
    }
}
