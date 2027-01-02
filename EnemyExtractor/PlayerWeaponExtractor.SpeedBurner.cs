namespace XSharp.Tools.Enemies;

public static partial class PlayerWeaponExtractor
{
    public const string SpeedBurnerId = "x2-speed-burner";
    public const string ChargedSpeedBurnerId = "x2-speed-burner-aura";
    private static Packet ReadSpeedBurner(RomImage rom, bool aura)
    {
        if (rom.Profile.Game != "x2" || rom.Sha1 != RomImage.Profiles[1].Sha1)
            throw new InvalidDataException("Speed Burner extraction requires the supported X2 USA ROM.");
        if (rom.Number(0x80F929,2)!=0xF99F || rom.Number(0x80F9A0,3)!=0x02ADB5 ||
            rom.Number(0x80F93B,2)!=0xF9CC || rom.Number(0x80F9CD,3)!=0x02B04C ||
            rom.Number(0x80F9F6,2)!=0xFA1E || rom.Number(0x80FA1F,3)!=0x02AAA4)
            throw new InvalidDataException("Unreviewed Speed Burner dispatch.");
        int sheet=aura?0x26:0x25, dma=aura?0x05A1AA:0x05A139, count=aura?3:17;
        var frames=SpriteExtractor.Frames(rom,sheet).Frames;
        if(frames.Count!=count) throw new InvalidDataException("Unreviewed Speed Burner frame extent.");
        var images=frames.Select(frame=>
        {
            var pose=ReadSpeedBurnerPose(rom,aura,frame.Index);
            foreach(var part in frame.Parts) for(int y=0;y<part.Size/8;y++) for(int x=0;x<part.Size/8;x++)
                if(!pose.Available[part.Tile+x+y*16]) throw new InvalidDataException($"Unloaded Speed Burner frame{frame.Index} tile{part.Tile+x+y*16:X2}.");
            return new Image(frame.Index,frame,pose.InheritedImage,pose.Uploads.Select(u=>new Upload(u.Address,u.Source,u.ByteCount,u.DestinationWord,u.Sha256)).ToArray());
        }).ToArray();
        var metadata=NativeAnimationExtractor.Extract(rom,sheet,aura?1:9);
        var animations=metadata.Entries.Select((entry,selector)=>
        {
            int pc=entry;var seen=new Dictionary<int,int>();var rows=new List<byte[]>();
            while(!seen.ContainsKey(pc))
            {
                if(seen.Count>=256) throw new InvalidDataException("Unbounded Speed Burner animation.");
                seen.Add(pc,rows.Count); byte[] row=rom.Read(pc,3);
                if(row[0]==0 || row[2]>=count) throw new InvalidDataException("Invalid Speed Burner animation.");
                rows.Add(row);pc+=3;if((row[1]&128)!=0) pc+=(short)rom.Number(pc,2);
            }
            return new Animation((byte)selector,entry,rows.ToArray(),seen[pc]);
        }).ToArray();
        Palette Colors(string role,int resource)
        {
            int descriptor=0x060000|rom.Number(0x06817A+resource,2);
            if(rom.Number(descriptor)!=16 || rom.Number(descriptor+4)!=0) throw new InvalidDataException("Unreviewed Speed Burner palette.");
            var(address,raw)=SpriteExtractor.ReadPalette(rom,resource);
            return new(role,resource,descriptor,address,role=="Projectile"?176:144,Convert.ToHexString(raw));
        }
        SourceSpan Span(int a,int end,string meaning)=>new(a,end-a,Convert.ToHexString(rom.Read(a,end-a)),meaning);
        return new(aura?ChargedSpeedBurnerId:SpeedBurnerId,rom.Sha1,sheet,dma,
        [Span(0x80F90D,0x80F9EA,"Ordinary0E, water alias23 and charged17 weapon dispatch."),
         Span(0x02ADB5,0x02B04C,"Ordinary fireball, ground flames, impact, water transition, trail allocation and placement."),
         Span(0x02B04C,0x02B192,"Charged aura, alternate contact gate, player following, palette requests and submerged bubble allocation."),
         Span(0x08962F,0x08969A,"Native player action table:5C ground burner,5E airborne burner."),
         Span(0x08AC7E,0x08ADAC,"Native ground/air charged movement, signed timer, wall/opposite/jump/support exits and0475 speed."),
         Span(0x80F9EA,0x80FA37,"Small-pool directory:06 reaches02AAA4 through80FA1E. Entry04, not06, reaches0184E7."),
         Span(0x02AAA4,0x02AC08,"Small06: five-RNG dry trail with sprite25/selectors03/04, timer20 and odd-frame drawing; variants80/81 follow their weapon and emit actor31 bubbles."),
         Span(0x06B5A7,0x06B5DA,"Submerged plume cyclic velocity/priority records and variant phase offsets."),
         Span(0x00D98D,0x00DA02,"Native movement helpers: D9AF integrates XY without changing VY; D9E3 integrates X only."),
         Span(0x06B7B4,0x06B7C8,"Ordinary animation-dependent and ground-flame collision half-extents."),
         Span(0x06BA39,0x06BA3D,"Charged aura collision box."),
         Span(0x06AF28,0x06AF82,"Base/additional charge costs and actor mapping."),
         Span(0x00CB7E,0x00CBDA,"Weapon selection10 requests projectile50/player110 palettes."),
         Span(0x008707,0x0087A5,"Graphics service: seven-byte count16/VRAM16/source24 records, odd-count terminator."),
         Span(0x0696B2,0x0696B4,"Selection10 uses graphics program4E; pointer to06980D."),
         Span(0x06980D,0x069823,"Program4E uploads64 bytes2CFC60 to6280,64 bytes2CFCA0 to6380 and192 bytes2B8000 to6420. Small06 uses the resident ordinary sprite25, not sprite48.")],
        animations,[],images,[Colors("Projectile",0x50),Colors("Player",0x110),Colors("Charge1",0x28),Colors("Charge2",0x2A)],
        "Source controllers, native animation/OAM and self-contained raw DMA. Small06 dry/submerged paths share sprite25; large31 vapor has its own shared-graphics packet. Full original-game frame parity remains separate.");
    }
    private static CapsuleWaitArtExporter.Pose ReadSpeedBurnerPose(RomImage rom,bool aura,int image)
    {
        int table=aura?0x05A1AA:0x05A139;
        var pose=CapsuleWaitArtExporter.ReadRawPose(rom,table,image,6,!aura ? image switch {13=>12,15=>14,_=>(int?)null}:null);
        if(aura || image==6) return pose;
        // The last impact frame reloads only $38..3D. Its lone $2B cell
        // survives from image 14 through 15 (no upload), not from launch.
        int previous = image == 16 ? 14 : 6;
        var resident = CapsuleWaitArtExporter.ReadRawPose(rom, table, previous, 6);
        bool inherited = false;
        for (int i = 0; i < pose.Available.Length; i++)
        {
            if (pose.Available[i] || !resident.Available[i]) continue;
            pose.Available[i] = true;
            pose.Tiles[i] = resident.Tiles[i];
            inherited = true;
        }
        return inherited ? pose with
        {
            InheritedImage = pose.InheritedImage ?? previous,
            Uploads = resident.Uploads.Concat(pose.Uploads).ToArray()
        } : pose;
    }
}
