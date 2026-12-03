using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Serialization;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1CapsulePaletteTests
{
    private static X1CapsulePalettes.Packet Packet()
    {
        using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules/ArmorCapsulePalettesX1.json"));
        return X1CapsulePalettes.Read(stream);
    }

    [Fact]
    public void NativeWritesKeepX1BanksSourcePointersAndTheAliasedPulse()
    {
        var packet = Packet();
        foreach (int id in new[] { 0x160, 0x162, 0x164, 0x166 })
            Assert.Equal(new[] { 0xC0, 0x90 }, packet.Programs.Single(p => p.Resource == id).Writes.Select(w => w.Destination));
        var beam = packet.Programs.Single(p => p.Resource == 0x160);
        Assert.Equal(0x8686B3, beam.DescriptorAddress);
        Assert.Equal(new[] { 0x85B880, 0x85B700 }, beam.Writes.Select(w => w.SourceAddress));
        Assert.Equal(0x85B7E0, packet.Programs.Single(p => p.Resource == 0xA0).Writes[0].SourceAddress);
        var a = packet.Programs.Single(p => p.Resource == 0x162);
        var alias = packet.Programs.Single(p => p.Resource == 0x166);
        Assert.Equal(a.DescriptorAddress, alias.DescriptorAddress);
        Assert.Equal(a.Writes.SelectMany(w => w.Colors), alias.Writes.SelectMany(w => w.Colors));
        Assert.Equal(0x85B9E0, a.Writes[1].SourceAddress);
        Assert.Equal(0x85B9C0, packet.Programs.Single(p => p.Resource == 0x164).Writes[1].SourceAddress);
    }

    [Fact]
    public void NativeAndPlayerProjectionKeepIndicesAndUnrelatedPlayerColors()
    {
        foreach (var program in Packet().Programs)
        foreach (var row in program.Writes)
        {
            var projected = X1CapsulePalettes.Colors(row, true);
            var native = X1CapsulePalettes.Colors(row);
            Assert.Equal(Player.PALETTE.Skip(16), projected.Skip(16));
            for (int i = 1; i < 16; i++)
            {
                int target = i switch { 1 => 13, 13 => 1, _ => i };
                Assert.Equal((row.Colors[i] & 31) << 3, projected[target].R);
                Assert.Equal((row.Colors[i] >> 5 & 31) << 3, projected[target].G);
                Assert.Equal((row.Colors[i] >> 10 & 31) << 3, projected[target].B);
                Assert.Equal(((row.Colors[i] & 31) << 3) | ((row.Colors[i] & 31) >> 2), native[i].R);
            }
            Assert.Equal(0, native[0].A); Assert.Equal(0, projected[0].A);
        }
        var white = X1CapsulePalettes.Colors(Packet().Programs.Single(p => p.Resource == 0xA0).Writes[0]);
        Assert.Equal((255, 255, 255), ((int)white[1].R, (int)white[1].G, (int)white[1].B));
    }

    [Fact]
    public void PaletteOwnersAndBinaryContinuationPreserveIndependentBanks()
    {
        var control = new X1CapsulePaletteControl();
        foreach (ushort resource in new ushort[] { 0x100, 0x162, 0xA0, 0x164, 0x38, 0x166, 0x160 })
        {
            control.Apply(resource);
            using var bytes = new MemoryStream(); using var binary = new BinarySerializer(bytes);
            binary.WriteObject(control); bytes.Position = 0;
            var restored = Assert.IsType<X1CapsulePaletteControl>(binary.ReadObject()); binary.Resolve();
            Assert.Equal(control.Snapshot, restored.Snapshot);
            var json = new X1CapsulePaletteControl();
            json.Restore(JsonSerializer.Deserialize<X1CapsulePaletteControl.State>(JsonSerializer.Serialize(control.Snapshot)));
            Assert.Equal(control.Snapshot, json.Snapshot);
        }
        control.Apply(0xA0);
        Assert.Equal((ushort?)0x160, control.PlayerResource);
        control.RestorePlayerPalette();
        Assert.Null(control.PlayerResource);
        Assert.Equal((ushort?)0x160, control.BeamResource);
        Assert.Equal(0xA0, control.SceneResource);
        var before = control.Snapshot;
        Assert.Throws<ArgumentOutOfRangeException>(() => control.Apply(0x168)); // X3 resource, not X1.
        Assert.Throws<ArgumentException>(() => control.Restore(before with { BeamResource = 0x168 }));
        Assert.Equal(before, control.Snapshot);
    }

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)] [InlineData(3)] [InlineData(4)] [InlineData(5)]
    public void MalformedOrForeignPacketsAreRejectedBeforePrecache(int corruption)
    {
        var packet = Packet();
        switch (corruption)
        {
            case 0: packet.Game = "X3"; break;
            case 1: packet.Programs[3].Writes[0].Destination = 0xF0; break;
            case 2: packet.Programs[0].Writes[0].Colors = new ushort[15]; break;
            case 3: packet.Programs[0].DestinationOffset = 1; break;
            case 4: packet.Programs[0].Writes[0].SourceAddress = 0x0CB880; break;
            case 5: packet.Programs[0].Writes[0].Colors[1] = 0xFFFF; break;
        }
        using var stream = new MemoryStream(JsonSerializer.SerializeToUtf8Bytes(packet));
        Assert.Throws<InvalidDataException>(() => X1CapsulePalettes.Read(stream));
    }

    private static RomImage Synthetic(Action<Action<int, byte[]>> prepare)
    {
        var data = new byte[0x180000];
        void Set(int address, byte[] bytes) => bytes.CopyTo(data, ((address >> 16) & 127) * 32768 + (address & 32767));
        prepare(Set);
        return (RomImage)typeof(RomImage).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic,
            null, [typeof(byte[]), typeof(RomProfile)], null)!.Invoke([data, RomImage.Profiles.Single(p => p.Game == "x1")]);
    }

    [Fact]
    public void ExtractorReadsAllDescriptorRowsUsingBank85()
    {
        var rom = Synthetic(set =>
        {
            set(0x868133 + 0x160, [0, 0x84]);
            set(0x868400, [3, 0, 0xB8, 0xC0, 2, 0, 0xB7, 0x90, 0]);
            set(0x85B800, [1, 0, 2, 0, 3, 0]); set(0x85B700, [4, 0, 5, 0]);
        });
        var resource = X1CapsulePaletteExporter.Read(rom, 0x160);
        Assert.Equal(0x868400, resource.DescriptorAddress);
        Assert.Equal(new[] { 0xC0, 0x90 }, resource.Writes.Select(w => w.Destination));
        Assert.Equal(new ushort[] { 1, 2, 3 }, resource.Writes[0].Colors);
        Assert.Equal(new ushort[] { 4, 5 }, resource.Writes[1].Colors);
        Assert.Throws<InvalidDataException>(() => X1CapsulePaletteExporter.Read(rom, 0x161));
    }

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)]
    public void ExtractorRejectsCrossBankAndUnterminatedWrites(int corruption)
    {
        var rom = Synthetic(set =>
        {
            set(0x868133 + 0x160, [0, 0x84]);
            if (corruption == 0) set(0x868400, [32, 0, 0xB8, 0xF0, 0]);
            if (corruption == 1) set(0x868400, [32, 0xF0, 0xFF, 0xC0, 0]);
            if (corruption == 2)
                for (int i = 0; i < 64; i++) set(0x868400 + i * 4, [1, 0, 0xB8, 0xC0]);
        });
        Assert.Throws<InvalidDataException>(() => X1CapsulePaletteExporter.Read(rom, 0x160));
    }

    [Fact]
    public void PacketRetainsLoaderAndWeaponPaletteRestorationInstructions()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules/ArmorCapsulePalettesX1.json")));
        foreach (string name in new[] { "Loader", "Restore" })
        {
            byte[] code = Convert.FromHexString(doc.RootElement.GetProperty(name + "Bytes").GetString()!);
            Assert.Equal(doc.RootElement.GetProperty(name + "Sha256").GetString(), Convert.ToHexString(SHA256.HashData(code)));
        }
        string restore = doc.RootElement.GetProperty("RestoreBytes").GetString()!;
        Assert.Contains("A0600122118082", restore); //160 writes beam and player.
        Assert.Contains("ADDB0B29FF00690001A822118082", restore); //100 + weapon restores player only.
    }
}
