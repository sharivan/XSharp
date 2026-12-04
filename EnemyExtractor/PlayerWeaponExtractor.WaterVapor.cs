using System.Security.Cryptography;

namespace XSharp.Tools.Enemies;

public static partial class PlayerWeaponExtractor
{
    public const string WaterVaporId = "x2-water-vapor";

    private static Packet ReadWaterVapor(RomImage rom)
    {
        if(rom.Profile.Game!="x2" || rom.Sha1!=RomImage.Profiles[1].Sha1)
            throw new InvalidDataException("Water vapor extraction requires the supported X2 USA ROM.");
        if(rom.Number(0x80F653+0x31*2,2)!=0xF7CC || rom.Number(0x80F7CD,3)!=0x01F177 ||
            !rom.Read(0x86F8B3,5).SequenceEqual(new byte[]{0x0A,0,0x10,0,0xE8}))
            throw new InvalidDataException("Unreviewed large31 or common-graphics binding.");
        var pose=ReadWaterVaporPose(rom);
        var frames=SpriteExtractor.Frames(rom,0x17).Frames;
        if(frames.Count!=32)throw new InvalidDataException("Unreviewed water-vapor frame extent.");
        var images=frames.Select(frame=>
        {
            foreach(var part in frame.Parts)for(int y=0;y<part.Size/8;y++)for(int x=0;x<part.Size/8;x++)
                if(!pose.Available[part.Tile+x+y*16])throw new InvalidDataException("Unloaded water-vapor tile.");
            return new Image(frame.Index,frame,null,[]);
        }).ToArray();
        var metadata=NativeAnimationExtractor.Extract(rom,0x17,8);
        var animations=metadata.Entries.Select((entry,selector)=>
        {
            int pc=entry;var seen=new Dictionary<int,int>();var rows=new List<byte[]>();
            while(!seen.ContainsKey(pc))
            {
                if(seen.Count>=256)throw new InvalidDataException("Unbounded water-vapor animation.");
                seen.Add(pc,rows.Count);byte[] row=rom.Read(pc,3);
                if(row[0]==0||row[2]>=frames.Count)throw new InvalidDataException("Invalid water-vapor script.");
                rows.Add(row);pc+=3;if((row[1]&128)!=0)pc+=(short)rom.Number(pc,2);
            }
            return new Animation((byte)selector,entry,rows.ToArray(),seen[pc]);
        }).ToArray();
        int descriptor=rom.Profile.Graphics+0x0A*5,source=rom.Number(descriptor+2,3),size=rom.Number(descriptor+5,2);
        var decoded=GraphicsDecoder.Decompress(rom.Data.ToArray(),rom.Offset(source),size,"x2");
        var (colors,raw)=SpriteExtractor.ReadPalette(rom,0x1C);
        SourceSpan Span(int start,int end,string meaning)=>new(start,end-start,Convert.ToHexString(rom.Read(start,end-start)),meaning);
        return new(WaterVaporId,rom.Sha1,0x17,0,
            [Span(0x80F6B5,0x80F6B7,"Large31 directory pointer to80F7CC."),
             Span(0x80F7CC,0x80F7D1,"Large31 trampoline to01F177."),
             Span(0x01F177,0x01F1BB,"Large31 initialization, compact/expanding script, upward acceleration and old-marker retirement."),
             Span(0x00D000,0x00D02D,"Large-object pool1818..1D18 dispatches throughF653."),
             Span(0x00DA97,0x00DAB1,"First-free forty-slot large-object allocator."),
             Span(0x86F8B3,0x86F8B9,"Global compressed graphics0A,1000 bytes to6800, with high destination termination bit."),
             Span(descriptor,descriptor+7,"Graphics0A compressed pointer and decoded byte extent in the following descriptor."),
             Span(0x009F03,0x009F0B,"Stage initialization loads palette1C at base20 into OBJ2."),
             Span(0x06837F,0x068384,"Palette1C:16 colors at05B220 and destination80 plus request base20."),
             Span(0x02AB37,0x02AC08,"Submerged small06 plume follows its owner and requests large31 every fourth source frame."),
             Span(0x02B148,0x02B192,"Charged aura requests large31 on even frames; two coordinate RNG draws follow successful allocation.")],
            animations,[],images,[new("Projectile",0x1C,0x06837F,colors,160,Convert.ToHexString(raw))],
            "Shared native sprite17/common graphics0A and OBJ2 palette. Controller and host water/precision integration are separate from extraction.")
        {SharedGraphics=new(0x0A,descriptor,source,size,decoded.ConsumedBytes,0x6800,Convert.ToHexString(SHA256.HashData(decoded.Bytes)))};
    }

    private static CapsuleWaitArtExporter.Pose ReadWaterVaporPose(RomImage rom)
    {
        int descriptor=rom.Profile.Graphics+0x0A*5;
        byte[] raw=GraphicsDecoder.Decompress(rom.Data.ToArray(),rom.Offset(rom.Number(descriptor+2,3)),rom.Number(descriptor+5,2),"x2").Bytes;
        var tiles=Enumerable.Range(0,512).Select(_=>new byte[64]).ToArray();var available=new bool[512];
        X3CapsuleArtExporter.Upload(tiles,available,raw,[new(0x86F8B3,0,raw.Length,0x6800)]);
        return new(tiles,available,[],null);
    }
}
