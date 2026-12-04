namespace XSharp.Tools.Enemies;

public static partial class PlayerWeaponExtractor
{
    public const string CrystalHunterId = "x2-crystal-hunter";

    private static Packet ReadCrystalHunter(RomImage rom)
    {
        if (rom.Profile.Game != "x2" || rom.Sha1 != RomImage.Profiles[1].Sha1)
            throw new InvalidDataException("Crystal Hunter extraction requires the supported X2 USA ROM.");
        // Selection02 maps to ordinary07/charged10. Actor0D/16 is Magnet Mine.
        if (rom.Number(0x06AF62) != 7 || rom.Number(0x06AF6D) != 0x10 ||
            rom.Number(0x80F91B,2) != 0xF97C || rom.Number(0x80F97D,3) != 0x018D1C ||
            rom.Number(0x80F92D,2) != 0xF9A9 || rom.Number(0x80F9AA,3) != 0x019CCF)
            throw new InvalidDataException("Unreviewed Crystal Hunter dispatch.");
        var frames = SpriteExtractor.Frames(rom,0x10).Frames;
        if (frames.Count != 16) throw new InvalidDataException("Unreviewed Crystal Hunter frame extent.");
        var images = frames.Select(frame =>
        {
            var pose = ReadCrystalHunterPose(rom,frame.Index);
            foreach (var part in frame.Parts) for(int y=0;y<part.Size/8;y++) for(int x=0;x<part.Size/8;x++)
                if(!pose.Available[part.Tile+x+y*16]) throw new InvalidDataException($"Unloaded Crystal Hunter frame{frame.Index} tile{part.Tile+x+y*16:X2}.");
            return new Image(frame.Index,frame,pose.InheritedImage,pose.Uploads.Select(u=>
                new Upload(u.Address,u.Source,u.ByteCount,u.DestinationWord,u.Sha256)).ToArray());
        }).ToArray();
        var metadata = NativeAnimationExtractor.Extract(rom,0x10,6);
        var animations = metadata.Entries.Select((entry,selector)=>
        {
            int pc=entry;var seen=new Dictionary<int,int>();var rows=new List<byte[]>();
            while(!seen.ContainsKey(pc))
            {
                if(seen.Count>=256)throw new InvalidDataException("Unbounded Crystal Hunter script.");
                seen.Add(pc,rows.Count);byte[] row=rom.Read(pc,3);
                if(row[0]==0||row[2]>=frames.Count)throw new InvalidDataException("Invalid Crystal Hunter script.");
                rows.Add(row);pc+=3;if((row[1]&128)!=0)pc+=(short)rom.Number(pc,2);
            }
            return new Animation((byte)selector,entry,rows.ToArray(),seen[pc]);
        }).ToArray();
        Palette Colors(string role,int resource,int slot)
        {
            int descriptor=0x060000|rom.Number(0x06817A+resource,2);
            if(rom.Number(descriptor)!=16||rom.Number(descriptor+4)!=0)throw new InvalidDataException("Unreviewed Crystal Hunter palette.");
            var (address,raw)=SpriteExtractor.ReadPalette(rom,resource);
            return new(role,resource,descriptor,address,slot,Convert.ToHexString(raw));
        }
        SourceSpan Span(int start,int end,string meaning)=>new(start,end-start,Convert.ToHexString(rom.Read(start,end-start)),meaning);
        return new(CrystalHunterId,rom.Sha1,0x10,0x059D28,
            [Span(0x06AF22,0x06AF82,"Admission counts, base/additional charge costs and selection02 actor07/10 mapping."),
             Span(0x80F90D,0x80F9EA,"Weapon directory and Crystal Hunter trampolines."),
             Span(0x018D1C,0x018FDB,"Ordinary launch, reflection, target attachment, falling crystal, dash shatter and cleanup."),
             Span(0x08DA9B,0x08DBAC,"Common damage response: actor07 target pointer, reflection80 and accepted contact/attachment states."),
             Span(0x00DA22,0x00DA51,"Common enemy initialization defaults to resistance row3."),
             Span(0x06F3A4,0x06F3AC,"Resistance-row offsets1/2/3 into tableF3A4."),
             Span(0x06F40A,0x06F4EE,"Rows1/2/3: Crystal Hunter column07 is01/80/80. Compatibility is an authored response, not a hitbox-size threshold."),
             Span(0x079051,0x07909E,"Scriver initialization explicitly selects row1."),
             Span(0x058C1F,0x058C45,"Disk Boy body initialization selects row1; its shield has a separate receiver."),
             Span(0x29AE93,0x29AEBE,"Aclanda body initialization explicitly selects row3."),
             Span(0x07DECC,0x07DF38,"Barite Laser retains common row3."),
             Span(0x01BBF9,0x01BC17,"Pararoid V1 explicitly selects row1."),
             Span(0x01B490,0x01B4B0,"Pararoid R5 explicitly selects row1."),
             Span(0x01BDE2,0x01BE15,"Hanged Reploid explicitly selects row2."),
             Span(0x07A570,0x07A580,"Garakuta body selects row3."),
             Span(0x07A66B,0x07A67B,"Garakuta reconstruction selects row2; both rows reflect Crystal Hunter."),
             Span(0x019CCF,0x019F1D,"Charged initialization,180-update screen transition,240-admitted-update slowdown and cleanup."),
             Span(0x06B7D2,0x06B83D,"Charged BG1VOFS HDMA descriptor, alternate indirect tables and ripple expansion words."),
             Span(0x088303,0x08832B,"NMI publishes the prepared0952 HDMA table to0902 after enabling the channel."),
             Span(0x00CE73,0x00CF4F,"Transition1F25..2B selects frozen actor dispatchers, suppressing player/camera work while the logic clock still advances."),
             Span(0x00D0A0,0x00D107,"Weapon dispatcher retains special negative-status actors during the transition; ordinary controllers and sprite submission are distinct."),
             Span(0x008F7A,0x008FDB,"Gameplay gate: increment active1F32, retain bit80 and skip the entire gameplay update on mask1F33."),
             Span(0x0098D6,0x009947,"Second gameplay-loop entry uses the same native slowdown gate."),
             Span(0x06B694,0x06B6AE,"Ordinary, dash-break and frozen collision boxes; default0340/0000 and upward0300/0140 launch velocities."),
             Span(0x01F068,0x01F139,"Small08 shatter fragments: paletteFF retention, sprite10 selectors4/5, two-RNG velocities and gravity30."),
             Span(0x06EBCC,0x06EBD4,"Fragment variants25/26 select sprite10 scripts4/5."),
             Span(0x06EE38,0x06EE58,"Eight horizontal and eight native vertical shatter velocities."),
             Span(0x06B0D6,0x06B0DE,"Shatter drop row8: equal small/large health probabilities."),
             Span(0x01892B,0x018963,"Shared player/gun placement."),
             Span(0x008707,0x0087A5,"Raw graphics DMA service."),
             Span(0x0696A4,0x0696A6,"Selection02 loads raw graphics program40 at069788."),
             Span(0x069788,0x0697A5,"Four resident raw uploads provide the launch and frozen-crystal tiles."),
             Span(0x00CB7E,0x00CBDA,"Selection02 requests projectile42 and player102 palettes.")],
            animations,[],images,[Colors("Projectile",0x42,176),Colors("Player",0x102,144)],
            "Native ordinary/frozen geometry, scripts, raw DMA and charged timing code. Runtime receiver, time gating and screen-distortion integration require separate validation.");
    }

    private static CapsuleWaitArtExporter.Pose ReadCrystalHunterPose(RomImage rom,int image)
    {
        // Unlike Speed Burner, image0 has no DMA. Selection02's graphics
        // program40 supplies launch/frozen tiles before the actor is created.
        var tiles=Enumerable.Range(0,512).Select(_=>new byte[64]).ToArray();var available=new bool[512];
        var uploads=new List<CapsuleWaitArtExporter.Upload>();
        int pointer=0x060000|rom.Number(0x0696A4,2);
        for(int row=0;;row++,pointer+=7)
        {
            int count=rom.Number(pointer,2);if((count&1)!=0)break;
            if(row>=16||count==0)throw new InvalidDataException("Unterminated Crystal Hunter graphics program.");
            int destination=rom.Number(pointer+2,2),source=rom.Number(pointer+4,3);
            byte[] raw=rom.Read(source,count);
            X3CapsuleArtExporter.Upload(tiles,available,raw,[new(pointer,0,count,destination)]);
            uploads.Add(new(pointer,source,count,destination,Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(raw))));
        }
        int dma=0x050000|((0x9D28+rom.Number(0x059D28+image*2,2))&65535);
        int? prior=image is 1 or 2 or 4 or 5 ? 3 : null;
        if(rom.Number(dma)!=0 || prior.HasValue)
        {
            var pose=CapsuleWaitArtExporter.ReadRawPose(rom,0x059D28,image,6,prior);
            for(int i=0;i<available.Length;i++)if(pose.Available[i]){tiles[i]=pose.Tiles[i];available[i]=true;}
            uploads.AddRange(pose.Uploads);
        }
        return new(tiles,available,uploads.ToArray(),prior);
    }
}
