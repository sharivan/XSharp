using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace XSharp.Tools.Enemies;

/// <summary>Native small17 bubble OAM, not a copy of the Gulpfer body.</summary>
public static class X1GulpferArtExporter
{
    public static void Export(RomImage rom,string output)
    {
        if(rom.Sha1!="449A00631208FBCC8D58209E66D0D488674B7FB1")throw new InvalidDataException("Unsupported Gulpfer ROM revision.");
        var contexts=SpriteExtractor.ResourceContexts(rom)[0x29];
        if(!contexts.Any(c=>c.Level==1 && c.PaletteIndex==0x82 && c.VramWord==0x1D00))
            throw new InvalidDataException("Missing native Octopus bubble graphics/palette binding.");
        int graphics=rom.Profile.Graphics+0x29*5;
        var raw=GraphicsDecoder.Decompress(rom.Data.ToArray(),rom.Offset(rom.Number(graphics+2,3)),rom.Number(graphics,2),"x1").Bytes;
        var palette=SpriteExtractor.ReadPalette(rom,0x82);
        var sheet=SpriteExtractor.ComposeSheet(SpriteExtractor.Frames(rom,0x2B).Frames.Take(12).ToArray(),GraphicsDecoder.Tiles4Bpp(raw),GraphicsDecoder.Palette(palette.Raw));
        if(sheet.Frames.Count!=12 || sheet.Frames.Any(f=>f.MissingTiles.Length!=0))throw new InvalidDataException("Incomplete Gulpfer bubbles.");
        Directory.CreateDirectory(output);
        string image=Path.Combine(output,"GulpferBubble.png");PngWriter.Write(image,sheet.Canvas.Width,sheet.Canvas.Height,sheet.Canvas.Pixels);
        var frames=sheet.Frames.Select(f=>new{f.Left,f.Top,f.Width,f.Height,OriginX=f.Origin[0],OriginY=f.Origin[1]}).ToArray();
        int[][] colors=GraphicsDecoder.Palette(palette.Raw).Select(c=>new[]{(int)c.R,c.G,c.B,c.A}).ToArray();
        var document=new{Game="x1",RomSha1=rom.Sha1,SpriteAssembly=0x2B,Graphics=0x29,PaletteIndex=0x82,
            Palette=colors,Frames=frames,Animations=NativeAnimationExtractor.Extract(rom,0x2B,2),
            PngSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(image)))};
        File.WriteAllText(Path.Combine(output,"GulpferBubble.json"),JsonSerializer.Serialize(document,new JsonSerializerOptions{WriteIndented=true})+"\n",new UTF8Encoding(false));
    }
}
