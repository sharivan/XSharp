using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Serialization;
using XSharp.Tools.Enemies;
using Xunit;
using Canvas = XSharp.Engine.Players.X1CapsuleDialogueCanvas;
using Text = XSharp.Engine.Players.X1CapsuleDialogueTextControl;

namespace XSharp.Tests;

public sealed class X1CapsuleDialogueCanvasTests
{
    private static byte[] Asset(string name) => File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures/Capsules",name));
    private static Canvas New() => new(Asset("ArmorCapsuleFontX1.bin"), Asset("ArmorCapsuleTextPaletteX1.bin"));

    [Theory]
    [InlineData(false,false)] [InlineData(true,false)] [InlineData(false,true)] [InlineData(true,true)]
    public void EveryFontTileMatchesIndependentTwoBitplaneAndPaletteDecoding(bool flipX, bool flipY)
    {
        var canvas = New(); byte[] font=Asset("ArmorCapsuleFontX1.bin"), palette=Asset("ArmorCapsuleTextPaletteX1.bin");
        canvas.Apply(Enumerable.Range(0,Canvas.TileCount).Select(tile => new Text.Command(Text.CommandKind.WriteTile,
            (ushort)(0x800 + tile/16*32 + tile%16), (ushort)(tile | (flipX?16384:0) | (flipY?32768:0)))).ToArray());
        uint[] pixels = new uint[Canvas.Width*Canvas.Height]; canvas.Render(pixels);
        for(int tile=0;tile<Canvas.TileCount;tile++)
            for(int y=0;y<8;y++)
                for(int x=0;x<8;x++)
                {
                    int px=flipX?7-x:x, py=flipY?7-y:y;
                    int color=(font[tile*16+py*2]>>(7-px)&1) | (font[tile*16+py*2+1]>>(7-px)&1)<<1;
                    uint expected=0;
                    if(color!=0)
                    {
                        int word=palette[color*2] | palette[color*2+1]<<8;
                        uint Channel(int shift) { uint v=(uint)(word>>shift&31); return v*8+(v/4); }
                        expected=0xFF000000 | Channel(0)<<16 | Channel(5)<<8 | Channel(10);
                    }
                    Assert.Equal(expected,pixels[(tile/16*8+y)*Canvas.Width+tile%16*8+x]);
                }
    }

    [Fact]
    public void EnglishFontMatchesIndependentDecompressionAndRetainsNativeSixteenTileBias()
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/x1-capsule-dialogue-source.json")));
        var span = receipt.RootElement.GetProperty("source").EnumerateArray().Single(s => s.GetProperty("address").GetString() == "9CE9B4");
        byte[] packed = Convert.FromHexString(span.GetProperty("bytes").GetString()!);
        var decoded = XSharp.Tools.Enemies.GraphicsDecoder.Decompress(packed, 0, 0xF00, "x1");
        byte[] font = Asset("ArmorCapsuleFontX1.bin");
        Assert.Equal(packed.Length, decoded.ConsumedBytes);
        Assert.All(font[..256], value => Assert.Equal((byte)0, value));
        Assert.Equal(decoded.Bytes, font[256..]);
        // Glyph41 is Latin A, not the unrelated raw Japanese resource0E.
        Assert.Equal(Convert.FromHexString("027E3A7E6622FE023AFE22E6E6E60000"), font[(65 * 16)..(66 * 16)]);
    }

    [Fact]
    public void ScrollClearsAndSavedCanvasPreserveTheNativeWordAddressing()
    {
        var canvas=New();
        canvas.Apply([new(Text.CommandKind.WriteTile,0x8A6,65)]);
        uint[] original=new uint[Canvas.Width*Canvas.Height]; canvas.Render(original);
        Assert.Contains(original,v => v!=0);
        canvas.Apply([new(Text.CommandKind.Scroll,0,8)]);
        uint[] shifted=new uint[original.Length]; canvas.Render(shifted);
        for(int y=0;y<Canvas.Height-8;y++)
            Assert.Equal(original.AsSpan((y+8)*Canvas.Width,Canvas.Width).ToArray(),shifted.AsSpan(y*Canvas.Width,Canvas.Width).ToArray());
        using var stream=new MemoryStream(); using var binary=new BinarySerializer(stream);
        binary.WriteObject(canvas); stream.Position=0;
        var restored=Assert.IsType<Canvas>(binary.ReadObject()); binary.Resolve();
        uint[] replay=new uint[original.Length]; restored.Render(replay);
        Assert.Equal(shifted,replay); Assert.Equal((ushort)8,restored.ScrollOffset);
        restored.Apply([new(Text.CommandKind.ClearRow,0x8A0,0)]); restored.Render(replay);
        Assert.All(replay,v => Assert.Equal(0u,v));
    }

    [Fact]
    public void ExtractedFontAndPaletteMatchTheRecordedNativeResourceTransfers()
    {
        using var asset=JsonDocument.Parse(Asset("ArmorCapsuleDialogueX1.json"));
        var font=asset.RootElement.GetProperty("Font");
        Assert.Equal("BG3",font.GetProperty("HardwareLayer").GetString());
        Assert.Equal(2,font.GetProperty("BitsPerPixel").GetInt32());
        Assert.Equal(font.GetProperty("FontSha256").GetString(),Convert.ToHexString(SHA256.HashData(Asset("ArmorCapsuleFontX1.bin"))));
        Assert.Equal(font.GetProperty("PaletteSha256").GetString(),Convert.ToHexString(SHA256.HashData(Asset("ArmorCapsuleTextPaletteX1.bin"))));
    }

    [Fact]
    public void FirstNativeMessagePageRendersThroughTheInterpreterAndPreparedFont()
    {
        var bytes=(byte[])X1CapsuleDialogueTextTests.Programs().First()[1];
        var text=new Text(bytes); var canvas=New();
        for(int tick=0;text.Snapshot.Phase!=Text.Phase.PageWait;tick++)
        {
            Assert.True(tick<2000);
            canvas.Apply(text.Advance(new(Frame:(byte)tick)).Commands);
        }
        uint[] pixels=new uint[Canvas.Width*Canvas.Height]; canvas.Render(pixels);
        Assert.True(pixels.Count(p => p!=0)>100);
        if(Environment.GetEnvironmentVariable("XSHARP_CAPSULE_TEXT_PREVIEW") is { Length: >0 } path)
        {
            byte[] rgba=new byte[pixels.Length*4];
            for(int i=0;i<pixels.Length;i++)
            {
                rgba[i*4]=(byte)(pixels[i]>>16); rgba[i*4+1]=(byte)(pixels[i]>>8);
                rgba[i*4+2]=(byte)pixels[i]; rgba[i*4+3]=(byte)(pixels[i]>>24);
            }
            PngWriter.Write(path,Canvas.Width,Canvas.Height,rgba);
        }
    }

    [Fact]
    public void MalformedDrawingBatchesDoNotPartiallyChangeThePreparedSurface()
    {
        var canvas=New();
        Assert.Throws<ArgumentException>(() => new Canvas([],[]));
        foreach(var invalid in new Text.Command[] { new(Text.CommandKind.WriteTile,0x7FF,65),
            new(Text.CommandKind.WriteTile,0x800,256),new(Text.CommandKind.ClearRow,0x801,0),new((Text.CommandKind)255,0,0) })
        {
            Assert.Throws<ArgumentException>(() => canvas.Apply([new(Text.CommandKind.Scroll,0,8),invalid]));
            Assert.Equal((ushort)0,canvas.ScrollOffset);
        }
        Assert.Throws<ArgumentException>(() => canvas.Render(new uint[10]));
    }

    [Fact]
    public void WindowCompositionUsesInclusiveHorizontalAndCountedVerticalEdges()
    {
        var canvas=New(); uint[] pixels=new uint[Canvas.Width*Canvas.Height];
        canvas.RenderWindow(pixels,new(128,80,88,48));
        Assert.Equal(177*96,pixels.Count(p => p==0xFF000000));
        Assert.Equal(0u,pixels[31*256+40]); Assert.Equal(0xFF000000u,pixels[32*256+40]);
        Assert.Equal(0xFF000000u,pixels[127*256+216]); Assert.Equal(0u,pixels[128*256+216]);
        canvas.RenderWindow(pixels,null); Assert.All(pixels,p => Assert.Equal(0u,p));
        canvas.RenderWindow(pixels,new(128,80,0,1)); Assert.Equal(2,pixels.Count(p => p!=0));
    }
}
