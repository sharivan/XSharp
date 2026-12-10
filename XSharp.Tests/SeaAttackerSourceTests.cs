using System.IO.Compression;
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Tools.Enemies;
using Xunit;
namespace XSharp.Tests;

public sealed class SeaAttackerSourceTests
{
    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if(!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))Skip="Provide the pinned X1 USA ROM.";
        }
    }
    [SourceRomFact]
    public void NativeProgramsAndAllFourteenAtlasFramesMatchTheSupportedRom()
    {
        var rom=RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1",rom.Sha1);
        var programs=NativeAnimationExtractor.Extract(rom,45,4);
        Assert.Equal(X1SeaAttackerData.AnimationTable,programs.Table);
        foreach(var segment in programs.Segments)
            for(int i=0;i<segment.Bytes.Length;i++)Assert.Equal(segment.Bytes[i],X1SeaAttackerData.Read(segment.Address+i,true));
        for(int i=0;i<29;i++)Assert.Equal(rom.Read(0x86CB10+i,1)[0],X1SeaAttackerData.Read(0x86CB10+i,true));
        int graphics=rom.Profile.Graphics+43*5;
        byte[] raw=GraphicsDecoder.Decompress(rom.Data.ToArray(),rom.Offset(rom.Number(graphics+2,3)),rom.Number(graphics,2),"x1").Bytes;
        var palette=SpriteExtractor.ReadPalette(rom,134);
        var sheet=SpriteExtractor.ComposeSheet(SpriteExtractor.Frames(rom,45).Frames.Take(14).ToArray(),GraphicsDecoder.Tiles4Bpp(raw),GraphicsDecoder.Palette(palette.Raw));
        Assert.Equal(14,SeaAttacker.Data.Art.Frames.Length);
        for(int i=0;i<14;i++)
        {
            var actual=SeaAttacker.Data.Art.Frames[i];var expected=sheet.Frames[i];
            Assert.Empty(expected.MissingTiles);
            Assert.Equal(new[]{expected.Left,expected.Top,expected.Width,expected.Height,expected.Origin[0],expected.Origin[1]},
                new[]{actual.Left,actual.Top,actual.Width,actual.Height,actual.OriginX,actual.OriginY});
        }
        string path=Path.Combine(Path.GetTempPath(),"xsharp-sea-attacker-art-"+Guid.NewGuid().ToString("N")+".png");
        try
        {
            PngWriter.Write(path,sheet.Canvas.Width,sheet.Canvas.Height,sheet.Canvas.Pixels);
            var assembly=typeof(SeaAttacker).Assembly;
            using var image=assembly.GetManifestResourceStream(assembly.GetManifestResourceNames().Single(n=>n.EndsWith("Assets.Enemies.SeaAttacker.png")))!;
            using var bytes=new MemoryStream();image.CopyTo(bytes);
            byte[] retained=bytes.ToArray(),generated=File.ReadAllBytes(path);
            Assert.Equal(retained[..33],generated[..33]); // PNG signature/IHDR, independent of zlib encoder version.
            Assert.Equal(InflatedPixels(retained),InflatedPixels(generated));
        }
        finally { File.Delete(path); }
    }
    private static byte[] InflatedPixels(byte[] png)
    {
        using var encoded=new MemoryStream();
        for(int offset=8;offset<png.Length;)
        {
            int count=System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(offset,4));
            if(System.Text.Encoding.ASCII.GetString(png,offset+4,4)=="IDAT")encoded.Write(png,offset+8,count);
            offset+=count+12;
        }
        encoded.Position=0;using var decoded=new MemoryStream();
        using(var zlib=new ZLibStream(encoded,CompressionMode.Decompress))zlib.CopyTo(decoded);
        return decoded.ToArray();
    }
    [SourceRomFact]
    public void ExporterTranslatesAllFiveNativeEmitterEventsWithoutLeakingPackedFields()
    {
        var writer=new XSharp.Exporter.LevelWriter();writer.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!,1);
        using var memory=new MemoryStream();writer.Save(memory);memory.Position=0;
        Assert.Contains(writer.RequiredResourceStates,state=>state.Pal==1);
        using var zip=new ZipArchive(memory,ZipArchiveMode.Read);
        using var entities=JsonDocument.Parse(zip.GetEntry("entities/entities.json")!.Open());
        var emitters=entities.RootElement.EnumerateArray().Where(e=>e.GetProperty("ClassName").GetString()=="logic_sea_attacker_spawner")
            .Select(e=>e.GetProperty("Properties")).ToArray();
        Assert.Equal(5,emitters.Length);
        Assert.Equal(new[]{true,true,false,true,true},emitters.Select(p=>p.GetProperty("ExtendedRise").GetBoolean()));
        Assert.Equal(new[]{1775,1907,2143,2272,2384},emitters.Select(p=>(int)double.Parse(p.GetProperty("origin").GetProperty("x").GetString()!,System.Globalization.CultureInfo.InvariantCulture)));
        Assert.All(emitters,p=>Assert.DoesNotContain(p.EnumerateObject(),v=>v.Name.ToLowerInvariant() is "id" or "subid" or "subtype"));
    }
    [Theory]
    [InlineData(0,1)] [InlineData(1,2)] [InlineData(2,4)] [InlineData(3,4)]
    public void BothBodyFormsRetainTheNativeStandardResistanceRow(byte column,int expected)
    {
        var body=new SeaAttacker();
        var hook=typeof(SeaAttacker).GetMethod("GetWeaponDamage",BindingFlags.Instance|BindingFlags.NonPublic)!;
        body.OriginalControl.Initialize((100,200),200);
        Assert.Equal((FixedSingle)expected,(FixedSingle)hook.Invoke(body,[new Attack(column),(FixedSingle)99])!);
        for(int i=0;i<29;i++)body.OriginalControl.Advance(200,0,0,retire:false);
        Assert.True(body.OriginalControl.Spherical);
        Assert.Equal((FixedSingle)expected,(FixedSingle)hook.Invoke(body,[new Attack(column),(FixedSingle)99])!);
    }
    private sealed class Attack(byte column) : Sprite,INativeWeaponAttack
    {
        public OriginalGame WeaponGame=>OriginalGame.X1;
        public byte NativeWeaponIndex=>column;
    }
}
