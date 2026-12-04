namespace XSharp.Tools.Enemies;

public static partial class PlayerWeaponExtractor
{
    public const string TornadoFangId="x3-tornado-fang";

    private static Packet ReadTornadoFang(RomImage rom)
    {
        if(rom.Profile.Game!="x3"||rom.Sha1!=RomImage.Profiles[2].Sha1)
            throw new InvalidDataException("Tornado Fang extraction requires the supported X3 USA ROM.");
        if(rom.Number(0x80F7A8+0x0E*2,2)!=0xF83A||rom.Number(0x80F83B,3)!=0x01A9F6||
           rom.Number(0x80F7A8+0x17*2,2)!=0xF867||rom.Number(0x80F868,3)!=0x01BE58||
           rom.Number(0x06B393)!=0x0E||rom.Number(0x06B39E)!=0x17)
            throw new InvalidDataException("Unreviewed Tornado Fang player-weapon dispatch.");
        var frames=SpriteExtractor.Frames(rom,0x13).Frames;
        if(frames.Count!=42)throw new InvalidDataException("Unreviewed Tornado Fang frame extent.");
        var pose=ReadTornadoFangPose(rom);
        var images=frames.Select(frame=>
        {
            foreach(var part in frame.Parts)for(int y=0;y<part.Size/8;y++)for(int x=0;x<part.Size/8;x++)
                if(!pose.Available[part.Tile+x+y*16])throw new InvalidDataException($"Unloaded Tornado Fang frame{frame.Index} tile{part.Tile+x+y*16:X2}.");
            return new Image(frame.Index,frame,null,pose.Uploads.Select(u=>new Upload(u.Address,u.Source,u.ByteCount,u.DestinationWord,u.Sha256)).ToArray());
        }).ToArray();
        var metadata=NativeAnimationExtractor.Extract(rom,0x13,15);
        var animations=metadata.Entries.Select((entry,selector)=>
        {
            int pc=entry;var seen=new Dictionary<int,int>();var rows=new List<byte[]>();
            while(!seen.ContainsKey(pc))
            {
                if(seen.Count>=256)throw new InvalidDataException("Unbounded Tornado Fang animation.");
                seen.Add(pc,rows.Count);byte[] row=rom.Read(pc,3);
                if(row[0]==0||row[2]>=frames.Count)throw new InvalidDataException("Invalid Tornado Fang animation.");
                rows.Add(row);pc+=3;if((row[1]&128)!=0)pc+=(short)rom.Number(pc,2);
            }
            return new Animation((byte)selector,entry,rows.ToArray(),seen[pc]);
        }).ToArray();
        Palette Colors(string role,int resource,int offset)
        {
            var p=X3CapsulePaletteExporter.Read(rom,resource,offset);
            if(p.Writes.Count!=1||p.Writes[0].Colors.Length!=16)throw new InvalidDataException("Unreviewed Tornado Fang palette program.");
            var w=p.Writes[0];var bytes=w.Colors.SelectMany(c=>new[]{(byte)c,(byte)(c>>8)}).ToArray();
            return new(role,resource,p.DescriptorAddress,w.SourceAddress,w.Destination,Convert.ToHexString(bytes));
        }
        SourceSpan Span(int start,int end,string meaning)=>new(start,end-start,Convert.ToHexString(rom.Read(start,end-start)),meaning);
        return new(TornadoFangId,rom.Sha1,0x13,0x05E5A5,
        [Span(0x80F7A8,0x80F8AC,"Player weapon directory; ordinary0E ->01A9F6 and charged17 ->01BE58. The F8D8 directory is a different projectile pool."),
         Span(0x00DBCC,0x00DC1B,"Player weapon dispatcher and F7A8 indirect call."),
         Span(0x01A9F6,0x01AC82,"Ordinary first/split volley, staged launch, acceleration, contact drilling, reflection and retirement."),
         Span(0x01BE58,0x01C095,"Charged held drill, gun-image attachment, wall contact, periodic debit, debris and cleanup."),
         Span(0x018B99,0x018C24,"Ordinary integer gun-placement service."),
         Span(0x018CA4,0x018CC2,"Signed horizontal/facing remap helpers; M16 BIT10 tests the facing byte11."),
         Span(0x01AF4A,0x01AF85,"Charged retention requires remaining selected-weapon energy and held Shot; interrupted player states retire it."),
         Span(0x04A4CA,0x04A5D9,"Weapon admission, ordinary/charged routing and base/extra fractional energy debits."),
         Span(0x06B352,0x06B3A1,"Native costs, admission limits and ordinary/charged maps. Selection10 costs0100 base plus0200 charged."),
         Span(0x06BA32,0x06BA60,"Ordinary hitbox and three five-byte-row motion paths; signed values and zero-duration terminators."),
         Span(0x06BAEE,0x06BB0A,"Charged pose collision boxes and eligible-target probe box."),
         Span(0x3990A0,0x399166,"Charged player-image lookup and signed gun offsets/image variants."),
         Span(0x02D636,0x02D67A,"Native320x288 draw window, offset32 from camera; next ordinary update removes a previously undrawn shot."),
         Span(0x02D78E,0x02D810,"Signed16.8 integration and byte acceleration service."),
         Span(0x04CEDE,0x04D025,"Receiver row damage, negative response handlers, drill victim cooldown and weapon contact states."),
         Span(0x06E4A5,0x06E55D,"Receiver directory and common damage row; column0E reflects for the common row, column17 is0F."),
         Span(0x00D651,0x00D681,"Selection10 requests palette50 with destination offset30."),
         Span(0x04B6D6,0x04B723,"Selected player palette resource100 +selection."),
         Span(0x0697AD+0x4E,0x0697AD+0x5A,"Selection resident program27 and charged graphic requests29..2C."),
         Span(0x069A2E,0x069A9D,"Raw resident graphics and four charged drill upload phases."),
         Span(0x05E5A5,0x05E5EE,"First36 ordinary poses retain resident graphics; zero DMA descriptor is intentional.")],
            animations,[],images,[Colors("Projectile",0x50,0x30),Colors("Player",0x110,0)],
            "Revision-pinned native controller code, motion/attachment/hitbox data, all42 OAM images,15 animation scripts and selected-weapon raw resident graphics. Charged rotating graphics are retained as source programs; runtime phase presentation is separate.");
    }

    private static CapsuleWaitArtExporter.Pose ReadTornadoFangPose(RomImage rom,int? phase=null)
    {
        var tiles=Enumerable.Range(0,512).Select(_=>new byte[64]).ToArray();var available=new bool[512];
        var uploads=new List<CapsuleWaitArtExporter.Upload>();
        Apply(0x27);
        if(phase.HasValue)Apply(0x29+(phase.Value&3));
        return new(tiles,available,uploads.ToArray(),null);
        void Apply(int request)
        {
            int pointer=0x060000|rom.Number(0x0697AD+request*2,2);
            for(int row=0;row<32;row++,pointer+=7)
            {
                int count=rom.Number(pointer,2);if((count&1)!=0)return;
                if(count==0)throw new InvalidDataException("Empty Tornado Fang raw graphics upload.");
                int destination=rom.Number(pointer+2,2),source=rom.Number(pointer+4,3);byte[] raw=rom.Read(source,count);
                X3CapsuleArtExporter.Upload(tiles,available,raw,[new(pointer,0,count,destination)]);
                uploads.Add(new(pointer,source,count,destination,Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(raw))));
            }
            throw new InvalidDataException("Unterminated Tornado Fang graphics program.");
        }
    }
}
