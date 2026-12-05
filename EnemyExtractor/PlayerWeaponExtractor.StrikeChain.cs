namespace XSharp.Tools.Enemies;

public static partial class PlayerWeaponExtractor
{
    public const string StrikeChainId = "x2-strike-chain";

    private static Packet ReadStrikeChain(RomImage rom)
    {
        if (rom.Profile.Game != "x2" || rom.Sha1 != RomImage.Profiles[1].Sha1)
            throw new InvalidDataException("Strike Chain extraction requires the supported X2 USA ROM.");
        if (rom.Number(0x80F925, 2) != 0xF995 || rom.Number(0x80F996, 3) != 0x019816 ||
            rom.Number(0x80F937, 2) != 0xF9C2 || rom.Number(0x80F9C3, 3) != 0x01A6A4 ||
            rom.Number(0x06AF67) != 12 || rom.Number(0x06AF72) != 21)
            throw new InvalidDataException("Unreviewed Strike Chain actor bindings.");
        SourceSpan Span(int start, int end, string meaning) => new(start, end-start,
            Convert.ToHexString(rom.Read(start,end-start)),meaning);
        var frames = SpriteExtractor.Frames(rom, 0x47).Frames;
        if (frames.Count != 24) throw new InvalidDataException("Unreviewed Strike Chain frame extent.");
        var images = frames.Select(frame =>
        {
            var pose = ReadChainPose(rom,frame.Index);
            foreach(var part in frame.Parts) for(int y=0;y<part.Size/8;y++) for(int x=0;x<part.Size/8;x++)
                if(!pose.Available[part.Tile+x+y*16])
                    throw new InvalidDataException($"Unloaded Strike Chain image{frame.Index} tile{part.Tile+x+y*16:X2}.");
            return new Image(frame.Index,frame,pose.InheritedImage,pose.Uploads.Select(u=>
                new Upload(u.Address,u.Source,u.ByteCount,u.DestinationWord,u.Sha256)).ToArray());
        }).ToArray();
        var metadata = NativeAnimationExtractor.Extract(rom,0x47,11);
        var animations = metadata.Entries.Select((entry,selector)=>
        {
            int pointer=entry;var seen=new Dictionary<int,int>();var rows=new List<byte[]>();
            while(!seen.ContainsKey(pointer))
            {
                if(seen.Count>256) throw new InvalidDataException("Unbounded Strike Chain animation.");
                seen.Add(pointer,rows.Count);byte[] row=rom.Read(pointer,3);
                if(row[0]==0 || row[2]>=frames.Count) throw new InvalidDataException("Invalid Strike Chain animation image/duration.");
                rows.Add(row);pointer+=3;
                if((row[1]&128)!=0) pointer+=(short)rom.Number(pointer,2);
            }
            return new Animation((byte)selector,entry,rows.ToArray(),seen[pointer]);
        }).ToArray();
        Palette ReadColors(string role,int resource,int slot)
        {
            int descriptor=0x060000|rom.Number(0x06817A+resource,2);
            if(rom.Number(descriptor)!=16 || rom.Number(descriptor+4)!=0)
                throw new InvalidDataException("Unreviewed Strike Chain palette extent.");
            var (address,raw)=SpriteExtractor.ReadPalette(rom,resource);
            return new(role,resource,descriptor,address,slot,Convert.ToHexString(raw));
        }
        return new(StrikeChainId,rom.Sha1,0x47,0x05A068,
        [
            Span(0x80F90D,0x80F9EA,"Weapon directory and ordinary0C/charged15 trampolines."),
            Span(0x00D0F0,0x00D107,"Outer weapon dispatcher snapshots integer XY to22/24 every update before F90D dispatch."),
            Span(0x019816,0x019C7A,"Ordinary chain, shared placement, rope, player/target movement, debit/refund and cleanup."),
            Span(0x01A6A4,0x01A8DE,"Charged chain state machine, extended range, target movement and native energy debit/refund."),
            Span(0x06AF22,0x06AF82,"Player admission, costs and weapon actor mappings."),
            Span(0x08C43E,0x08C452,"Selected chain0C with active player shot count and1F35 ownership synthesizes Shot to retain the firing pose."),
            Span(0x06B790,0x06B794,"Ordinary chain collision box."),
            Span(0x06BA17,0x06BA1B,"Charged chain collision box."),
            Span(0x01892B,0x018963,"Shared gun placement."),
            Span(0x01849D,0x0184E7,"Small actor03: ordinary/charged rope animation, shared integer coordinates and removal sentinel."),
            Span(0x01D386,0x01D397,"Item attachment bypasses the drop's own terrain collision probe."),
            Span(0x01D3ED,0x01D42A,"Attached-item collision descriptor selection and ordinary player collection test."),
            Span(0x06E26E,0x06E286,"Item descriptors; attached drop uses half-width16 and half-height6 at E282."),
            Span(0x00CB7E,0x00CBDA,"Selected-weapon projectile4C/player10C palette requests."),
            Span(0x018000,0x01806E,"Count/pointer16/destination-color palette descriptor loader."),
            Span(0x00DAB1,0x00DACB,"First-free small-actor allocation for nine chain segments.")
        ],animations,[],images,[ReadColors("Projectile",0x4C,176),ReadColors("Player",0x10C,144)],
        "Native code/data, animation scripts, raw DMA, palette bindings and exact frame geometry. No playable grapple or original-game parity claim.");
    }

    private static CapsuleWaitArtExporter.Pose ReadWeaponPose(RomImage rom,string weapon,int image)
        => weapon==TornadoFangId ? ReadTornadoFangPose(rom) : weapon==CrystalHunterId ? ReadCrystalHunterPose(rom,image) : weapon==WaterVaporId ? ReadWaterVaporPose(rom) : weapon==StrikeChainId ? ReadChainPose(rom,image) : weapon is SpeedBurnerId or ChargedSpeedBurnerId ?
            ReadSpeedBurnerPose(rom,weapon==ChargedSpeedBurnerId,image) : ReadPose(rom,image);

    private static CapsuleWaitArtExporter.Pose ReadChainPose(RomImage rom,int image)
    {
        // Zero uploads retain the preceding script pose, not an empty sprite.
        //0->1; ordinary selector4 starts5; charged6 starts12,7 starts15,10 starts20.
        int? prior=image switch {1 or 4=>0,>=6 and <=10=>5,13 or 14=>12,
            >=16 and <=18=>15,>=21 and <=23=>20,_=>null};
        return CapsuleWaitArtExporter.ReadRawPose(rom,0x05A068,image,6,prior);
    }
}
