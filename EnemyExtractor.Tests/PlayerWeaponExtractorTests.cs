using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class PlayerWeaponExtractorTests
{
    [NativeWeaponRomFact]
    public void CrystalHunterKeepsResidentUploadsInheritedFlightFramesAndSeparateChargedTimingCode()
    {
        var rom=RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var packet=PlayerWeaponExtractor.Read(rom,PlayerWeaponExtractor.CrystalHunterId);
        Assert.Equal(0x10,packet.SpriteAssembly);Assert.Equal(16,packet.Images.Length);Assert.Equal(6,packet.Animations.Length);
        Assert.Equal(new[]{0x42,0x102},packet.Palettes.Select(p=>p.Resource));
        Assert.Equal(4,packet.Images[0].Uploads.Length);Assert.Equal(3,packet.Images[1].InheritedImage);
        Assert.Equal(6,packet.Images[3].Uploads.Length);Assert.Equal(new byte[]{16,0,3},packet.Animations[1].Entries[0]);
        Assert.Equal(new byte[]{16,128,14},packet.Animations[4].Entries[0]);
        Assert.Contains(packet.Source,s=>s.Address==0x018D1C);Assert.Contains(packet.Source,s=>s.Address==0x019CCF);
        Assert.Contains(packet.Source,s=>s.Address==0x06B7D2&&s.Hex.StartsWith("01420E0209007F"));
        Assert.Contains(packet.Source,s=>s.Address==0x088303&&s.Hex.Contains("A25209A00209A94F00540000"));
        Assert.Contains("WarpExpansion = [10,10,18,32,54,1,2,3,0",PlayerWeaponExtractor.RenderData(packet));
        Assert.DoesNotContain(packet.Source,s=>s.Address==0x02AC08||s.Address==0x08E57F);
        Assert.Equal(1,rom.Number(0x06F411));Assert.Equal(0x80,rom.Number(0x06F4A9));Assert.Equal(0x80,rom.Number(0x06F4CF));
        Assert.Contains(packet.Source,s=>s.Address==0x079051&&s.Hex.Contains("A9018528"));
        Assert.Contains(packet.Source,s=>s.Address==0x29AE93&&s.Hex.Contains("A9038528"));
        string root=Path.Combine(Path.GetTempPath(),"xsharp-crystal-packet-"+Guid.NewGuid().ToString("N"));
        try
        {
            string first=Path.Combine(root,"first"),second=Path.Combine(root,"second");
            PlayerWeaponExtractor.Export(rom,PlayerWeaponExtractor.CrystalHunterId,first);
            PlayerWeaponExtractor.Export(rom,PlayerWeaponExtractor.CrystalHunterId,second);
            var names=Directory.GetFiles(first).Select(Path.GetFileName).Order().ToArray();Assert.Equal(12,names.Length);
            foreach(string name in names!)Assert.Equal(File.ReadAllBytes(Path.Combine(first,name)),File.ReadAllBytes(Path.Combine(second,name)));
        }
        finally{if(Directory.Exists(root))Directory.Delete(root,true);}
    }
    [NativeWeaponRomFact]
    public void WaterVaporPacketDecodesTheSharedBankInsteadOfTreatingItAsRawFrameDma()
    {
        var rom=RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var packet=PlayerWeaponExtractor.Read(rom,PlayerWeaponExtractor.WaterVaporId);
        Assert.Equal(32,packet.Images.Length);Assert.Equal(8,packet.Animations.Length);Assert.Equal(0x17,packet.SpriteAssembly);
        Assert.Equal(0x0A,packet.SharedGraphics!.GraphicsId);Assert.Equal(0x1ACE80,packet.SharedGraphics.Source);
        Assert.Equal(4096,packet.SharedGraphics.DecodedBytes);Assert.Equal(0x6800,packet.SharedGraphics.DestinationWord);
        Assert.All(packet.Images,image=>Assert.Empty(image.Uploads));
        Assert.Equal(0x1C,packet.Palettes.Single().Resource);Assert.Equal(160,packet.Palettes.Single().CgramColorIndex);
        Assert.Equal(new byte[]{2,128,31},packet.Animations[0].Entries[^1]);
        string root=Path.Combine(Path.GetTempPath(),"xsharp-vapor-"+Guid.NewGuid().ToString("N"));
        try
        {
            string first=Path.Combine(root,"first"),second=Path.Combine(root,"second");
            PlayerWeaponExtractor.Export(rom,PlayerWeaponExtractor.WaterVaporId,first);
            PlayerWeaponExtractor.Export(rom,PlayerWeaponExtractor.WaterVaporId,second);
            var names=Directory.GetFiles(first).Select(Path.GetFileName).Order().ToArray();Assert.Equal(10,names.Length);
            foreach(string name in names!)Assert.Equal(File.ReadAllBytes(Path.Combine(first,name)),File.ReadAllBytes(Path.Combine(second,name)));
            Assert.Equal(4096,new FileInfo(Path.Combine(first,"tiles.4bpp")).Length);
        }
        finally{if(Directory.Exists(root))Directory.Delete(root,true);}
    }
    [NativeWeaponRomFact]
    public void SpeedBurnerPacketsValidateEveryOrdinaryAndChargedFrameAndPalette()
    {
        var rom=RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var fire=PlayerWeaponExtractor.Read(rom,PlayerWeaponExtractor.SpeedBurnerId);
        var aura=PlayerWeaponExtractor.Read(rom,PlayerWeaponExtractor.ChargedSpeedBurnerId);
        Assert.Equal(17,fire.Images.Length);Assert.Equal(9,fire.Animations.Length);Assert.Equal(0x25,fire.SpriteAssembly);
        Assert.Equal(3,aura.Images.Length);Assert.Single(aura.Animations);Assert.Equal(0x26,aura.SpriteAssembly);
        Assert.Equal(12,fire.Images[13].InheritedImage);Assert.Equal(14,fire.Images[15].InheritedImage);
        Assert.Equal(new[]{0x50,0x110,0x28,0x2A},fire.Palettes.Select(p=>p.Resource));
        Assert.Contains(fire.Source, s=>s.Address==0x80F9EA && s.Meaning.Contains("06 reaches02AAA4"));
        Assert.Contains(fire.Source, s=>s.Address==0x02AAA4);
        Assert.DoesNotContain(fire.Source, s=>s.Address==0x0184E7);
        Assert.Contains("class X2SpeedBurnerData",PlayerWeaponExtractor.RenderData(fire));
        Assert.Contains("class X2SpeedBurnerAuraData",PlayerWeaponExtractor.RenderData(aura));
        string folder=Path.Combine(Path.GetTempPath(),"xsharp-burner-"+Guid.NewGuid().ToString("N"));
        try
        {
            foreach (string weapon in new[] { PlayerWeaponExtractor.SpeedBurnerId, PlayerWeaponExtractor.ChargedSpeedBurnerId })
            {
                string first = Path.Combine(folder, weapon, "first"), second = Path.Combine(folder, weapon, "second");
                PlayerWeaponExtractor.Export(rom, weapon, first);
                PlayerWeaponExtractor.Export(rom, weapon, second);
                var names = Directory.GetFiles(first).Select(Path.GetFileName).Order().ToArray();
                Assert.Equal(12, names.Length);
                Assert.Equal(names, Directory.GetFiles(second).Select(Path.GetFileName).Order().ToArray());
                foreach (string name in names!)
                    Assert.Equal(File.ReadAllBytes(Path.Combine(first, name)), File.ReadAllBytes(Path.Combine(second, name)));
            }
        }
        finally{if(Directory.Exists(folder))Directory.Delete(folder,true);}
    }
    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)]
    public void UnsupportedRomCannotCreateOutput(int profile)
    {
        var rom=new RomImage(new byte[0x10000],RomImage.Profiles[profile]);
        string output=Path.Combine(Path.GetTempPath(),"xsharp-weapon-reject-"+Guid.NewGuid().ToString("N"));
        Assert.Throws<InvalidDataException>(()=>PlayerWeaponExtractor.Export(rom,PlayerWeaponExtractor.SpinWheelId,output));
        Assert.False(Directory.Exists(output));
    }
    [Fact]
    public void UnknownWeaponCannotBeGuessedFromAnUnrelatedPacket()
    {
        var rom=new RomImage(new byte[0x10000],RomImage.Profiles[1]);
        Assert.Throws<ArgumentException>(()=>PlayerWeaponExtractor.Read(rom,"unknown"));
    }
    [NativeWeaponRomFact]
    public void OriginalSpinWheelPacketHasAllScriptsVectorsAndResidentPoseTiles()
    {
        var rom=RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var packet=PlayerWeaponExtractor.Read(rom,PlayerWeaponExtractor.SpinWheelId);
        Assert.Equal(27,packet.Images.Length); Assert.Equal(20,packet.Animations.Length);
        Assert.Equal(8,packet.Fragments.Length);
        Assert.Equal(new PlayerWeaponExtractor.Fragment(8,-6,6,-724,-724),packet.Fragments[7]);
        Assert.Equal(new byte[]{1,1,15},packet.Animations[11].Entries[7]);
        Assert.Equal(6,packet.Images[14].InheritedImage); Assert.Equal(3,packet.Images[14].Uploads.Length);
        Assert.Equal(0,packet.Images[1].InheritedImage);
        Assert.Equal(45,packet.Source.Single(s=>s.Address==0x018589).Length);
        Assert.Equal(new PlayerWeaponExtractor.Palette("Projectile",0x48,0x06842C,0x85BA80,176,
            "8C45FF7FD2630D4F693AC525AD352925BF27DD1A9B11F7085F5518633146630C"),packet.Palettes[0]);
        Assert.Equal(0x85CD00,packet.Palettes[1].Address); // Canonical LoROM mirror of05:CD00.
        string first=PlayerWeaponExtractor.RenderData(packet),second=PlayerWeaponExtractor.RenderData(PlayerWeaponExtractor.Read(rom,PlayerWeaponExtractor.SpinWheelId));
        Assert.Equal(first,second); Assert.Contains("[16,-20,0,-16,-4,-4]",first);
        Assert.Contains("GroundEffectSelectors = [7,7,6,6,5,5,5,5]",first);
    }
    [NativeWeaponRomFact]
    public void RepeatedExtractionProducesTheSameFilesIncludingRawDmaAndCodeRecovery()
    {
        var rom=RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        string root=Path.Combine(Path.GetTempPath(),"xsharp-weapon-packet-"+Guid.NewGuid().ToString("N"));
        try
        {
            string a=Path.Combine(root,"a"),b=Path.Combine(root,"b");
            PlayerWeaponExtractor.Export(rom,PlayerWeaponExtractor.SpinWheelId,a);
            PlayerWeaponExtractor.Export(rom,PlayerWeaponExtractor.SpinWheelId,b);
            var names=Directory.GetFiles(a).Select(Path.GetFileName).Order().ToArray();
            Assert.Equal(12,names.Length);
            Assert.Equal(names,Directory.GetFiles(b).Select(Path.GetFileName).Order().ToArray());
            foreach(string name in names!) Assert.Equal(File.ReadAllBytes(Path.Combine(a,name)),File.ReadAllBytes(Path.Combine(b,name)));
        }
        finally { if(Directory.Exists(root)) Directory.Delete(root,true); }
    }
    private sealed class NativeWeaponRomFactAttribute : FactAttribute
    {
        public NativeWeaponRomFactAttribute()
        {
            if(!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip="Set XSHARP_TEST_ROM_X2 to the supported local X2 USA ROM.";
        }
    }

    [NativeWeaponRomFact]
    public void StrikeChainExtractsBothModesNativePalettesAndEveryResidentFrame()
    {
        var rom=RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var packet=PlayerWeaponExtractor.Read(rom,PlayerWeaponExtractor.StrikeChainId);
        Assert.Equal(24,packet.Images.Length); Assert.Equal(11,packet.Animations.Length);
        Assert.Empty(packet.Fragments);
        Assert.Equal(0x05A068,packet.DmaTable); Assert.Equal(0x47,packet.SpriteAssembly);
        Assert.Equal(12,packet.Images[14].InheritedImage);
        Assert.Equal(15,packet.Images[17].InheritedImage);
        Assert.Equal(20,packet.Images[23].InheritedImage);
        Assert.Equal(0x85BAA0,packet.Palettes[0].Address);
        Assert.Equal(0x85CCE0,packet.Palettes[1].Address);
        Assert.Equal(new byte[]{4,128,14},packet.Animations[6].Entries[3]);
        Assert.Contains("class X2StrikeChainData",PlayerWeaponExtractor.RenderData(packet));
        string root=Path.Combine(Path.GetTempPath(),"xsharp-chain-packet-"+Guid.NewGuid().ToString("N"));
        try
        {
            string a=Path.Combine(root,"a"),b=Path.Combine(root,"b");
            PlayerWeaponExtractor.Export(rom,PlayerWeaponExtractor.StrikeChainId,a);
            PlayerWeaponExtractor.Export(rom,PlayerWeaponExtractor.StrikeChainId,b);
            var names=Directory.GetFiles(a).Select(Path.GetFileName).Order().ToArray();
            Assert.Equal(12,names.Length);
            foreach(string name in names!) Assert.Equal(File.ReadAllBytes(Path.Combine(a,name)),File.ReadAllBytes(Path.Combine(b,name)));
        }
        finally {if(Directory.Exists(root))Directory.Delete(root,true);}
    }
}
