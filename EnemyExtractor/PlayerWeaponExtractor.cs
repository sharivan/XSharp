using System.Globalization;
using System.Text;
using System.Text.Json;

namespace XSharp.Tools.Enemies;

/// <summary>Revision-pinned player-weapon packets. Extraction retains native
/// instructions, scripts, geometry and raw DMA sources; it does not translate AI.</summary>
public static partial class PlayerWeaponExtractor
{
    public const string SpinWheelId = "x2-spin-wheel";
    public sealed record SourceSpan(int Address, int Length, string Hex, string Meaning);
    public sealed record Animation(byte Selector, int Address, byte[][] Entries, int Loop);
    public sealed record Fragment(byte Number, short OffsetX, short OffsetY, short VelocityX, short VelocityY);
    public sealed record Upload(int Address, int Source, int ByteCount, int DestinationWord, string Sha256);
    public sealed record Image(int Number, SpriteFrame Assembly, int? InheritedImage, Upload[] Uploads);
    public sealed record Palette(string Role, int Resource, int Descriptor, int Address, int CgramColorIndex, string Hex);
    public sealed record SharedGraphic(int GraphicsId, int Descriptor, int Source, int DecodedBytes,
        int CompressedBytes, int DestinationWord, string DecodedSha256);
    public sealed record Packet(string Weapon, string RomSha1, int SpriteAssembly, int DmaTable,
        SourceSpan[] Source, Animation[] Animations, Fragment[] Fragments, Image[] Images, Palette[] Palettes, string Scope)
    {
        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
        public SharedGraphic? SharedGraphics { get; init; }
    }

    public static Packet Read(RomImage rom, string weapon)
    {
        ArgumentNullException.ThrowIfNull(rom);
        if (weapon == TornadoFangId) return ReadTornadoFang(rom);
        if (weapon == CrystalHunterId) return ReadCrystalHunter(rom);
        if (weapon == WaterVaporId) return ReadWaterVapor(rom);
        if (weapon == StrikeChainId) return ReadStrikeChain(rom);
        if (weapon is SpeedBurnerId or ChargedSpeedBurnerId) return ReadSpeedBurner(rom,weapon==ChargedSpeedBurnerId);
        if (weapon != SpinWheelId) throw new ArgumentException("Unsupported player weapon.", nameof(weapon));
        if (rom.Profile.Game != "x2" || rom.Sha1 != RomImage.Profiles[1].Sha1)
            throw new InvalidDataException("Spin Wheel extraction requires the supported X2 USA ROM.");
        if (rom.Number(0x80F90D + 10 * 2, 2) != 0xF98B || rom.Number(0x80F98C, 3) != 0x07848D ||
            rom.Number(0x80F90D + 19 * 2, 2) != 0xF9B8 || rom.Number(0x80F9B9, 3) != 0x07894E)
            throw new InvalidDataException("Unreviewed Spin Wheel actor bindings.");
        SourceSpan Span(int a, int end, string meaning) => new(a, end-a, Convert.ToHexString(rom.Read(a, end-a)), meaning);
        SourceSpan[] source = [
            Span(0x80F90D, 0x80F9EA, "Weapon directory; ordinary actor0A and charged actor13."),
            Span(0x07848D, 0x07894E, "Ordinary initialization, deploy/fall/drill/roll/bounce/retire states and child requests."),
            Span(0x07894E, 0x078AAE, "Charged parent and eight fragments; first-free weapon allocation is external."),
            Span(0x01892B, 0x018963, "Shared integer player/gun placement."),
            Span(0x018589, 0x0185B6, "Small actor07: sprite46 ground dust; selector0B or default05, draw enabled by nonzero03."),
            Span(0x00DAB1, 0x00DACB, "First-free small-effect allocation, twelve32-byte slots0B48..0CA8."),
            Span(0x00D813, 0x00D884, "Native removal and draw windows; drawing and removal use different bounds."),
            Span(0x00D98D, 0x00DA01, "Signed16.8 XY integration; native positive VY points upward."),
            Span(0x08B837, 0x08B930, "Native player weapon admission, ordinary/charged energy and actor mapping."),
            Span(0x08BBD1, 0x08BE74, "Shared charge clock; special release at140/200 routes to request04 without buster stocks."),
            Span(0x08D6FA, 0x08D752, "Material-to-slope classification and facing/velocity remap; flat classes4/5."),
            Span(0x06B08F, 0x06B094, "Rightward slope-class remap1,0,3,2,4."),
            Span(0x00CB7E, 0x00CBDA, "Weapon selection08 loads projectile palette48 at base30 and player palette108 at base0."),
            Span(0x018000, 0x01806E, "DB06 palette descriptor loader; four-byte records copy bank05 colors into CGRAM."),
            Span(0x06842C, 0x068431, "Projectile palette48: sixteen colors from05:BA80 at base30+record80 = OBJ3/color176."),
            Span(0x0685B1, 0x0685B6, "Player palette108: sixteen colors from05:CD00 at base0+record90 = OBJ1/color144."),
            Span(0x08D79A, 0x08D865, "Contact scanners skip a weapon when its30 byte is nonzero; zero enables contact."),
            Span(0x06AF22, 0x06AF82, "Player shot routing, fractional costs and selected-weapon bindings."),
            Span(0x06B754, 0x06B780, "Ordinary collision box, slope acceleration and animation/child selectors."),
            Span(0x06B99D, 0x06B9F1, "Eight charged launch vectors and parent/fragment collision boxes.")];
        var metadata = NativeAnimationExtractor.Extract(rom, 0x46, 20);
        var animations = metadata.Entries.Select((first, selector) =>
        {
            int pointer = first; var seen = new Dictionary<int, int>(); var entries = new List<byte[]>();
            while (!seen.ContainsKey(pointer))
            {
                if (seen.Count > 256) throw new InvalidDataException("Unbounded Spin Wheel animation.");
                seen.Add(pointer, entries.Count); var row = rom.Read(pointer, 3);
                if (row[0] == 0 || row[2] > 26) throw new InvalidDataException("Invalid Spin Wheel animation image/duration.");
                entries.Add(row); pointer += 3;
                if ((row[1] & 128) != 0) pointer += (short)rom.Number(pointer, 2);
            }
            return new Animation((byte)selector, first, entries.ToArray(), seen[pointer]);
        }).ToArray();
        var fragments = Enumerable.Range(1, 8).Select(i =>
        {
            int p = 0x06B99D + (i-1)*8;
            return new Fragment((byte)i, (short)rom.Number(p,2), (short)rom.Number(p+2,2),
                (short)rom.Number(p+4,2), (short)rom.Number(p+6,2));
        }).ToArray();
        var frames = SpriteExtractor.Frames(rom, 0x46).Frames;
        if (frames.Count != 27) throw new InvalidDataException("Unreviewed Spin Wheel assembly extent.");
        var images = frames.Select(frame =>
        {
            var pose = ReadPose(rom, frame.Index);
            foreach (var part in frame.Parts) for (int y = 0; y < part.Size/8; y++) for (int x = 0; x < part.Size/8; x++)
                if (!pose.Available[part.Tile+x+y*16]) throw new InvalidDataException($"Unloaded Spin Wheel image{frame.Index} tile{part.Tile+x+y*16:X2}.");
            return new Image(frame.Index, frame, pose.InheritedImage, pose.Uploads.Select(u => new Upload(u.Address,u.Source,u.ByteCount,u.DestinationWord,u.Sha256)).ToArray());
        }).ToArray();
        Palette ReadPalette(string role,int resource,int slot)
        {
            int descriptor=0x060000|rom.Number(0x06817A+resource,2);
            if(rom.Number(descriptor)!=16 || rom.Number(descriptor+4)!=0)
                throw new InvalidDataException("Unreviewed weapon palette program extent.");
            var (address,raw)=SpriteExtractor.ReadPalette(rom,resource);
            return new(role,resource,descriptor,address,slot,Convert.ToHexString(raw));
        }
        return new(weapon,rom.Sha1,0x46,0x059F2E,source,animations,fragments,images,
            [ReadPalette("Projectile",0x48,176),ReadPalette("Player",0x108,144)],
            "Original instructions/data, palette programs and self-contained raw-DMA geometry. Native-color and diagnostic previews share exact pivots. Gameplay integration, collision adapters and rendered parity are separate.");
    }

    /// <summary>Validates every pose before creating files. No emulator, renderer,
    /// audio device, original level or XSharp host is needed.</summary>
    public static void Export(RomImage rom, string weapon, string output)
    {
        if (weapon == X3PlayerPalettesId)
        {
            ExportX3PlayerPalettes(rom, output);
            return;
        }
        if (weapon == ChameleonStingId)
        {
            ExportChameleonStingSource(rom, output);
            return;
        }
        if (weapon == RollingShieldId)
        {
            ExportRollingShieldSource(rom, output);
            return;
        }
        if (weapon == BoomerangCutterId)
        {
            ExportBoomerangCutterSource(rom, output);
            return;
        }
        if (weapon == ShotgunIceId)
        {
            ExportShotgunIceSource(rom, output);
            return;
        }
        if (weapon == TriadThunderId)
        {
            ExportTriadThunderSource(rom, output);
            return;
        }
        if (weapon == GravityWellId)
        {
            ExportGravityWellSource(rom, output);
            return;
        }
        if (weapon == FrostShieldId)
        {
            ExportFrostShieldSource(rom, output);
            return;
        }
        var packet = Read(rom, weapon);
        bool chain = weapon == StrikeChainId;
        var (stem,dataClass)=Names(weapon);
        var colors = Enumerable.Range(0,16).Select(i => new Rgba((byte)(i*17),(byte)(i*17),(byte)(i*17),i==0?(byte)0:(byte)255)).ToArray();
        var frames = packet.Images.Select(i => i.Assembly).ToArray();
        var sheet = SpriteExtractor.ComposeSheet(frames, i => ReadWeaponPose(rom,weapon,i).Tiles, colors);
        if (sheet.Frames.Any(f => f.MissingTiles.Length != 0)) throw new InvalidDataException("Incomplete player weapon sheet.");
        var options = new JsonSerializerOptions { WriteIndented = true };
        string source = RenderData(packet);
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output,"source.json"),JsonSerializer.Serialize(packet,options)+"\n");
        File.WriteAllText(Path.Combine(output,dataClass+".g.cs"),source);
        File.WriteAllText(Path.Combine(output,"frames.json"),JsonSerializer.Serialize(sheet.Frames,options)+"\n");
        File.WriteAllText(Path.Combine(output,"animations.json"),JsonSerializer.Serialize(
            NativeAnimationExtractor.Extract(rom,packet.SpriteAssembly,packet.Animations.Length),options)+"\n");
        // Retain indices independently from the diagnostic image, including each
        // frame's original DMA descriptors and checksum in source.json.
        using (var file=File.Create(Path.Combine(output,"tiles.4bpp")))
            if(packet.SharedGraphics is {} shared)
                file.Write(GraphicsDecoder.Decompress(rom.Data.ToArray(),rom.Offset(shared.Source),shared.DecodedBytes,rom.Profile.Game).Bytes);
            else foreach(var image in packet.Images) foreach(var upload in image.Uploads)
                    file.Write(rom.Read(upload.Source,upload.ByteCount));
        PngWriter.Write(Path.Combine(output,"sprites-indexed-preview.png"),sheet.Canvas.Width,sheet.Canvas.Height,sheet.Canvas.Pixels);
        var palette=packet.Palettes.Single(p=>p.Role=="Projectile");
        byte[] rawPalette=Convert.FromHexString(palette.Hex);
        var nativeColors=Enumerable.Range(0,16).Select(i=>
        {
            int value=rawPalette[i*2]|rawPalette[i*2+1]<<8;
            // Existing SNES captures and player assets use the native five-bit
            // values shifted by3, without a second rescaling to255.
            return new Rgba((byte)((value&31)*8),(byte)((value>>5&31)*8),(byte)((value>>10&31)*8),i==0?(byte)0:(byte)255);
        }).ToArray();
        TechniqueArtExporter.Write(rom,output,stem,packet.SpriteAssembly,
            SpriteExtractor.ComposeSheet(frames,i=>ReadWeaponPose(rom,weapon,i).Tiles,nativeColors),nativeColors,
            new {packet.DmaTable,packet.Palettes,Geometry="Original unmirrored OAM; native facing-right bit40 mirrors horizontally."});
        if(weapon==TornadoFangId)
        {
            var phases=Enumerable.Range(0,4).Select(p=>ReadTornadoFangPose(rom,p)).ToArray();
            // BF62 writes an OAM image, not an animation selector. The two
            // additional air poses16/17 and the detached release36..41 must use
            // the retained charged upload phase as well as poses12..15.
            int[] chargeImages=[12,13,14,15,16,17,36,37,38,39,40,41];
            var chargeFrames=Enumerable.Range(0,48).Select(i=>frames[chargeImages[i%12]] with {Index=i}).ToArray();
            TechniqueArtExporter.Write(rom,output,"TornadoFangChargeX3",0x13,
                SpriteExtractor.ComposeSheet(chargeFrames,i=>phases[i/12].Tiles,nativeColors),nativeColors,
                new {Images=chargeImages,Requests=new[]{0x29,0x2A,0x2B,0x2C},Uploads=phases.Select(p=>p.Uploads)});
        }
        foreach (var (name,entry) in weapon == WaterVaporId ? new[]{("ordinary",0x01F177)} :
            weapon == CrystalHunterId ? new[]{("ordinary",0x018D1C),("charged",0x019CCF)} :
            weapon == TornadoFangId ? new[]{("ordinary",0x01A9F6),("charged",0x01BE58)} :
            weapon is SpeedBurnerId or ChargedSpeedBurnerId ? new[]{("ordinary",0x02ADB5),("charged",0x02B04C)} :
            chain ? new[]{("ordinary",0x019816),("charged",0x01A6A4)} : new[]{("ordinary",0x07848D),("charged",0x07894E)})
        {
            var code=Cpu65816.Recover(rom,entry,2048,0);
            File.WriteAllText(Path.Combine(output,name+".asm"),Cpu65816.Assembly(code));
            File.WriteAllText(Path.Combine(output,name+"-recovery.json"),JsonSerializer.Serialize(code,options)+"\n");
        }
    }

    private static CapsuleWaitArtExporter.Pose ReadPose(RomImage rom, int image)
    {
        // Reviewed animation paths: deployment0->1..3; rolling6->8->7;
        // dust9..13 follows loaded6; charged6->15->16..18. Each inherited
        // frame is checked against the available tiles, never arbitrary VRAM.
        var pose=CapsuleWaitArtExporter.ReadRawPose(rom,0x059F2E,image,6,image switch
        {
            >=1 and <=3 => 0,
            8 or >=10 and <=13 => 6,
            16 or 17 or 18 => 15,
            _ => null
        });
        if (image != 14) return pose;
        // The compact retirement frame rewrites28..2F but its16x16 assembly
        // also samples38/39, retained from the preceding rolling upload.
        var prior=CapsuleWaitArtExporter.ReadRawPose(rom,0x059F2E,6,6);
        for(int i=0;i<pose.Available.Length;i++) if(!pose.Available[i] && prior.Available[i])
        { pose.Available[i]=true; pose.Tiles[i]=prior.Tiles[i]; }
        return pose with {InheritedImage=6,Uploads=prior.Uploads.Concat(pose.Uploads).ToArray()};
    }

    public static string RenderData(Packet packet)
    {
        string dataClass=Names(packet.Weapon).Data;
        bool x3=packet.Weapon==TornadoFangId;
        var text=new StringBuilder("// Generated by EnemyExtractor --player-weapon "+packet.Weapon+"; do not edit.\n"+
            "// "+(x3?"X3":"X2")+" USA SHA1 "+packet.RomSha1+". No ROM or device dependency at runtime.\n"+
            "namespace "+(x3?"XSharp.Engine.Players":"XSharp.Gameplay.X2")+";\ninternal static class "+dataClass+"\n{\n"+
            "    internal static "+(x3?"X3BusterAnimationScript":"NativeAnimationScript")+" Get(byte selector) => selector switch\n    {\n");
        foreach(var animation in packet.Animations)
        {
            string entries=string.Join(", ",animation.Entries.Select(e=>$"new({e[0]},0x{e[1]:X2},{e[2]})"));
            text.Append(CultureInfo.InvariantCulture,$"        {animation.Selector} => new(0x{animation.Address&65535:X4}, [{entries}], {animation.Loop}),\n");
        }
        if(x3)
        {
            byte[] motion=Convert.FromHexString(packet.Source.Single(s=>s.Address==0x06BA32).Hex);
            text.Append("        _ => throw new System.ArgumentOutOfRangeException(nameof(selector))\n    };\n");
            byte[] costs=Convert.FromHexString(packet.Source.Single(s=>s.Address==0x06B352).Hex);
            text.Append(CultureInfo.InvariantCulture,$"    internal const int BaseCost = {costs[16]|costs[17]<<8};\n    internal const int ChargedExtraCost = {costs[38]|costs[39]<<8};\n");
            text.Append("    internal static readonly byte[] Motion = ["+string.Join(",",motion.Skip(4).Take(40))+"];\n");
            foreach(var (name,address) in new[]{("Gun",0x3990A0),("Hitboxes",0x06BAEE)})
                text.Append("    internal static readonly byte[] "+name+" = ["+string.Join(",",Convert.FromHexString(packet.Source.Single(s=>s.Address==address).Hex))+"];\n");
            return text.Append("}\n").ToString();
        }
        if(packet.Weapon==CrystalHunterId)
        {
            byte[] velocities=Convert.FromHexString(packet.Source.Single(s=>s.Address==0x06EE38).Hex);
            text.Append("        _ => throw new System.ArgumentOutOfRangeException(nameof(selector))\n    };\n");
            foreach(var (name,offset) in new[]{("ShatterHorizontal",0),("ShatterVertical",16)})
                text.Append("    internal static readonly short[] "+name+" = ["+string.Join(",",Enumerable.Range(0,8).Select(i=>
                    ((short)(velocities[offset+2*i]|velocities[offset+2*i+1]<<8)).ToString(CultureInfo.InvariantCulture)))+"];\n");
            byte[] warp=Convert.FromHexString(packet.Source.Single(s=>s.Address==0x06B7D2).Hex);
            text.Append("    internal static readonly ushort[] WarpExpansion = ["+string.Join(",",Enumerable.Range(0,40).Select(i=>
                (warp[27+i*2]|warp[28+i*2]<<8).ToString(CultureInfo.InvariantCulture)))+"];\n");
            return text.Append("}\n").ToString();
        }
        if(packet.Weapon==SpeedBurnerId)
        {
            byte[] orbit=Convert.FromHexString(packet.Source.Single(s=>s.Address==0x06B5A7).Hex);
            text.Append("        _ => throw new System.ArgumentOutOfRangeException(nameof(selector))\n    };\n"+
                "    internal static readonly (byte Duration,byte Priority,short Vx,short NativeVy)[] WaterVaporOrbit =\n    [\n");
            for(int row=0;row<8;row++)
            {
                int at=row*6;
                text.Append(CultureInfo.InvariantCulture,$"        ({orbit[at]},{orbit[at+1]},{(short)(orbit[at+2]|orbit[at+3]<<8)},{(short)(orbit[at+4]|orbit[at+5]<<8)}),\n");
            }
            return text.Append(CultureInfo.InvariantCulture,$"    ];\n    internal static readonly byte[] WaterVaporStarts = [{orbit[49]/6},{orbit[50]/6}];\n}}\n").ToString();
        }
        if(packet.Weapon!=SpinWheelId)
            return text.Append("        _ => throw new System.ArgumentOutOfRangeException(nameof(selector))\n    };\n}\n").ToString();
        text.Append("        _ => throw new System.ArgumentOutOfRangeException(nameof(selector))\n    };\n"+
            "    internal static readonly (short X,short Y,short Vx,short Vy)[] Fragments =\n    [\n");
        foreach(var f in packet.Fragments) text.Append(CultureInfo.InvariantCulture,$"        ({f.OffsetX},{f.OffsetY},{f.VelocityX},{f.VelocityY}),\n");
        text.Append("    ];\n");
        var geometry=packet.Source.Single(s=>s.Address==0x06B754);
        byte[] raw=Convert.FromHexString(geometry.Hex);
        text.Append("    internal static readonly short[] SlopeAcceleration = ["+string.Join(",",Enumerable.Range(0,6).Select(i=>
            ((short)(raw[10+i*2]|raw[11+i*2]<<8)).ToString(CultureInfo.InvariantCulture)))+"];\n");
        text.Append("    internal static readonly byte[] RollingSelectors = ["+string.Join(",",raw.Skip(22).Take(8))+"];\n");
        text.Append("    internal static readonly byte[] GroundEffectSelectors = ["+string.Join(",",raw.Skip(30).Take(8))+"];\n}\n");
        return text.ToString();
    }
    private static (string Stem,string Data) Names(string weapon)=>weapon switch
    {
        TornadoFangId=>("TornadoFangX3","X3TornadoFangData"),
        SpinWheelId=>("SpinWheelX2","X2SpinWheelData"),
        StrikeChainId=>("StrikeChainX2","X2StrikeChainData"),
        SpeedBurnerId=>("SpeedBurnerX2","X2SpeedBurnerData"),
        ChargedSpeedBurnerId=>("SpeedBurnerAuraX2","X2SpeedBurnerAuraData"),
        WaterVaporId=>("WaterVaporX2","X2WaterVaporData"),
        CrystalHunterId=>("CrystalHunterX2","X2CrystalHunterData"),
        _=>throw new ArgumentException("Unsupported player weapon.",nameof(weapon))
    };
}
