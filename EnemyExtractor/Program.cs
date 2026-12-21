using System.Globalization;
using System.Text.Json;
using XSharp.Tools.Enemies;

var roms = new List<string>();
string? output = null, source = null;
int[]? ids = null;
string? packets = null, recipe = null, transpile = null;
string? playerWeapon = null;
int limit = 2048, depth = 1;
bool allPalettes = false;
bool soundCalls = false;
bool x1TerrainArt = false;
bool x1SnowballArt = false;
int? x1ObjectLayout = null;
bool x1OctopusArt = false;
bool x1ChameleonArt = false;
bool x1EagleArt = false;
bool x1MammothArt = false;
bool x1ArmadilloArt = false;
bool x1MandrillArt = false;
bool x1KuwangerArt = false;
bool x1SnowShooterArt = false;
bool x1TombotArt = false;
bool x1RayBitArt = false;
bool x1AxeMaxArt = false;
bool x1JammingerArt = false;
bool x1HighwayCarArt = false;
bool x1SpikyArt = false;
bool x1FlammingleArt = false;
bool x1GulpferArt = false;
bool x3CapsuleArt = false;
bool x2RoomDoorArt = false;
bool x3RoomDoorArt = false;
bool x3RideArmor = false;
bool x1CapsuleArt = false;
bool x2CapsuleArt = false;
bool capsuleCelebrationArt = false;
bool capsuleWaitArt = false;
bool hadoukenArt = false;
bool shoryukenArt = false;
bool saberArt = false;
bool x1CapsuleOverlayArt = false;
string soundPool = "enemy";
int? animationAssembly = null;
int animationCount = 0;
try
{
    for (int index = 0; index < args.Length; index++)
    {
        string Next() => ++index < args.Length ? args[index] : throw new ArgumentException("Missing option value.");
        switch (args[index])
        {
            case "--x1-gulpfer-art":
                x1GulpferArt = true;
                break;
            case "--x1-highway-car-art":
                x1HighwayCarArt = true;
                break;
            case "--x1-spiky-art":
                x1SpikyArt = true;
                break;
            case "--x1-flammingle-art":
                x1FlammingleArt = true;
                break;
            case "--x1-jamminger-art":
                x1JammingerArt = true;
                break;
            case "--x1-axemax-art":
                x1AxeMaxArt = true;
                break;
            case "--x1-raybit-art":
                x1RayBitArt = true;
                break;
            case "--x1-tombot-art":
                x1TombotArt = true;
                break;
            case "--x1-object-layout":
                x1ObjectLayout = int.Parse(Next(), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                break;

            case "--x1-octopus-art":
                x1OctopusArt = true;
                break;

            case "--x1-chameleon-art":
                x1ChameleonArt = true;
                break;

            case "--x1-eagle-art":
                x1EagleArt = true;
                break;

            case "--x1-mammoth-art":
                x1MammothArt = true;
                break;

            case "--x1-armadillo-art":
                x1ArmadilloArt = true;
                break;

            case "--x1-mandrill-art":
                x1MandrillArt = true;
                break;
            case "--x1-kuwanger-art":
                x1KuwangerArt = true;
                break;
            case "--x1-snow-shooter-art":
                x1SnowShooterArt = true;
                break;
            case "--x1-snowball-art":
                x1SnowballArt = true;
                break;
            case "--player-weapon":
                playerWeapon = Next();
                break;
            case "--x1-capsule-overlay-art":
                x1CapsuleOverlayArt = true;
                break;
            case "--saber-art":
                saberArt = true;
                break;
            case "--shoryuken-art":
                shoryukenArt = true;
                break;
            case "--hadouken-art":
                hadoukenArt = true;
                break;
            case "--x1-capsule-art":
                x1CapsuleArt = true;
                break;
            case "--x2-capsule-art":
                x2CapsuleArt = true;
                break;
            case "--sound-calls":
                soundCalls = true;
                break;
            case "--x1-terrain-art":
                x1TerrainArt = true;
                break;
            case "--x2-room-door-art":
                x2RoomDoorArt = true;
                break;
            case "--x3-ride-armor":
                x3RideArmor = true;
                break;
            case "--x3-room-door-art":
                x3RoomDoorArt = true;
                break;
            case "--x3-capsule-art":
                x3CapsuleArt = true;
                break;
            case "--capsule-celebration-art":
                capsuleCelebrationArt = true;
                break;
            case "--capsule-wait-art":
                capsuleWaitArt = true;
                break;
            case "--sound-pool":
                soundPool = Next();
                break;
            case "--packets":
                packets = Next();
                break;
            case "--recipe":
                recipe = Next();
                break;
            case "--transpile":
                transpile = Next();
                break;
            case "--animation-assembly":
                animationAssembly = int.Parse(Next(), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                break;
            case "--animation-count":
                animationCount = int.Parse(Next(), CultureInfo.InvariantCulture);
                break;
            case "--rom":
                roms.Add(Next());
                break;
            case "--output":
                output = Next();
                break;
            case "--source-root":
                source = Next();
                break;
            case "--ids":
                ids = Next().Split(',').Select(value => int.Parse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture)).ToArray();
                break;
            case "--instruction-limit":
                limit = int.Parse(Next(), CultureInfo.InvariantCulture);
                break;
            case "--call-depth":
                depth = int.Parse(Next(), CultureInfo.InvariantCulture);
                break;
            case "--all-palettes":
                allPalettes = true;
                break;
            case "--help" or "-h":
                Help();
                return 0;
            default:
                throw new ArgumentException($"Unknown option {args[index]}.");
        }
    }
    if (x1ObjectLayout is int graphicsId)
    {
        if (roms.Count != 1 || args.Length != 4)
            throw new ArgumentException("Object layout requires --x1-object-layout <hex> and one --rom.");
        var image = RomImage.Load(roms[0]);
        var transfers = X1ObjectTransfer.Read(image, graphicsId);
        Console.WriteLine(JsonSerializer.Serialize(new { image.Sha1, GraphicsId = graphicsId, Transfers = transfers }));
        return 0;
    }
    if (x2RoomDoorArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("X2 room door art requires --x2-room-door-art, one --rom and --output directory.");
        X2RoomDoorArtExporter.Export(RomImage.Load(roms[0]), output);
        return 0;
    }
    if (x3RideArmor)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Use --x3-ride-armor with one --rom and --output directory.");
        var rom = RomImage.Load(roms[0]);
        var packet = X3RideArmorResources.Read(rom);
        var effects = X3RideArmorResources.ReadWeaponEffects(rom);
        Directory.CreateDirectory(output);
        File.WriteAllBytes(Path.Combine(output, "RideArmor.bin"), packet);
        File.WriteAllBytes(Path.Combine(output, "WeaponEffects.bin"), effects);
        return 0;
    }
    if (x3RoomDoorArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("X3 room door art requires --x3-room-door-art, one --rom and --output directory.");
        X3RoomDoorArtExporter.Export(RomImage.Load(roms[0]), output);
        return 0;
    }
    if (x1GulpferArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Gulpfer art requires --x1-gulpfer-art, one --rom and --output directory.");
        X1GulpferArtExporter.Export(RomImage.Load(roms[0]),output);
        Console.WriteLine("Extracted native Gulpfer bubble art and animation scripts.");
        return 0;
    }
    if (x1FlammingleArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Flammingle art requires --x1-flammingle-art, one --rom and --output directory.");
        X1FlammingleArtExporter.Export(RomImage.Load(roms[0]),output);
        Console.WriteLine("Extracted native Flammingle body/flame OAM, palette and four animation selectors.");
        return 0;
    }
    if (x1HighwayCarArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Highway car art requires --x1-highway-car-art, one --rom and --output directory.");
        X1HighwayCarArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Exported the three X1 passing vehicle models and their palettes.");
        return 0;
    }
    if (x1SpikyArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Spiky art requires --x1-spiky-art, one --rom and --output directory.");
        X1SpikyArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted Spiky native OAM, palette and seven animation selectors.");
        return 0;
    }
    if (x1JammingerArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Jamminger art requires --x1-jamminger-art, one --rom and --output directory.");
        X1JammingerArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted native Jamminger OAM, palette and both animation selectors.");
        return 0;
    }
    if (x1AxeMaxArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Axe Max art requires --x1-axemax-art, one --rom and --output directory.");
        X1AxeMaxArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted native Axe Max body/log OAM, palette and animation scripts.");
        return 0;
    }
    if (x1RayBitArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Ray Bit art requires --x1-raybit-art, one --rom and --output directory.");
        X1RayBitArtExporter.Export(RomImage.Load(roms[0]),output);
        Console.WriteLine("Extracted native Ray Bit body and laser OAM, palette and animation scripts.");
        return 0;
    }
    if (x1TombotArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Tombot art requires --x1-tombot-art, one --rom and --output directory.");
        X1TombotArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted native Tombot body/fragments OAM, palette and animation scripts.");
        return 0;
    }
    if (x1OctopusArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Launch Octopus art requires --x1-octopus-art, one --rom and --output directory.");
        X1OctopusArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted Octopus poses, palettes and animation scripts.");
        return 0;
    }
    if (x1ChameleonArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Sting Chameleon art requires --x1-chameleon-art, one --rom and --output directory.");
        X1ChameleonArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted Chameleon poses, palettes and animation scripts.");
        return 0;
    }
    if (x1EagleArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Storm Eagle art requires --x1-eagle-art, one --rom and --output directory.");
        X1EagleArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted Eagle poses, palettes and animation scripts.");
        return 0;
    }
    if (x1MammothArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Flame Mammoth art requires --x1-mammoth-art, one --rom and --output directory.");
        X1MammothArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted Mammoth poses, palettes and animation scripts.");
        return 0;
    }
    if (x1ArmadilloArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Armored Armadillo art requires --x1-armadillo-art, one --rom and --output directory.");
        X1ArmadilloArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted Armadillo poses, palettes and animation scripts.");
        return 0;
    }
    if (x1MandrillArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Spark Mandrill art requires --x1-mandrill-art, one --rom and --output directory.");
        X1MandrillArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted Mandrill poses, palettes and animation scripts.");
        return 0;
    }
    if (x1KuwangerArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Boomer Kuwanger art requires --x1-kuwanger-art, one --rom and --output directory.");
        X1KuwangerArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted Kuwanger poses, body and trail palettes and animation scripts.");
        return 0;
    }
    if (x1SnowShooterArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Snow Shooter art requires --x1-snow-shooter-art, one --rom and --output directory.");
        X1SnowShooterArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted native Snow Shooter body/projectile OAM, palette and animation scripts.");
        return 0;
    }
    if (x1SnowballArt)
    {
        if (roms.Count != 1 || output == null || args.Length != 5)
            throw new ArgumentException("Snowball art requires --x1-snowball-art, one --rom and --output directory.");
        X1SnowballArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted all fourteen native X1 Snowball body/debris/dust frames.");
        return 0;
    }
    if (playerWeapon != null)
    {
        if (roms.Count != 1 || output == null || args.Where((_, i) => i % 2 == 0)
            .Any(a => a is not ("--player-weapon" or "--rom" or "--output")))
            throw new ArgumentException("Player weapon extraction requires only --player-weapon, one --rom and --output.");
        PlayerWeaponExtractor.Export(RomImage.Load(roms[0]), playerWeapon, output);
        Console.WriteLine($"Extracted native player weapon packet {playerWeapon}.");
        return 0;
    }
    if (x2CapsuleArt)
    {
        if (roms.Count != 1 || output == null || x1CapsuleOverlayArt || saberArt || shoryukenArt || hadoukenArt ||
            capsuleWaitArt || capsuleCelebrationArt || x3CapsuleArt || x1CapsuleArt || x1TerrainArt ||
            soundCalls || animationAssembly.HasValue || packets != null || recipe != null || transpile != null || ids != null)
            throw new ArgumentException("X2 capsule art requires one --rom and --output directory.");
        Console.WriteLine($"Extracted {X2CapsuleArtExporter.Export(RomImage.Load(roms[0]), output)} native X2 capsule body/NPC/overlay atlases and palette programs.");
        return 0;
    }
    if (x1CapsuleOverlayArt)
    {
        if (roms.Count != 1 || output == null || saberArt || shoryukenArt || hadoukenArt || capsuleWaitArt || capsuleCelebrationArt ||
            x3CapsuleArt || x1CapsuleArt || x1TerrainArt || soundCalls || animationAssembly.HasValue || packets != null || recipe != null || transpile != null || ids != null)
            throw new ArgumentException("X1 overlay art requires one --rom and --output directory.");
        X1CapsuleArtExporter.ExportOverlays(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted native X1 capsule part overlay atlases.");
        return 0;
    }
    if(saberArt)
    {
        if (roms.Count != 1 || output == null || shoryukenArt || hadoukenArt || capsuleWaitArt || capsuleCelebrationArt || x3CapsuleArt || x1CapsuleArt || x1TerrainArt ||
            soundCalls || animationAssembly.HasValue || packets != null || recipe != null || transpile != null || ids != null)
            throw new ArgumentException("Saber art requires one --rom and --output directory.");
        TechniqueArtExporter.ExportSaber(RomImage.Load(roms[0]),output);
        Console.WriteLine("Extracted native X3 saber player, weapon and ready-palette resources.");
        return 0;
    }
    if (shoryukenArt)
    {
        if (roms.Count != 1 || output == null || hadoukenArt || capsuleWaitArt || capsuleCelebrationArt || x3CapsuleArt || x1CapsuleArt || x1TerrainArt ||
            soundCalls || animationAssembly.HasValue || packets != null || recipe != null || transpile != null || ids != null)
            throw new ArgumentException("Shoryuken art requires one --rom and --output directory.");
        TechniqueArtExporter.ExportShoryuken(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted native Shoryuken player and flame sheets.");
        return 0;
    }
    if (hadoukenArt)
    {
        if (roms.Count != 1 || output == null || capsuleWaitArt || capsuleCelebrationArt || x3CapsuleArt || x1CapsuleArt || x1TerrainArt ||
            soundCalls || animationAssembly.HasValue || packets != null || recipe != null || transpile != null || ids != null)
            throw new ArgumentException("Hadouken art requires one --rom and --output directory.");
        HadoukenArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted native Hadouken player and projectile sheets.");
        return 0;
    }
    if (x1CapsuleArt)
    {
        if (roms.Count != 1 || output == null || capsuleWaitArt || capsuleCelebrationArt || x3CapsuleArt || x1TerrainArt ||
            soundCalls || animationAssembly.HasValue || packets != null || recipe != null || transpile != null || ids != null)
            throw new ArgumentException("X1 capsule art requires one --rom and --output directory.");
        Console.WriteLine($"Extracted {X1CapsuleArtExporter.Export(RomImage.Load(roms[0]), output)} native X1 capsule sheets.");
        return 0;
    }
    if (capsuleWaitArt)
    {
        if (roms.Count != 1 || output == null || capsuleCelebrationArt || x3CapsuleArt || x1TerrainArt || soundCalls ||
            animationAssembly.HasValue || packets != null || recipe != null || transpile != null || ids != null)
            throw new ArgumentException("Wait art requires one X1/X2/X3 --rom and --output directory.");
        CapsuleWaitArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted native capsule wait layers.");
        return 0;
    }
    if (capsuleCelebrationArt)
    {
        if (roms.Count != 1 || output == null || x3CapsuleArt || soundCalls || animationAssembly.HasValue || packets != null || recipe != null || transpile != null || ids != null)
            throw new ArgumentException("Celebration art requires one X1/X2 --rom and --output directory.");
        CapsuleCelebrationArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted native capsule celebration layers.");
        return 0;
    }
    if (x3CapsuleArt)
    {
        if (roms.Count != 1 || output == null || x1TerrainArt || soundCalls || animationAssembly.HasValue ||
            packets != null || recipe != null || transpile != null || ids != null)
            throw new ArgumentException("X3 capsule art requires one --rom and --output directory.");
        Console.WriteLine($"Extracted {X3CapsuleArtExporter.Export(RomImage.Load(roms[0]), output)} native X3 capsule presentation sheets.");
        return 0;
    }
    if (x1TerrainArt)
    {
        if (roms.Count != 1 || output == null || soundCalls || animationAssembly.HasValue || packets != null || recipe != null || transpile != null || ids != null)
            throw new ArgumentException("Terrain art requires one --rom and --output directory.");
        X1TerrainArtExporter.Export(RomImage.Load(roms[0]), output);
        Console.WriteLine("Extracted seventeen native X1 terrain fragment images and palette provenance.");
        return 0;
    }
    if (soundCalls)
    {
        if (soundPool is not ("enemy" or "enemy-projectile"))
            throw new ArgumentException("Sound pool must be enemy or enemy-projectile.");
        if (roms.Count != 1 || output == null || animationAssembly.HasValue || packets != null || recipe != null || transpile != null)
            throw new ArgumentException("Sound-call inspection needs one --rom, --sound-calls and --output <json>.");
        if (limit is < 16 or > 100000 || depth is < 0 or > 4)
            throw new ArgumentOutOfRangeException(nameof(limit), "Instruction limit must be 16..100000 and call depth 0..4.");
        if (Path.GetFullPath(output).Equals(Path.GetFullPath(roms[0]), StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Sound-call output must not replace the source ROM.");
        var rom = RomImage.Load(roms[0]);
        int auditDepth = args.Contains("--call-depth") ? depth : 0;
        var entries = (ids ?? Enumerable.Range(1, soundPool == "enemy" ? 0x6A : 0x32).ToArray()).Select(id => soundPool == "enemy"
            ? NativeSoundInspector.InspectObject(rom, id, limit, auditDepth)
            : NativeSoundInspector.InspectEnemyProjectile(rom, id, limit, auditDepth)).ToArray();
        File.WriteAllText(output, JsonSerializer.Serialize(new
        {
            schema = 1,
            game = rom.Profile.Game,
            romSha1 = rom.Sha1,
            pool = soundPool,
            method = "Bounded native code/queue inspection; adjacent constants are hints, not dataflow/context/timing or silence proofs.",
            entries
        },
            new JsonSerializerOptions { WriteIndented = true }), new System.Text.UTF8Encoding(false));
        Console.WriteLine($"Inspected {entries.Length} object entries; recovered {entries.Sum(entry => entry.Code?.Calls.Count ?? 0)} queue-call references.");
        return 0;
    }
    if (args.Contains("--sound-pool"))
        throw new ArgumentException("--sound-pool requires --sound-calls.");
    if (animationAssembly.HasValue)
    {
        if (roms.Count != 1 || output == null || packets != null || recipe != null || transpile != null)
            throw new ArgumentException("Animation extraction needs one --rom, --animation-assembly <hex>, --animation-count <count> and --output <json>.");
        var metadata = NativeAnimationExtractor.Extract(RomImage.Load(roms[0]), animationAssembly.Value, animationCount);
        File.WriteAllText(output, JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true }), new System.Text.UTF8Encoding(false));
        Console.WriteLine($"Extracted {metadata.Entries.Length} original animation scripts.");
        return 0;
    }
    if (transpile != null)
    {
        if (roms.Count != 1 || output == null || packets != null || recipe != null)
            throw new ArgumentException("Controller translation needs one --rom, --transpile <reviewed.json> and --output <controller.cs>.");
        var controller = JsonSerializer.Deserialize<NativeControllerRecipe>(File.ReadAllText(transpile))
            ?? throw new InvalidDataException("Empty controller recipe.");
        string code = NativeControllerTranspiler.Generate(RomImage.Load(roms[0]), controller);
        File.WriteAllText(output, code, new System.Text.UTF8Encoding(false));
        Console.WriteLine("Generated reviewed native controller: " + Path.GetFileName(output));
        return 0;
    }
    if (packets != null || recipe != null)
    {
        if (packets == null || recipe == null || output == null || roms.Count > 1)
            throw new ArgumentException("Runtime art export needs --packets, --recipe and --output, with at most one contextual --rom.");
        Console.WriteLine($"Exported {RuntimeArtExporter.Export(packets, recipe, output, roms.Count == 1 ? RomImage.Load(roms[0]) : null)} reviewed enemy art resources.");
        return 0;
    }
    if (roms.Count == 0 || output == null)
    {
        Help();
        return 2;
    }
    using var cancellation = new CancellationTokenSource();
    Console.CancelKeyPress += (_, e) => { e.Cancel = true; cancellation.Cancel(); };
    var result = new EnemyExtractorService().Extract(new(roms, output, ids, limit, depth, allPalettes, source), Console.Error.WriteLine, cancellation.Token);
    Console.WriteLine(JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower }));
    return 0;
}
catch (OperationCanceledException) { Console.Error.WriteLine("Extraction cancelled. Validate packet hashes before resuming conversion."); return 130; }
catch (Exception error) when (error is IOException or InvalidDataException or ArgumentException or InvalidOperationException or FormatException or OverflowException)
{
    Console.Error.WriteLine("Extraction failed: " + error.Message);
    return 1;
}

static void Help() => Console.WriteLine("""
    EnemyExtractor --rom <local.sfc> [--rom <second.sfc>] --output <directory>
      --ids 10,1D             Hex object IDs; default 01..6A
      --instruction-limit N   16..100000; default 2048
      --call-depth N          0..4; default 1
      --all-palettes          Export all recovered palette bindings
      --source-root <repo>    Optionally identify existing XSharp C# candidates
    EnemyExtractor --packets <directory> --recipe <reviewed.json> --output <Assets/Enemies>
      Validates packet checksums and selected frames before exporting runtime resources.
    EnemyExtractor --rom <local.sfc> --transpile <reviewed-controller.json> --output <controller.cs>
      Translates bounded procedures; rejects unsupported instructions and unreviewed calls.
    EnemyExtractor --rom <local.sfc> --animation-assembly <hex> --animation-count N --output <scripts.json>
      Extracts selected original animation scripts, loop words and source metadata without translating AI.
    EnemyExtractor --rom <X2-USA.sfc> --player-weapon x2-spin-wheel --output <directory>
      Extracts ordinary/charged code, scripts, raw DMA geometry and a diagnostic indexed preview.
      Generates data tables, not gameplay logic; native palette binding is a separate review.
    EnemyExtractor --rom <local.sfc> --sound-calls --ids 01,06 --output <calls.json>
      Inspects native queue calls without graphics extraction; default call depth 0. No inferred silence or AI translation.
      --sound-pool enemy-projectile selects the separate projectile table (IDs 00..32; default 01..32).
      The default enemy pool retains IDs 01..6A. Equal IDs across pools do not identify the same actor.
    EnemyExtractor --rom <X1-USA.sfc> --x1-highway-car-art --output <directory>
      Export the seven passing vehicle poses, palettes and OBJ offsets from stage 0.
    EnemyExtractor --rom <X1-USA.sfc> --x1-spiky-art --output <directory>
      Export the28 Spiky frames used by its seven original animation selectors.
    EnemyExtractor --rom <X1-USA.sfc> --x1-flammingle-art --output <directory>
    EnemyExtractor --rom <X1-USA.sfc> --x1-gulpfer-art --output <directory>
      Export the twelve small17 bubble frames and both original programs.
    EnemyExtractor --rom <X1-USA.sfc> --x1-jamminger-art --output <directory>
      Export the ten Jamminger frames and both original animation selectors.
    EnemyExtractor --rom <X1-USA.sfc> --x1-axemax-art --output <directory>
    EnemyExtractor --rom <X1-USA.sfc> --x1-raybit-art --output <directory>
    EnemyExtractor --rom <X1-USA.sfc> --x1-tombot-art --output <directory>
    EnemyExtractor --rom <X1-USA.sfc> --x1-object-layout <hex>
        Prints static OBJ transfer addresses and source and destination tile ranges as JSON.
    EnemyExtractor --rom <X1-USA.sfc> --x1-octopus-art --output <directory>
    EnemyExtractor --rom <X1-USA.sfc> --x1-chameleon-art --output <directory>
    EnemyExtractor --rom <X1-USA.sfc> --x1-eagle-art --output <directory>
    EnemyExtractor --rom <X1-USA.sfc> --x1-kuwanger-art --output <directory>
    EnemyExtractor --rom <X1-USA.sfc> --x1-snow-shooter-art --output <directory>
      Extracts eleven Snow Shooter body/projectile frames and three animation selectors.
    EnemyExtractor --rom <X1-USA.sfc> --x1-snowball-art --output <directory>
      Extracts fourteen Snowball body/debris/dust frames, native origins, palette and animation scripts.
    EnemyExtractor --rom <X1-USA.sfc> --x1-terrain-art --output <directory>
      Extracts actor2B terrain fragments with original per-stage palettes and source provenance.
    EnemyExtractor --rom <X3-USA.sfc> --x3-capsule-art --output <directory>
    EnemyExtractor --rom <X2-USA.sfc> --x2-room-door-art --output <directory>
    EnemyExtractor --rom <X3-USA.sfc> --x3-ride-armor --output <directory>
    EnemyExtractor --rom <X3-USA.sfc> --x3-room-door-art --output <directory>
      Extracts blue/pink capsule, hologram and all four complete part overlays, including scatter-loaded shared effects.
    EnemyExtractor --rom <X1-USA.sfc> --x1-capsule-art --output <directory>
      Extracts the ordinary X1 capsule body and Dr. Light atlases with original tile residency and palette.
    EnemyExtractor --rom <X2-USA.sfc> --x2-capsule-art --output <directory>
      Extracts the X2 body and Dr. Light atlases with native OAM geometry and E4 scene palette.
    EnemyExtractor --rom <X1-USA.sfc> --x1-capsule-overlay-art --output <directory>
      Extracts the four raw-DMA/OAM upgrade overlays, including the arm overlay used by Hadouken.
    EnemyExtractor --rom <X1-or-X2-USA.sfc> --capsule-celebration-art --output <directory>
      Extracts the five native player celebration layers for mixed armor presentation.
    EnemyExtractor --rom <X1-or-X2-or-X3-USA.sfc> --capsule-wait-art --output <directory>
      Extracts idle/blink/air wait images and independent armor layers from raw player DMA/OAM.
    EnemyExtractor --rom <X1-USA.sfc> --hadouken-art --output <directory>
    EnemyExtractor --rom <X2-USA.sfc> --shoryuken-art --output <directory>
    EnemyExtractor --rom <X3-USA.sfc> --saber-art --output <directory>
      Extracts technique player poses, independent armor layers and attack sprites from native DMA/OAM.
    Revision-pinned X1/X2/X3 USA extraction. No Python, rendering or audio dependency.
    """);
