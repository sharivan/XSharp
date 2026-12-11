using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class LiftCannonArtTests
{
    private sealed class SourceFactAttribute:FactAttribute
    {
        public SourceFactAttribute(){if(!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))Skip="Provide pinned X1 ROM.";}
    }
    [SourceFact]
    public void GunPlatformColumnAndBulletHaveAllFifteenNativePixelsAndOrigins()
    {
        var rom=RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1",rom.Sha1);
        Assert.Contains(SpriteExtractor.ResourceContexts(rom)[0x87],c=>c.Level==5 && c.PaletteIndex==0x182);
        int at=rom.Profile.Graphics+0x87*5;
        var raw=GraphicsDecoder.Decompress(rom.Data.ToArray(),rom.Offset(rom.Number(at+2,3)),rom.Number(at,2),"x1").Bytes;
        var palette=GraphicsDecoder.Palette(SpriteExtractor.ReadPalette(rom,0x182).Raw);
        var expected=SpriteExtractor.ComposeSheet(SpriteExtractor.Frames(rom,0x8D).Frames,GraphicsDecoder.Tiles4Bpp(raw),palette);
        Assert.Equal(15,expected.Frames.Count);Assert.All(expected.Frames,f=>Assert.Empty(f.MissingTiles));
        string root=Path.Combine(AppContext.BaseDirectory,"Fixtures/LiftCannon");var png=File.ReadAllBytes(Path.Combine(root,"LiftCannon.png"));
        Assert.Equal(expected.Canvas.Width,BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16)));
        Assert.Equal(expected.Canvas.Height,BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(20)));
        using var compressed=new MemoryStream();
        for(int p=8;p<png.Length;){int length=BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(p));if(Encoding.ASCII.GetString(png,p+4,4)=="IDAT")compressed.Write(png,p+8,length);p+=length+12;}
        compressed.Position=0;using var zlib=new ZLibStream(compressed,CompressionMode.Decompress);using var decoded=new MemoryStream();zlib.CopyTo(decoded);
        byte[] rows=decoded.ToArray();int stride=expected.Canvas.Width*4;
        Assert.Equal((stride+1)*expected.Canvas.Height,rows.Length);
        for(int y=0;y<expected.Canvas.Height;y++){Assert.Equal(0,rows[y*(stride+1)]);Assert.Equal(expected.Canvas.Pixels.AsSpan(y*stride,stride).ToArray(),rows.AsSpan(y*(stride+1)+1,stride).ToArray());}
        using var metadata=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"LiftCannon.json")));
        foreach(var f in expected.Frames)
        {
            var actual=metadata.RootElement.GetProperty("Frames")[f.Index];
            Assert.Equal(new[]{f.Left,f.Top,f.Width,f.Height,f.Origin[0],f.Origin[1]},new[]{"Left","Top","Width","Height","OriginX","OriginY"}.Select(k=>actual.GetProperty(k).GetInt32()));
        }
    }
}
