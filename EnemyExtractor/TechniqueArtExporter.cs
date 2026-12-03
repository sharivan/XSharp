using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.Tools.Enemies;

/// <summary>Raw player poses used by an original action, independent from the
/// executable host. Source assemblies and inheritance are explicit recipe data.</summary>
public static class TechniqueArtExporter
{
    public static void ExportPlayer(RomImage rom,string output,string name,int table,int[] images,int[] assemblies,int stride)
    {
        string game=rom.Profile.Game.ToUpperInvariant();
        var poses=images.Select(image=>CapsuleWaitArtExporter.ReadRawPose(rom,table,image,stride)).ToArray();
        var frames=new List<SpriteFrame>();
        foreach(int image in images) foreach(int assembly in assemblies)
        {
            var original=SpriteExtractor.Frames(rom,assembly).Frames[image];
            int pose=Array.IndexOf(images,image);
            foreach(var part in original.Parts) for(int y=0;y<part.Size/8;y++) for(int x=0;x<part.Size/8;x++)
                if(!poses[pose].Available[part.Tile+x+y*16]) throw new InvalidDataException("Unloaded technique pose tile.");
            frames.Add(original with {Index=frames.Count,Parts=original.Parts.Select(p=>p with {X=-p.X-p.Size,Flags=p.Flags^0x40}).ToArray()});
        }
        var colors=PlayerCarrierPalette(game);
        var sheet=SpriteExtractor.ComposeSheet(frames,i=>poses[i/assemblies.Length].Tiles,colors);
        Write(rom,output,name,0,sheet,colors,new {Table=table,Images=images,Assemblies=assemblies,Poses=poses.Select(p=>p.Uploads)});
    }

    internal static Rgba[] PlayerCarrierPalette(string game)
    {
        int[][] carrier=[[0,0,0],[224,224,224],[232,224,64],[240,64,16],[120,216,240],[80,160,240],
            [24,88,176],[0,128,248],[0,64,240],[32,48,128],[248,176,128],[184,96,72],[128,64,32],[240,240,240],[152,152,152],[24,24,24]];
        return Enumerable.Range(0,16).Select(i=> {
            int mapped=game=="X3"?i switch {1=>13,13=>1,_=>i}:i;
            var c=carrier[mapped];return new Rgba((byte)c[0],(byte)c[1],(byte)c[2],i==0?(byte)0:(byte)255);
        }).ToArray();
    }

    internal static void Write(RomImage rom,string output,string name,int assembly,
        (RgbaCanvas Canvas,IReadOnlyList<SheetFrame> Frames) sheet,Rgba[] colors,object source)
    {
        if(sheet.Frames.Any(f=>f.MissingTiles.Length!=0))throw new InvalidDataException("Unresolved technique atlas.");
        Directory.CreateDirectory(output);string png=Path.Combine(output,name+".png");
        PngWriter.Write(png,sheet.Canvas.Width,sheet.Canvas.Height,sheet.Canvas.Pixels);
        File.WriteAllText(Path.Combine(output,name+".json"),JsonSerializer.Serialize(new {
            Schema=1,Game=rom.Profile.Game.ToUpperInvariant(),RomSha1=rom.Sha1,SpriteAssembly=assembly,
            Palette=colors.Select(c=>new[]{(int)c.R,c.G,c.B,c.A}),sheet.Frames,Source=source,
            PngSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(png)))
        },new JsonSerializerOptions{WriteIndented=true})+"\n");
    }

    public static void ExportShoryuken(RomImage rom,string output)
    {
        if(rom.Profile.Game!="x2")throw new InvalidDataException("Shoryuken art requires X2 USA.");
        ExportPlayer(rom,output,"ShoryukenPlayerX2",0x059609,[29,109,110,111],[0,0x18,0x5D,0x5E,0x5F],6);
        var tiles=Enumerable.Range(0,512).Select(_=>new byte[64]).ToArray();var available=new bool[512];
        int pointer=0x060000|rom.Number(0x069664+0x1A,2);var uploads=new List<object>();
        for(int i=0;i<16;i++,pointer+=7)
        {
            int length=rom.Number(pointer,2);if(length==65535)break;
            int destination=rom.Number(pointer+2,2),source=rom.Number(pointer+4,3);
            X3CapsuleArtExporter.Upload(tiles,available,rom.Read(source,length),[new(pointer,0,length,destination)]);
            uploads.Add(new{Address=pointer,Bytes=length,Destination=destination,Source=source});
        }
        var frames=SpriteExtractor.Frames(rom,0x40).Frames.Select(f=>f with {
            Parts=f.Parts.Select(p=>p with {X=-p.X-p.Size,Flags=p.Flags^0x40}).ToArray()
        }).ToArray();
        foreach(var f in frames)foreach(var p in f.Parts)for(int y=0;y<p.Size/8;y++)for(int x=0;x<p.Size/8;x++)
            if(!available[p.Tile+x+y*16])throw new InvalidDataException("Unloaded Shoryuken flame tile.");
        var (address,raw)=SpriteExtractor.ReadPalette(rom,0x50);
        var colors=Enumerable.Range(0,16).Select(i=>{int v=raw[i*2]|raw[i*2+1]<<8;
            static byte Expand(int n)=>(byte)((n<<3)|(n>>2));
            return new Rgba(Expand(v&31),Expand(v>>5&31),Expand(v>>10&31),i==0?(byte)0:(byte)255);}).ToArray();
        Write(rom,output,"ShoryukenFlameX2",0x40,SpriteExtractor.ComposeSheet(frames,tiles,colors),colors,
            new {Queue=0x1A,Uploads=uploads,PaletteIndex=0x50,PaletteAddress=address});
    }

    public static void ExportSaber(RomImage rom,string output)
    {
        if(rom.Profile.Game!="x3")throw new InvalidDataException("Z-Saber art requires X3 USA.");
        ExportPlayer(rom,output,"SaberPlayerX3",0x050000|rom.Number(0x06B26C,2),
            Enumerable.Range(0,22).ToArray(),[0x33,0x34,0x35,0x36,0x37],6);
        var originals=SpriteExtractor.Frames(rom,0x4F).Frames;
        var frames=originals.Select(f=>f with {Parts=f.Parts.Select(p=>p with {X=-p.X-p.Size,Flags=p.Flags^0x40}).ToArray()}).ToArray();
        var poses=Enumerable.Range(0,30).Select(image=>image is >=16 and <=21
            ?new CapsuleWaitArtExporter.Pose(Enumerable.Range(0,512).Select(_=>new byte[64]).ToArray(),new bool[512],[],null)
            :CapsuleWaitArtExporter.ReadRawPose(rom,0x05E5EE,image,6,image switch {5=>4,11=>10,_=>(int?)null})).ToArray();
        int contactRequest=0x060000|rom.Number(0x0697AD+0x24,2);var contactUploads=new List<object>();
        for(int row=contactRequest;row<contactRequest+224;row+=7)
        {
            int count=rom.Number(row,2);if((count&1)!=0)break;
            int destination=rom.Number(row+2,2),source=rom.Number(row+4,3);var bytes=rom.Read(source,count);
            for(int image=16;image<=21;image++)
                X3CapsuleArtExporter.Upload(poses[image].Tiles,poses[image].Available,bytes,[new(row,0,count,destination)]);
            contactUploads.Add(new{Address=row,Source=source,Bytes=count,Destination=destination});
        }
        for(int i=0;i<frames.Length;i++)foreach(var p in frames[i].Parts)
        for(int y=0;y<p.Size/8;y++)for(int x=0;x<p.Size/8;x++)
            if(!poses[i].Available[p.Tile+x+y*16])throw new InvalidDataException($"Unloaded saber tile {i}/{p.Tile+x+y*16}.");
        var palette=X3CapsulePaletteExporter.Read(rom,0x40,0x30);
        var raw=palette.Writes.Single(w=>w.Destination==0xB0).Colors;
        static byte Expand(int n)=>(byte)((n<<3)|(n>>2));
        var colors=Enumerable.Range(0,16).Select(i=>new Rgba(Expand(raw[i]&31),Expand(raw[i]>>5&31),Expand(raw[i]>>10&31),i==0?(byte)0:(byte)255)).ToArray();
        Write(rom,output,"SaberWeaponX3",0x4F,SpriteExtractor.ComposeSheet(frames,i=>poses[i].Tiles,colors),colors,
            new {Table=0x05E5EE,Poses=poses.Select(p=>new{p.InheritedImage,p.Uploads}),Palette=palette,
                ContactRequest=0x24,ContactUploads=contactUploads});
        var ready=X3CapsulePaletteExporter.Read(rom,0x13A,0x10);
        var readyRaw=ready.Writes.Single(w=>w.Destination==0x90).Colors;
        var readyColors=Enumerable.Range(0,16).Select(index=>{
            int i=index switch {1=>13,13=>1,_=>index};int value=readyRaw[i];
            return new[]{(value&31)<<3,(value>>5&31)<<3,(value>>10&31)<<3,index==0?0:255};
        }).ToArray();
        File.WriteAllText(Path.Combine(output,"SaberReadyPaletteX3.json"),JsonSerializer.Serialize(new {
            Schema=1,Game="X3",RomSha1=rom.Sha1,Palette=readyColors,Source=ready
        },new JsonSerializerOptions{WriteIndented=true})+"\n");
    }
}
