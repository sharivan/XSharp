using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.Tools.Enemies;

/// <summary>Hadouken's raw player DMA and resident weapon tiles, with the
/// source OAM pivots retained. Does not require an emulator or rendering API.</summary>
public static class HadoukenArtExporter
{
    public static void Export(RomImage rom, string output)
    {
        if (rom.Profile.Game != "x1") throw new InvalidDataException("Hadouken art requires X1 USA.");
        var layers = new[] { 0, 0x18, 0x5D, 0x5E, 0x5F };
        var poses = new[] { 82, 83, 84 }.Select(i => CapsuleWaitArtExporter.ReadRawPose(rom, 0x85A597, i, 5, i == 83 ? 82 : null)).ToArray();
        var frames = new List<SpriteFrame>();
        foreach (int image in new[] { 82, 83, 84 })
        foreach (int assembly in layers)
        {
            var source = SpriteExtractor.Frames(rom, assembly).Frames[image];
            frames.Add(source with { Index = frames.Count, Parts = source.Parts.Select(p => p with { X = -p.X - p.Size, Flags = p.Flags ^ 0x40 }).ToArray() });
        }
        int[][] carrier = [[0,0,0],[224,224,224],[232,224,64],[240,64,16],[120,216,240],[80,160,240],
            [24,88,176],[0,128,248],[0,64,240],[32,48,128],[248,176,128],[184,96,72],[128,64,32],[240,240,240],[152,152,152],[24,24,24]];
        var colors = carrier.Select((c,i) => new Rgba((byte)c[0],(byte)c[1],(byte)c[2],i == 0 ? (byte)0 : (byte)255)).ToArray();
        var player = SpriteExtractor.ComposeSheet(frames, i => poses[i / 5].Tiles, colors);
        Validate(frames, i => poses[i / 5].Available);
        Write("HadoukenPlayerX1", 0, player, colors, new { Table = 0x85A597, Images = new[] {82,83,84}, Layers = layers,
            Poses = poses.Select(p => new {p.InheritedImage,p.Uploads}) });

        var tiles = Enumerable.Range(0,512).Select(_ => new byte[64]).ToArray();
        var available = new bool[512];
        var uploads = new List<object>();
        // $85:A963/A968 are the two resident Hadouken uploads. The second
        // begins at tile48, leaving the intentional gap40..47 unresolved.
        foreach (int descriptor in new[] {0x85A963,0x85A968})
        {
            int count = rom.Number(descriptor) * 16, source = rom.Number(descriptor+1,3), destination = rom.Number(descriptor+4) << 8;
            var bytes = rom.Read(source,count);
            X3CapsuleArtExporter.Upload(tiles,available,bytes,[new(descriptor,0,count,destination & 0x7FFF)]);
            uploads.Add(new {Descriptor=descriptor,Source=source,Bytes=count,Destination=destination & 0x7FFF,Sha256=Convert.ToHexString(SHA256.HashData(bytes))});
        }
        var projectileFrames = SpriteExtractor.Frames(rom,0xAB).Frames.Select(f => f with {
            Parts=f.Parts.Select(p=>p with {X=-p.X-p.Size,Flags=p.Flags^0x40}).ToArray()
        }).ToArray();
        Validate(projectileFrames,_ => available);
        var (paletteAddress,raw) = SpriteExtractor.ReadPalette(rom,0x40);
        colors = Enumerable.Range(0,16).Select(i => {
            int value=raw[i*2]|raw[i*2+1]<<8;
            static byte Expand(int n) => (byte)((n<<3)|(n>>2));
            return new Rgba(Expand(value&31),Expand(value>>5&31),Expand(value>>10&31),i==0?(byte)0:(byte)255);
        }).ToArray();
        Write("HadoukenProjectileX1",0xAB,SpriteExtractor.ComposeSheet(projectileFrames,tiles,colors),colors,
            new {Uploads=uploads,PaletteIndex=0x40,PaletteAddress=paletteAddress});

        void Validate(IReadOnlyList<SpriteFrame> source, Func<int,bool[]> resident)
        {
            for (int i=0;i<source.Count;i++) foreach(var part in source[i].Parts)
            for(int y=0;y<part.Size/8;y++) for(int x=0;x<part.Size/8;x++)
            {
                int tile=part.Tile+x+y*16;
                if(tile<0||tile>=512||!resident(i)[tile]) throw new InvalidDataException($"Unresolved Hadouken tile {i}/{tile}.");
            }
        }
        void Write(string name,int assembly,(RgbaCanvas Canvas,IReadOnlyList<SheetFrame> Frames) sheet,Rgba[] palette,object source)
        {
            Directory.CreateDirectory(output);
            string png=Path.Combine(output,name+".png");
            PngWriter.Write(png,sheet.Canvas.Width,sheet.Canvas.Height,sheet.Canvas.Pixels);
            File.WriteAllText(Path.Combine(output,name+".json"),JsonSerializer.Serialize(new {
                Schema=1,Game="X1",RomSha1=rom.Sha1,SpriteAssembly=assembly,Palette=palette.Select(c=>new[]{(int)c.R,c.G,c.B,c.A}),
                sheet.Frames,Source=source,PngSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(png)))
            },new JsonSerializerOptions{WriteIndented=true})+"\n");
        }
    }
}
