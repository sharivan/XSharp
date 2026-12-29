using System.Dynamic;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

internal static class Program
{
    private static ControllerHotplugSmoke.Provider? controllerSmokeProvider;
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            if(args.Any(a=>a.StartsWith("--video-timing=")))return VideoTimingSmoke.Run(args);
            if (args.FirstOrDefault(a => a.StartsWith("--ui-bindings-only=")) is { } uiBindings)
                return UiBindingsSmoke.Run(uiBindings[19..]);
            if (args.Any(arg => arg.StartsWith("--native-sdl=")))
                return SdlNativePauseMenuSmoke.Run(args);
            var movieTrace = MovieSceneTraceSmoke.Parse(args);
            if (movieTrace != null)
                movieTrace.ResolveLevel(args);
            string? file = args.Length > 0 && args[0] != "--penguin" ? Path.GetFullPath(args[0]) : null;
            ushort point = args.Length > 1 ? ushort.Parse(args[1]) : (ushort) 0;
            string? capturePath = args.FirstOrDefault(a => a.StartsWith("--capture=")) is { } capture
                ? Path.GetFullPath(capture[10..]) : null;
            const string catfishOpening = "--catfish-opening=";
            const string heldCharge = "--movie-held-charge=";
            const string paletteMovie = "--catfish-palette-movie=";
            const string sandboxOption = "--sandbox-level-selector=";
            string? sandboxAssets = args.FirstOrDefault(a => a.StartsWith(sandboxOption)) is { } sandbox
                ? Path.GetFullPath(sandbox[sandboxOption.Length..]) : null;
            // Share a host's existing asset tree instead of copying regenerated audio into tests.
            Environment.CurrentDirectory = args.FirstOrDefault(a => a.StartsWith("--content-root=")) is { } contentRoot
                ? Path.GetFullPath(contentRoot[15..]) : AppContext.BaseDirectory;
            var level = new ProbeLevel(file == null ? LevelDefinition.FromResource("X1/Penguin", System.Reflection.Assembly.Load("XSharpDemo"), "XSharp.Demo.Assets.Levels.Penguin.xlevel") : LevelDefinition.FromFile(file))
            {
                OriginalGroundJumps = args.Contains("--original-ground-jumps"),
                CompareX3Movement = args.Any(a => a.StartsWith(heldCharge, StringComparison.Ordinal) ||
                    a.StartsWith(catfishOpening, StringComparison.Ordinal) || a.StartsWith(paletteMovie, StringComparison.Ordinal)),
                PrepareMixedAudio = args.Contains("--mixed-content-audio"),
                PrepareSubTanks = args.Contains("--sub-tank"),
                PrepareLiftThrusters = args.Contains("--lift-thrusters"),
                PrepareJellyAudio = args.Contains("--jelly-seeker-native-audio"),
                PrepareTrapperAudio = args.Contains("--trapper-native-audio"),
                PrepareAmenhopper = args.Contains("--amenhopper-splash") || args.Contains("--amenhopper-body"),
                PrepareFlamer = args.Contains("--flamer"),
                PrepareIgloo = args.Contains("--igloo"),
                PrepareRayBit = args.Contains("--raybit"),
                PrepareAxeMax = args.Contains("--axemax"),
                PrepareJamminger = args.Contains("--jamminger"),
                PrepareFlammingle = args.Contains("--flammingle"),
                PrepareSeaAttacker = args.Contains("--sea-attacker"),
                PrepareGulpfer = args.Contains("--gulpfer"),
                PrepareLadderYadder = args.Contains("--ladder-yadder"),
                PrepareSkyClaw = args.Contains("--sky-claw"),
                PrepareHotarion = args.Contains("--hotarion"),
                PrepareLiftCannon = args.Contains("--lift-cannon"),
                PrepareSpiky = args.Contains("--spiky"),
                PrepareSnowball = args.Contains("--snowball"),
                PrepareSnowShooter = args.Contains("--snow-shooter"),
                PrepareScripts = args.Contains("--scripting"),
                PrepareDropTarget = args.Contains("--asset-precache") || args.Contains("--chimera") || args.Contains("--ride-armor-station"),
                PrepareMenuLayout = args.Contains("--hud-layout"),
                PrepareGroundSineFaller = args.Contains("--ground-sine-faller"),
                PrepareCapsuleOverlay = args.Contains("--capsule-overlay"),
                PrepareX1CapsuleOverlay = args.Contains("--x1-capsule-overlay"),
                PrepareX1CapsuleHologram = args.Contains("--x1-capsule-hologram") || args.Contains("--x1-capsule-dialogue"),
                PrepareX1CapsuleDialogue = args.Contains("--x1-capsule-dialogue"),
                PrepareX1CapsulePlayer = args.Contains("--x1-capsule-player") || args.Contains("--x1-capsule-particle") || args.Contains("--x1-capsule-acquisition"),
                PrepareX1CapsuleWorld = args.Contains("--x2-capsule-world") || args.Contains("--x1-capsule-world") || args.Contains("--demo-strict-x1") || args.Contains("--penguin-capsule-walkout"),
                PrepareDialogue = args.Contains("--dialogue") || args.Contains("--dialogue-input") || args.Contains("--capsule-custom-dialogue"),
                PrepareX2CapsuleDialogue = args.Contains("--x2-capsule-dialogue"),
                PrepareCapsuleHologram = args.Contains("--capsule-hologram") || args.Contains("--capsule-dialogue"),
                PrepareCapsuleDialogue = args.Contains("--capsule-dialogue"),
                PrepareCapsuleParticle = args.Contains("--capsule-particle"),
                PrepareCapsuleAudio = args.Contains("--capsule-audio") || args.Contains("--capsule-audio-abort"),
                PrepareCapsuleWorld = args.Contains("--capsule-world") || args.Contains("--capsule-solid-contacts") || args.Contains("--capsule-wait-art")
            };
            bool nativeMenuSmoke = args.Contains("--native-pause-x1") || args.Contains("--native-pause-x2") || args.Contains("--native-pause-x3");
            var nativeMenuGame = args.Contains("--native-pause-x1") ? XSharp.Engine.Content.OriginalGame.X1 : args.Contains("--native-pause-x3") ? XSharp.Engine.Content.OriginalGame.X3 : XSharp.Engine.Content.OriginalGame.X2;
            bool campaign = args.Contains("--campaign") || nativeMenuSmoke && !args.Contains("--session-inventory");
            GameManager manager = args.Contains("--native-stage-exit") ? new NativePauseMenuSmoke.ExitCampaign(level) : campaign ? new CampaignGameManager("XSharp.CampaignSmoke", new[] { level }, level.Id) { InitialCheckpoint = point } : file == null ? new DemoGameManager("XSharp.PenguinDemo", level) { InitialCheckpoint = point } : new LevelTestGameManager(level)
            {
                InitialCheckpoint = point,
                ShowX1IntroPassword = movieTrace?.ShowX1IntroPassword == true
            };
            using Form form = movieTrace == null ? new Form() : new MovieSceneTraceSmoke.TraceWindow();
            form.ClientSize = new System.Drawing.Size(768, 672);
            form.ShowInTaskbar = false;
            if (args.Contains("--native-responsive"))
                form.ClientSize = new System.Drawing.Size(1280, 720);
            dynamic init = new ExpandoObject();
            init.control = form;
            string[] assetAssemblies = args.Where(a => a.StartsWith("--asset-package=")).Select(a => Path.GetFullPath(a[16..])).ToArray();
            const string profileOption = "--player-profile-asset=";
            string? profileAsset = args.FirstOrDefault(a => a.StartsWith(profileOption))?[profileOption.Length..];
            bool pauseEquipment = args.Contains("--pause-equipment");
            bool packagedEquipment = pauseEquipment && profileAsset != null;
            Action<BaseEngine> configure = host =>
            {
                host.ConsoleAutoConfig = false;
                if (args.Contains("--mine-cart") || args.Contains("--kuwanger") || args.Contains("--mandrill") || args.Contains("--armadillo") || args.Contains("--mammoth") || args.Contains("--octopus") || args.Contains("--chameleon") || args.Contains("--eagle") || args.Contains("--penguin-rematch") || args.Contains("--rangda") || args.Contains("--boss-handoff"))
                    host.PlayerProfile = XSharp.Engine.Players.PlayerProfile.X1Strict;
                if (args.Contains("--shotgun-ice") || args.Contains("--boomerang-cutter") || args.Contains("--chameleon-sting"))
                {
                    host.PlayerProfile = XSharp.Engine.Players.PlayerProfile.X1Strict;
                    host.EquipArmor(ArmorParts.Arms, new(OriginalGame.X1));
                }
                if (args.Contains("--bubble-splash") || args.Contains("--weapon-switch") || args.Contains("--breakables") || args.Contains("--spin-wheel") || args.Contains("--strike-chain") || args.Contains("--speed-burner") || args.Contains("--crystal-hunter") || args.Contains("--wheel-gator") || args.Contains("--magna-centipede") || args.Contains("--crystal-snail") || args.Contains("--bubble-crab") || args.Contains("--morph-moth") || args.Contains("--wire-sponge") || args.Contains("--flame-stag") || args.Contains("--ostrich-rocket"))
                {
                    host.PlayerProfile = XSharp.Engine.Players.PlayerProfile.X2;
                    host.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
                }
                if (args.FirstOrDefault(a => a.StartsWith("--charge-audio-profile=")) is { } chargeProfile)
                {
                    string name = chargeProfile[23..];
                    host.PlayerProfile = XSharp.Engine.Players.PlayerProfile.FromName(name);
                    host.PlayerBuster = XSharp.Engine.Players.BusterProfile.FromName(name);
                    if (args.Contains("--charge-audio-arms"))
                        host.EquipArmor(ArmorParts.Arms, new(name.StartsWith("x1") ? OriginalGame.X1 :
                            name == "x2" ? OriginalGame.X2 : OriginalGame.X3));
                }
                if(args.Contains("--gulpfer") || args.Contains("--ladder-yadder") || args.Contains("--sky-claw") || args.Contains("--hotarion") || args.Contains("--lift-cannon") || args.Contains("--missile"))
                {
                    host.PlayerProfile=XSharp.Engine.Players.PlayerProfile.X1;
                    host.PlayerBuster=XSharp.Engine.Players.BusterProfile.X1;
                }
                if (args.FirstOrDefault(a => a.StartsWith("--settings-profile=")) is { } settingsProfile)
                    host.PlayerProfile = XSharp.Engine.Players.PlayerProfile.FromName(settingsProfile[19..]);
                if (args.Contains("--sandbox-profile-switch"))
                    host.AllowPlayerProfileSwitching = true;
                if (args.Contains("--sandbox-profile-switch") && !args.Contains("--startup-from-environment"))
                {
                    host.PlayerProfile = XSharp.Engine.Players.PlayerProfile.X3;
                    host.PlayerHasZSaber = true;
                    host.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
                    host.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
                }
                if (args.Contains("--head-gunner-customer") || args.Contains("--head-gunner-masspro"))
                    host.PlayerProfile = XSharp.Engine.Players.PlayerProfile.X3;
                if (args.Contains("--room-doors"))
                    host.PlayerProfile = Environment.GetEnvironmentVariable("XSHARP_BUSTER") == "x2" ? XSharp.Engine.Players.PlayerProfile.X2 : XSharp.Engine.Players.PlayerProfile.X3;
                if(args.Contains("--escanail") || args.Contains("--atareeter") || args.Contains("--caterkiller") || args.Contains("--blady") || args.Contains("--earth-commander") || args.Contains("--helit") || args.Contains("--volt-kurageil") || args.Contains("--vile-escape") || args.Contains("--vile-countdown") || args.Contains("--vile-fortress") || args.Contains("--vile-mkii") || args.Contains("--godkarmachine") || args.Contains("--press-disposer") || args.Contains("--neon-tiger") || args.Contains("--tunnel-rhino") || args.Contains("--crush-crawfish") || args.Contains("--volt-catfish") || args.Contains("--toxic-seahorse") || args.Contains("--gravity-beetle") || args.Contains("--blast-hornet") || args.Contains("--blizzard-buffalo") || args.Contains("--snow-rider") || args.Contains("--wind-turbine") || args.Contains("--player-techniques") || args.Contains("--saber-contact") || args.Contains("--saber-neon") || args.Contains("--tornado-fang") || args.Contains("--frost-shield") || args.Contains("--gravity-well") || args.Contains("--triad-thunder") || args.Contains("--ray-splasher") || args.Contains("--acid-burst") || args.Contains("--parasitic-bomb") || args.Contains("--spinning-blade") || args.Contains("--rhino-rocks"))host.PlayerProfile=XSharp.Engine.Players.PlayerProfile.X3;
                if(args.Contains("--tornado-fang") || args.Contains("--frost-shield") || args.Contains("--gravity-well") || args.Contains("--triad-thunder") || args.Contains("--ray-splasher") || args.Contains("--acid-burst") || args.Contains("--parasitic-bomb") || args.Contains("--spinning-blade") || args.Contains("--rhino-rocks"))host.EquipArmor(ArmorParts.Arms,new(OriginalGame.X3));
                if (args.Contains("--saber-neon"))
                    host.RegisterSpecialWeapon(new("saber-smoke", "Saber cancellation fixture", 28, 1), _ => true);
                if (args.Contains("--x1-capsule-overlay") || args.Contains("--x1-capsule-hologram") ||
                    args.Contains("--x1-capsule-dialogue") || args.Contains("--x1-capsule-player") ||
                    args.Contains("--x1-capsule-particle") || args.Contains("--x1-capsule-acquisition") || args.Contains("--x1-capsule-world"))
                    host.PlayerProfile = XSharp.Engine.Players.PlayerProfile.X1;
                if (args.Contains("--scripting"))
                    ScriptingSmoke.Configure(host);
                if (args.Contains("--x1-capsule-native-placement"))
                    host.PlayerProfile = XSharp.Engine.Players.PlayerProfile.X1Strict;
                if (args.Contains("--x1-capsule-strict") || args.Contains("--penguin-capsule-walkout") || args.Contains("--penguin-native-audio"))
                    host.PlayerProfile = XSharp.Engine.Players.PlayerProfile.X1Strict;
                if (args.FirstOrDefault(a => a.StartsWith("--x1-capsule-hidden-profile=")) is { } hiddenCapsuleProfile)
                    host.PlayerProfile = XSharp.Engine.Players.PlayerProfile.FromName(hiddenCapsuleProfile[28..]);
                if (args.Contains("--x2-capsule-dialogue") || args.Contains("--x2-capsule-world") || args.Contains("--x2-capsule-native-placement"))
                    host.PlayerProfile = XSharp.Engine.Players.PlayerProfile.X2;
                if (args.Contains("--original-object-slots"))
                    host.UseOriginalObjectSlots = true;
                foreach (string path in assetAssemblies)
                    host.RegisterAssetAssembly(System.Reflection.Assembly.LoadFrom(path));
                if ((args[0] == "--penguin" || args.Contains("--foreground-blend")) && !assetAssemblies.Any(p => Path.GetFileNameWithoutExtension(p) == "XSharp.Assets.X1"))
                    host.RegisterAssetAssembly(System.Reflection.Assembly.Load("XSharp.Assets.X1"));
                if (args.Contains("--demo-native-menu") || args.Contains("--demo-native-music"))
                {
                    var player = host.PlayerProfile;
                    var physics = host.PlayerPhysics;
                    var buster = host.PlayerBuster;
                    var audio = host.CommonAudio;
                    XSharp.Demo.PenguinDemoConfiguration.ConfigurePauseMenu(host);
                    if (host.PlayerProfile != player || host.PlayerPhysics != physics || host.PlayerBuster != buster || host.CommonAudio != audio)
                        throw new InvalidOperationException("The demo menu changed gameplay profiles.");
                }
                if (nativeMenuSmoke)
                    NativePauseMenuSmoke.Configure(host, nativeMenuGame);
                if (nativeMenuSmoke && args.Contains("--native-zero-parts"))
                    NativePauseMenuSmoke.ConfigureZeroParts(host);
                if (packagedEquipment)
                {
                    host.ApplyPlayerProfileAsset(profileAsset!, weapon => weapon.Id == "fixture" ? new(
                        player => { player.ShootLemon(); return true; },
                        engine => engine.PrecacheEntityAssets<BusterLemon>())
                        : throw new ArgumentException($"The equipment smoke does not bind '{weapon.Id}'."));
                }
                else if (profileAsset != null)
                    host.ApplyPlayerProfileAsset(profileAsset);

                if (level.PrepareSubTanks)
                    host.PauseMenu = host.LoadPauseMenuAsset("Profiles/Custom/pause-menu.json");
                if (args.Contains("--x1-bee-blader") || args.Contains("--x1-intro-rescue") || args.Contains("--demo-strict-x1") || args.Contains("--x1-charge-admission") || args.Contains("--demo-assets-only"))
                    XSharp.Demo.PenguinDemoConfiguration.ConfigurePlayer(host);
                if (args.Contains("--x1-relaxed-charge"))
                    host.PlayerBuster = XSharp.Engine.Players.BusterProfile.X1;
                if (pauseEquipment && !packagedEquipment)
                {
                    host.PauseMenu = host.LoadPauseMenuAsset("Profiles/Custom/pause-menu.json");
                    host.RegisterSpecialWeapon(new("spark", "Spark", 5, 2), _ => true);
                }
            };
            if (args.Contains("--controller-hotplug"))
                controllerSmokeProvider = new();
            IGameContentModule[] modules = args.Contains("--demo-assets-only")
                ? [new XSharp.Enemies.X1.X1EnemiesModule(), new XSharp.Objects.X1.X1ObjectsModule(), new XSharp.Bosses.X1.X1BossesModule()]
                : XSharp.LevelSandbox.SandboxContent.CreateModules(args.Contains("--native-player-animation"),
                    XSharp.LevelSandbox.SandboxContent.UseNativeCameraBounds(args), args.Contains("--original-object-slots"));
            BaseEngine.Initialize(typeof(ScriptedLevelEngine), init, modules, manager, configure);
            var engine = BaseEngine.Engine;
            if (args.Contains("--boss-victory") && args.FirstOrDefault(a => a.StartsWith("--switch-level=")) is { } destination)
                engine.LoadLevelPackage(destination["--switch-level=".Length..], point);
            if (args.Contains("--room-doors"))
            {
                RoomDoorSmoke.CheckStandardClosing(engine);
                foreach (string option in args.Where(a => a.StartsWith("--switch-level=")))
                {
                    for (int i = 0; i < 8; i++) BaseEngine.RunSingleFrame();
                    engine.LoadLevelPackage(option["--switch-level=".Length..]);
                    RoomDoorSmoke.CheckStandardClosing(engine);
                }
            }
            if (args.Contains("--demo-assets-only"))
            {
                const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                var packages = (XSharp.Assets.AssetPackageCollection)typeof(BaseEngine).GetField("assetPackages", flags)!.GetValue(engine)!;
                var types = (HashSet<Type>)typeof(BaseEngine).GetField("preparedEntityAssets", flags)!.GetValue(engine)!;
                if (packages.Packages.Any(p => p.Name.StartsWith("XSharp.Assets.X2") || p.Name.StartsWith("XSharp.Assets.X3")) ||
                    types.Contains(typeof(XSharp.Engine.Entities.Weapons.X2BubbleSplashWeapon)) ||
                    types.Contains(typeof(XSharp.Engine.Entities.Weapons.X2CrystalHunterWeapon)) ||
                    types.Contains(typeof(XSharp.Engine.Entities.Weapons.X3RaySplasherWeapon)) ||
                    types.Contains(typeof(XSharp.Engine.Entities.Weapons.X3AcidBurstWeapon)) ||
                    types.Contains(typeof(XSharp.Engine.Entities.Weapons.X3ParasiticBombWeapon)) ||
                    types.Contains(typeof(XSharp.Engine.Entities.Weapons.X3TriadThunderWeapon)) ||
                    types.Contains(typeof(XSharp.Engine.Entities.Weapons.X3GravityWellWeapon)) ||
                    types.Contains(typeof(XSharp.Engine.Entities.Weapons.X3FrostShieldWeapon)))
                    throw new InvalidOperationException("The X1-only demo acquired an optional X2/X3 asset dependency.");
                Console.WriteLine("PASS X1/common-only asset mounts; no optional X2/X3 weapon precache.");
            }
            if (engine.ROMPath != null || typeof(BaseEngine).Assembly.GetReferencedAssemblies().Any(a => a.Name == "MegaEDX"))
                throw new InvalidOperationException("Production level load acquired a ROM dependency.");
            if (movieTrace != null)
                return movieTrace.Run(engine);
            for (int channel = 0; channel < 8; channel++)
                engine.GetSoundChannelByIndex(channel).Volume = 0;
            if (args.Contains("--demo-initial-armor"))
                return StrictX1DemoSmoke.RunStartupArmor(engine);
            const string startupAbility = "--startup-armor-ability=";
            if (args.FirstOrDefault(a => a.StartsWith(startupAbility, StringComparison.Ordinal)) is { } abilityCase)
                return ArmorAbilityStartupSmoke.Run(engine, abilityCase[startupAbility.Length..]);
            if (args.Contains("--x1-checkpoint-background"))
                return LevelAnimationSmoke.RunCheckpointBackground(engine);
            if (args.Contains("--x2-desert-background"))
                return LevelAnimationSmoke.RunDesertBackground(engine);
            if (args.Contains("--x1-scenery-background"))
                return LevelAnimationSmoke.RunX1SceneryBackground(engine);
            if (args.Contains("--x1-slide-cannon"))
                return SlideCannonSmoke.Run(engine, callback => ((ScriptedLevelEngine)engine).BeforePresent = callback);
            if (args.Contains("--fortress-platforms"))
                return LevelAnimationSmoke.RunFortressPlatforms(engine);
            if (args.Contains("--airport-platforms"))
                return LevelAnimationSmoke.RunAirportPlatforms(engine);
            if (args.Contains("--sine-faller-emitter"))
            {
                for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
                engine.Player.GodMode = engine.Player.NoClip = true;
                engine.Camera.FocusOn = null!;
                engine.NoCameraConstraints = true;
                for (int x = 2720; x <= 3040; x += 4)
                {
                    engine.Camera.SetOrigin((x, 522), false);
                    engine.Player.Origin = (x, 522);
                    BaseEngine.RunSingleFrame();
                }
                var faller = engine.Entities.OfType<XSharp.Engine.Entities.Enemies.SineFaller>().Single(e => e.Alive);
                if (faller.EmitterOrigin != new XSharp.Math.Fixed.Geometry.Vector(3120, 522) ||
                    faller.State != XSharp.Engine.Entities.Enemies.SineFallerState.FALLING)
                    throw new InvalidOperationException($"Unexpected emitter or phase at {faller.Origin}.");
                Console.WriteLine($"PASS fortress Sine Faller from {faller.EmitterOrigin} at {faller.Origin}");
                return 0;
            }
            if (args.Contains("--ride-armor-station"))
                return LevelAnimationSmoke.RunStation(engine, keys => ((ScriptedLevelEngine)engine).Input = keys,
                    callback => ((ScriptedLevelEngine)engine).BeforePresent = callback, capturePath);
            if (args.Contains("--drill-waying"))
                return LevelAnimationSmoke.RunDrillWaying(engine, Path.GetFileNameWithoutExtension(args[0]));
            if (args.Contains("--hell-crusher"))
                return LevelAnimationSmoke.RunHellCrusher(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--rolling-rocks"))
                return LevelAnimationSmoke.RunRollingRocks(engine);
            if (args.Contains("--rhino-rocks"))
                return LevelAnimationSmoke.RunRhinoRocks(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--ganseki-carrier"))
                return LevelAnimationSmoke.RunGansekiCarrier(engine);
            if (args.Contains("--ganseki-mine"))
                return LevelAnimationSmoke.RunGansekiMine(engine);
            if (args.Contains("--drimole-w"))
                return LevelAnimationSmoke.RunDrimoleW(engine);
            if (args.Contains("--wild-tank"))
                return LevelAnimationSmoke.RunWildTank(engine);
            if (args.Contains("--mud-pourer"))
                return LevelAnimationSmoke.RunMudPourer(engine);
            if (args.Contains("--mine-tortoise"))
                return LevelAnimationSmoke.RunMineTortoise(engine);
            if (args.Contains("--player-terrain")) return PlayerTerrainSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--player-water")) return LevelAnimationSmoke.RunPlayerWater(engine);
            if (args.Contains("--mine-cart")) return LevelAnimationSmoke.RunMineCart(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--escanail"))
            {
                if (args.Contains("--vile-alive"))
                    engine.LoadLevel(LevelDefinition.FromFile(file!, StageVariant.VileAlive), point);
                return LevelAnimationSmoke.RunEscanail(engine);
            }
            if (args.Contains("--atareeter"))
                return LevelAnimationSmoke.RunAtareeter(engine);
            if (args.Contains("--caterkiller"))
                return LevelAnimationSmoke.RunCaterkiller(engine);
            if (args.Contains("--blady"))
                return LevelAnimationSmoke.RunBlady(engine);
            if (args.Contains("--earth-commander"))
                return LevelAnimationSmoke.RunEarthCommander(engine);
            if (args.Contains("--helit"))
                return LevelAnimationSmoke.RunHelit(engine);
            if (args.Contains("--de-voux"))
                return LevelAnimationSmoke.RunDeVoux(engine);
            if (args.Contains("--chimera"))
                return LevelAnimationSmoke.RunChimera(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--ride-armor-module"))
                return LevelAnimationSmoke.RunRideArmorModule(engine,
                    callback => ((ScriptedLevelEngine)engine).BeforePresent = callback);
            if (args.Contains("--terrain-blocks"))
                return LevelAnimationSmoke.RunTerrainBlocks(engine);
            if (args.FirstOrDefault(a => a.StartsWith(catfishOpening)) is { } openingPath)
                return LevelAnimationSmoke.RunCatfishOpening(engine, openingPath[catfishOpening.Length..], args.Contains("--catfish-controllers"));
            const string x2Opening = "--x2-opening=";
            const string openingCapture = "--opening-capture=";
            if (args.FirstOrDefault(a => a.StartsWith(x2Opening)) is { } x2Start)
                return LevelAnimationSmoke.RunX2Opening(engine, x2Start[x2Opening.Length..],
                    args.FirstOrDefault(a => a.StartsWith(openingCapture))?[openingCapture.Length..]);
            if (args.FirstOrDefault(a => a.StartsWith(heldCharge)) is { } held)
                return HeldChargeMovieSmoke.Run(engine, held[heldCharge.Length..]);
            const string x2PaletteMovie = "--x2-palette-movie=";
            if (args.FirstOrDefault(a => a.StartsWith(x2PaletteMovie)) is { } x2Movie)
                return LevelAnimationSmoke.RunX2PaletteMovie(engine, x2Movie[x2PaletteMovie.Length..]);
            if (args.FirstOrDefault(a => a.StartsWith(paletteMovie)) is { } catfish)
                return LevelAnimationSmoke.RunCatfishPaletteMovie(engine, args[0], catfish[paletteMovie.Length..]);
            if (args.Contains("--current-field"))
                return LevelAnimationSmoke.RunCurrentField(engine);
            if (args.Contains("--debris-material"))
                return LevelAnimationSmoke.RunDebrisMaterial(engine);
            if (args.Contains("--fortress-blend"))
                return LevelAnimationSmoke.RunFortressBlend(engine);
            if (args.Contains("--foreground-blend"))
                return LevelAnimationSmoke.RunForegroundBlend(engine);
            if (args.Contains("--scene-transfer"))
                return LevelAnimationSmoke.RunSceneTransfer(engine);
            if (args.Contains("--background-crossing") || args.Contains("--intro-skip"))
                return LevelAnimationSmoke.RunBackgroundCrossing(engine, args.Contains("--intro-skip"),
                    keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--hornet-roof"))
                return HornetSpawnSmoke.RunRoof(engine);
            if (args.Contains("--hornet-spawn"))
                return HornetSpawnSmoke.Run(engine, capturePath);
            if (args.Contains("--hornet-breakables"))
                return HornetBreakableSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--sea-canthller"))
                return SeaCanthllerSmoke.Run(engine);
            bool traceStartup = args.Contains("--trace-startup");
            var opening = engine.Entities.OfType<XSharp.Engine.Entities.Logical.CameraIntro>().SingleOrDefault();
            int openingFrames = 0;
            for (int tick = 0; tick < 420 + openingFrames; tick++)
            {
                BaseEngine.RunSingleFrame();
                if (opening?.Playing == true && ++openingFrames > 3600)
                    throw new InvalidOperationException("Opening camera failed to hand off within 3600 frames.");
                if (traceStartup && (tick % 10 == 9 || engine.Player.MarkedToRemove))
                    Console.WriteLine($"tick={tick+1} frame={engine.FrameCounter} ready={engine.ReadyHUD?.Alive} active={engine.Player.Alive} hp={engine.Player.Health} pos={engine.Player.Origin} speed={engine.Player.Velocity} camera={engine.Camera.LeftTop}");
            }
            if (!engine.Player.Alive)
                throw new InvalidOperationException("The player did not survive normal level startup.");
            if (args.Contains("--x2-rabbit"))
            {
                var host = (ScriptedLevelEngine)engine;
                return X2RabbitSceneSmoke.Run(engine, keys => { host.Input = keys; host.RunSceneFrame(); },
                    host.ReadStagePixels, host.ReadSpritePixels);
            }
            if (args.Contains("--head-gunner-customer") || args.Contains("--head-gunner-masspro"))
                return HeadGunnerSmoke.Run(engine, args.Contains("--head-gunner-customer"),
                    ((ScriptedLevelEngine)engine).CheckRenderedSprite);
            if (args.Contains("--native-camera-bounds") &&
                !engine.Entities.OfType<XSharp.Gameplay.X2.CameraBoundsController>().Any(c => c.Alive))
                throw new InvalidOperationException("The X2 camera bounds controller was not installed.");
            if (args.Contains("--x1-bee-blader"))
                return BeeBladerSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--x1-intro-rescue"))
                return IntroRescueSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys, capturePath);
            if (args.Contains("--raybit")) return RayBitSmoke.Run(engine);
            if (args.Contains("--axemax"))
            {
                AxeMaxAudioSmoke.Check(engine);
                Console.WriteLine(JsonSerializer.Serialize(new {axeMax=true,saveResumeFrames=120,atlasFrames=14,preparedSounds=true,muted=true}));
                return 0;
            }
            if (args.Contains("--jamminger")) return JammingerSmoke.Run(engine);
            if (args.Contains("--flammingle")) return FlammingleSmoke.Run(engine);
            if (args.Contains("--missile")) return MissileSmoke.Run(engine,keys=>((ScriptedLevelEngine)engine).Input=keys);
            if (args.Contains("--level-animation")) return LevelAnimationSmoke.Run(engine);
            if (args.Contains("--stage07-palette")) return X2Stage07PaletteSmoke.Run(engine);
            if (args.Contains("--god-abyss")) return GodRecoverySmoke.Run(engine,keys=>((ScriptedLevelEngine)engine).Input=keys);
            if (args.Contains("--sea-attacker")) return SeaAttackerSmoke.Run(engine);
            if (args.Contains("--sky-claw")) return SkyClawSmoke.Run(engine,keys=>((ScriptedLevelEngine)engine).Input=keys);
            if (args.Contains("--hotarion"))
            {
                var host = (ScriptedLevelEngine)engine;
                return HotarionSmoke.Run(engine, keys => host.Input = keys, host.ReadStagePixels,
                    callback => host.BeforePresent = callback);
            }
            if (args.Contains("--lift-cannon")) return LiftCannonSmoke.Run(engine,keys=>((ScriptedLevelEngine)engine).Input=keys);
            if (args.Contains("--ladder-yadder")) return LadderYadderSmoke.Run(engine);
            if (args.Contains("--gulpfer")) return GulpferSmoke.Run(engine,keys=>((ScriptedLevelEngine)engine).Input=keys);
            if (args.Contains("--spiky")) return SpikySmoke.Run(engine);
            if (args.Contains("--igloo")) return IglooSmoke.Run(engine);
            if (args.Contains("--snowball")) return SnowballSmoke.Run(engine);
            if (args.Contains("--snow-shooter")) return SnowShooterSmoke.Run(engine);
            if (args.Contains("--saber-contact"))
                return SaberContactSmoke.Run(engine);
            const string crusherOption = "--crusher-movie=";
            if (args.FirstOrDefault(a => a.StartsWith(crusherOption)) is { } crusher)
                return CrusherMovieSmoke.Run(engine, crusher[crusherOption.Length..], args.Contains("--diagnostic-cross-build"));
            if (args.FirstOrDefault(a => a.StartsWith("--capsule-movie=")) is { } movie)
                return CapsuleMovieSmoke.Run(engine, movie[16..], args.Contains("--diagnostic-cross-build"));
            const string wallMovieOption = "--wall-contact-movie=";
            if (args.FirstOrDefault(a => a.StartsWith("--timing-movie=")) is { } timingMovie)
                return VideoTimingMovieSmoke.Run(engine, timingMovie[15..], args.Contains("--diagnostic-cross-build"));
            if (args.FirstOrDefault(a => a.StartsWith(wallMovieOption)) is { } wallMovie)
                return WallContactMovieSmoke.Run(engine, wallMovie[wallMovieOption.Length..], args.Contains("--diagnostic-cross-build"));
            if (args.Contains("--penguin-capsule-walkout"))
                return PenguinCapsuleWalkoutSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys, args.Contains("--hold-right"));
            if (args.Contains("--breakables"))
                return BreakableSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--weapon-hud"))
                return WeaponHudSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys,
                    capturePath, callback => ((ScriptedLevelEngine)engine).BeforePresent = callback);
            if (args.Contains("--weapon-switch"))
                return WeaponSwitchSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--spin-wheel"))
                return SpinWheelSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys,
                    capturePath, callback => ((ScriptedLevelEngine)engine).BeforePresent = callback);
            if (args.Contains("--strike-chain"))
                return StrikeChainSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys,
                    capturePath, callback => ((ScriptedLevelEngine)engine).BeforePresent = callback);
            if (args.Contains("--speed-burner"))
                return SpeedBurnerSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys,
                    capturePath, callback => ((ScriptedLevelEngine)engine).BeforePresent = callback);
            if (args.Contains("--crystal-hunter"))
                return CrystalHunterSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys,
                    capturePath, callback => ((ScriptedLevelEngine)engine).BeforePresent = callback);
            if (args.Contains("--penguin-drops"))
                return PenguinDropSmoke.Run(engine);
            if (args.Contains("--boomerang-cutter"))
                return BoomerangCutterSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--shotgun-ice"))
                return ShotgunIceSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys,
                    ((ScriptedLevelEngine)engine).CheckRenderedSprite);
            if (args.Contains("--chameleon-sting"))
                return ChameleonStingSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys,
                    ((ScriptedLevelEngine)engine).CheckRenderedSprite);
            if (args.Contains("--stage-variants"))
                return StageVariantSmoke.Run(engine, file!);
            if (args.Contains("--bubble-splash"))
                return BubbleSplashSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--ray-splasher"))
                return RaySplasherSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--acid-burst"))
                return AcidBurstSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--parasitic-bomb"))
                return ParasiticBombSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--spinning-blade"))
                return SpinningBladeSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--triad-thunder"))
                return TriadThunderSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--gravity-well"))
                return GravityWellSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--frost-shield"))
                return FrostShieldSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--tornado-fang"))
                return TornadoFangSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys,
                    capturePath, callback => ((ScriptedLevelEngine)engine).BeforePresent = callback);
            if (args.Contains("--saber-neon"))
                return SaberNeonSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
              if (args.Any(a => a.StartsWith("--settings-profile=")))
                  return PauseSettingsSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys,
                      callback => ((ScriptedLevelEngine)engine).BeforePresent = callback, capturePath);
            if (args.Contains("--sandbox-profile-switch"))
                return SandboxProfileSwitchSmoke.Run(engine, file!, args.First(a => a.StartsWith("--switch-level="))[15..],
                    args.Contains("--startup-from-environment"));
            if (args.Contains("--player-health-settings"))
                return PlayerHealthSettingsSmoke.Run(engine);
            if (args.Contains("--demo-strict-x1"))
                return StrictX1DemoSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--x1-charge-admission"))
                return X1ChargeAdmissionSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys,
                    args.Contains("--x1-relaxed-charge"));
            if (args.Any(a => a.StartsWith("--charge-audio-profile=")))
                return BusterChargeAudioSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--sigma-fortress-collision"))
                return SigmaFortressCollisionSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys, file,
                    args.Contains("--sigma-cycle-levels"), args.Contains("--sigma-force-gc"));
            if (args.Contains("--capsule-overlay"))
                return X3CapsuleOverlaySmoke.Run(engine, capturePath, args.Contains("--capsule-hyper-only"));
            if (args.Contains("--capsule-hologram"))
                return X3CapsuleHologramSmoke.Run(engine, capturePath);
            if (args.Contains("--capsule-dialogue"))
                return X3CapsuleDialogueSmoke.Run(engine, capturePath);
            if (args.Contains("--capsule-particle"))
                return X3CapsuleParticleSmoke.Run(engine, capturePath);
            if (args.Contains("--capsule-solid-contacts"))
                return X3CapsuleContactSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--capsule-wait-art"))
                return CapsuleWaitArtSmoke.Run(engine);
            if (args.Contains("--capsule-world"))
                return X3CapsuleWorldSmoke.Run(engine, capturePath,
                    args.FirstOrDefault(a => a.StartsWith("--capsule-world-sequence=")) is { } sequence
                        ? Enum.Parse<XSharp.Engine.Entities.Objects.X3CapsuleSequence>(sequence.Split('=', 2)[1])
                        : XSharp.Engine.Entities.Objects.X3CapsuleSequence.Legs,
                    args.Contains("--capsule-world-refuse"), args.Contains("--capsule-mixed-armor"),
                    args.FirstOrDefault(a => a.StartsWith("--capsule-entry-vy=")) is { } entryVelocity
                        ? double.Parse(entryVelocity.Split('=', 2)[1], System.Globalization.CultureInfo.InvariantCulture) : null,
                    args.Contains("--capsule-capture-entry"), args.Contains("--capsule-capture-wait"), args.Contains("--capsule-face-left"), args.Contains("--capsule-audio-abort"), level.PrepareCapsuleAudio);
            if (args.Contains("--capsule-native-placement"))
                return X3CapsuleWorldSmoke.ValidateNativePlacement(engine);
            if (args.Contains("--lift-thrusters"))
                return LiftPlatformThrusterSmoke.Run(engine);
            if (controllerSmokeProvider != null)
                return ControllerHotplugSmoke.Run(engine, controllerSmokeProvider);
            if (args.Contains("--native-event-activation"))
                return NativeEventActivationSmoke.Run(engine);
            if (args.Contains("--x1-placed-sub-tank"))
                return SubTankSmoke.RunX1Placement(engine);
            if (args.Contains("--persistent-collectibles"))
                return PersistentCollectiblesSmoke.Run(engine);
            if (args.Contains("--x2-giga-crush"))
                return X2GigaCrushSmoke.Run(engine, keys => ((ScriptedLevelEngine) engine).Input = keys, capturePath);
            if (args.Contains("--x3-hyper-charge"))
                return X3HyperChargeSmoke.Run(engine, keys => ((ScriptedLevelEngine) engine).Input = keys);
            if (args.Contains("--x3-buster-trails"))
                return X3BusterTrailSmoke.Run(engine, capturePath);
            if (args.Contains("--x3-helmet-recovery"))
                return X3HelmetRecoverySmoke.Run(engine, capturePath);
            if (args.Contains("--x1-armor-terrain"))
                return X1ArmorTerrainSmoke.Run(engine, keys => ((ScriptedLevelEngine) engine).Input = keys);
            if (args.Contains("--demo-native-music"))
                return NativePauseMenuSmoke.RunMusic(engine, keys => ((ScriptedLevelEngine) engine).Input = keys);
            if (args.Contains("--demo-native-menu"))
                return NativePauseMenuSmoke.RunDemoDefault(engine,
                keys => ((ScriptedLevelEngine) engine).Input = keys, callback => ((ScriptedLevelEngine) engine).BeforePresent = callback);
            if (nativeMenuSmoke && args.Contains("--pause-regression"))
                return PauseRegressionSmoke.Run(engine, keys => ((ScriptedLevelEngine) engine).Input = keys);
            if (nativeMenuSmoke && args.Contains("--native-zero-parts"))
                return NativePauseMenuSmoke.RunZeroParts(engine, keys => ((ScriptedLevelEngine) engine).Input = keys);
            if (nativeMenuSmoke && args.Contains("--native-responsive"))
                return NativePauseMenuSmoke.RunResponsive(engine, keys => ((ScriptedLevelEngine) engine).Input = keys, capturePath,
                callback => ((ScriptedLevelEngine) engine).BeforePresent = callback);
            if (nativeMenuSmoke && args.Contains("--native-scene-brightness"))
                return NativePauseMenuSmoke.RunSceneBrightness(engine,
                keys => ((ScriptedLevelEngine) engine).Input = keys, callback => ((ScriptedLevelEngine) engine).BeforePresent = callback);
            if (nativeMenuSmoke && args.Contains("--native-resource-timing"))
                return NativePauseMenuSmoke.RunResourceTiming(engine, keys => ((ScriptedLevelEngine) engine).Input = keys);
            if (nativeMenuSmoke && args.Contains("--native-brightness"))
                return NativePauseMenuSmoke.RunBrightness(engine, keys => ((ScriptedLevelEngine) engine).Input = keys);
            if (nativeMenuSmoke && args.Contains("--native-opening-input"))
                return NativePauseMenuSmoke.RunOpeningInput(engine, keys => ((ScriptedLevelEngine) engine).Input = keys, nativeMenuGame);
            if (nativeMenuSmoke && args.Contains("--native-stage-exit"))
                return NativePauseMenuSmoke.RunStageExit(engine, keys => ((ScriptedLevelEngine) engine).Input = keys, nativeMenuGame);
            if (nativeMenuSmoke && args.Contains("--native-empty-reserve"))
                return NativePauseMenuSmoke.RunEmptyReserve(engine, keys => ((ScriptedLevelEngine) engine).Input = keys);
            if (nativeMenuSmoke)
                return NativePauseMenuSmoke.Run(engine, keys => ((ScriptedLevelEngine) engine).Input = keys, capturePath, nativeMenuGame);
            if (args.Contains("--convar-policies"))
                return ConVarPolicySmoke.Run(engine);
            if (args.Contains("--console") || args.Contains("--console-interactive"))
                return ConsoleSmoke.Run(form, engine, args.Contains("--console-interactive"));
            if (args.Contains("--hud-layout"))
                return HUDLayoutSmoke.Run(engine, keys => ((ScriptedLevelEngine) engine).Input = keys, capturePath);
            if (args.Contains("--scripting"))
                return ScriptingSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys,
                    ((ScriptedLevelEngine)engine).RunSceneFrame);
            if (args.Contains("--player-capture"))
                return PlayerCaptureSmoke.Run(engine, keys => ((ScriptedLevelEngine) engine).Input = keys);
            if (args.Contains("--command-dash"))
                return CommandDashSmoke.Run(engine, keys => ((ScriptedLevelEngine) engine).Input = keys);
            if (args.Contains("--frame-advance-bindings"))
                return FrameAdvanceBindingsSmoke.Run(engine, enabled => ((ScriptedLevelEngine)engine).UseKeyboardInput = enabled);
            if(args.Contains("--player-techniques"))
                return PlayerTechniquesSmoke.Run(engine,keys=>((ScriptedLevelEngine)engine).Input=keys, capturePath,
                    callback => ((ScriptedLevelEngine)engine).BeforePresent = callback);
            if (args.Contains("--x1-capsule-overlay"))
                return X1CapsuleOverlaySmoke.Run(engine, capturePath);
            if (args.Contains("--x1-capsule-hologram"))
                return X1CapsuleHologramSmoke.Run(engine, capturePath);
            if (args.Contains("--x1-capsule-dialogue"))
                return X1CapsuleDialogueSmoke.Run(engine, capturePath);
            if (args.Contains("--x2-capsule-dialogue"))
                return X2CapsuleDialogueSmoke.Run(engine, capturePath);
            if (args.Contains("--x1-capsule-particle"))
                return X1CapsuleParticleSmoke.Run(engine, capturePath);
            if (args.Contains("--x1-capsule-acquisition"))
                return X1CapsuleAcquisitionSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--x2-capsule-native-placement"))
                return X2CapsuleWorldSmoke.ValidateNativePlacement(engine);
            if (args.Contains("--x2-capsule-world"))
                return X2CapsuleWorldSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys,
                    args.Contains("--capsule-custom-dialogue"));
            if (args.Contains("--x1-capsule-world"))
                return X1CapsuleWorldSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys,
                    args.Contains("--capsule-custom-dialogue"));
            if (args.Contains("--x1-capsule-native-placement"))
                return X1CapsuleWorldSmoke.ValidateNativePlacement(engine);
            if (args.Contains("--dialogue"))
                return DialogueSmoke.Run(engine, capturePath);
            if (args.Contains("--dialogue-input"))
                return DialogueInputSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--x1-capsule-player"))
                return X1CapsulePlayerSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys, capturePath);
            if (args.Contains("--x1-arm-muzzle"))
                return X1ArmMuzzleSmoke.Run(engine, keys => ((ScriptedLevelEngine) engine).Input = keys);
            if (args.Contains("--x2-item-tracer"))
                return X2ItemTracerSmoke.Run(engine, keys => ((ScriptedLevelEngine) engine).Input = keys);
            if (args.Contains("--flamer"))
                return FlamerSmoke.Run(engine);
            if (args.Contains("--ground-sine-faller"))
                return GroundSineFallerSmoke.Run(engine);
            if (args.Contains("--entity-io"))
                return EntityOutputSmoke.Run(engine, ((ScriptedLevelEngine)engine).RunSceneFrame);
            if (args.Contains("--branch-listener"))
                return BranchListenerSmoke.Run(engine, args.Contains("--branch-group"));
            if (args.Contains("--line-output"))
                return LineOutputSmoke.Run(engine);
            if (args.Contains("--logic-case"))
                return LogicCaseSmoke.Run(engine);
            if (args.Contains("--math-remap"))
                return MathRemapSmoke.Run(engine);
            if (args.Contains("--authoring"))
            {
                var timer = engine.Entities.OfType<XSharp.Engine.Entities.Logical.LogicalTimer>().Single(t => t.TargetName == "training_timer");
                if (timer.Enabled || engine.EntityOutputs.PendingCount != 0 || engine.Console.Lines.Count(l => l.Text.Contains("Snow Training: authored entity outputs are running.")) != 1)
                    throw new InvalidOperationException("The authored timer/console/once/disable chain did not execute exactly once.");
                for (int channel = 0; channel < 8; channel++)
                    if (engine.GetSoundChannelByIndex(channel) is not XSharp.Engine.Sound.NAudioSoundChannel { Muted: true, OutputVolume: 0 })
                        throw new InvalidOperationException("The authoring smoke became audible.");
                Console.WriteLine("Authored Snow Training: native startup, exactly one console output, self-disable and empty pending queue passed after 420 muted frames.");
                return 0;
            }
            if (args.Contains("--armor-capsule-acquisition"))
                return ArmorCapsuleAcquisitionSmoke.Run(engine);
            if (args.Contains("--spawn-landing"))
            {
                if (engine.Player.PlayerSpawning || !engine.Player.Standing || !engine.Player.Landed || engine.Player.Velocity.Y != 0)
                    throw new InvalidOperationException($"Level startup did not complete teleport landing: origin={engine.Player.Origin}, velocity={engine.Player.Velocity}, spawning={engine.Player.PlayerSpawning}, landed={engine.Player.Landed}.");
                Console.WriteLine(JsonSerializer.Serialize(new
                {
                    spawnLanding = true,
                    standalone = engine.ROMPath == null,
                    checkpoint = engine.CurrentCheckpoint.Point,
                    x = (double) engine.Player.Origin.X,
                    y = (double) engine.Player.Origin.Y,
                    feet = (double) engine.Player.CollisionBox.Bottom,
                    profile = engine.Player.Physics.Name
                }));
                return 0;
            }
            if (sandboxAssets != null)
                return SandboxSelectionSmoke.Run(form, engine, sandboxAssets);
            if (args.Contains("--pararoid-s38"))
                return PararoidS38Smoke.Run(engine, capturePath);
            if (args.Contains("--hanged-reploid"))
                return HangedReploidSmoke.Run(engine, capturePath);
            if (args.Contains("--hanged-head"))
                return HangedReploidHeadSmoke.Run(engine, capturePath);
            if (args.Contains("--disk-boy"))
                return DiskBoySmoke.Run(engine, capturePath);
            if (args.Contains("--cannon-driver-fragments"))
                return CannonDriverFragmentSmoke.Run(engine, capturePath);
            if (args.Contains("--cannon-driver-trail"))
                return CannonDriverTrailSmoke.Run(engine, capturePath);
            if (args.Contains("--cannon-driver-heavy"))
                return CannonDriverHeavySmoke.Run(engine, capturePath);
            if (args.Contains("--cannon-driver-light"))
                return CannonDriverLightSmoke.Run(engine, capturePath);
            if (args.Contains("--cannon-driver-intro"))
                return CannonDriverIntroSmoke.Run(engine);
            if (args.Contains("--cannon-driver-body"))
                return CannonDriverBodySmoke.Run(engine, capturePath);
            if (args.Contains("--cannon-driver-ambient"))
                return CannonDriverAmbientSmoke.Run(engine, capturePath);
            if (args.Contains("--amenhopper-splash"))
                return AmenhopperSplashSmoke.Run(engine, capturePath);
            if (args.Contains("--amenhopper-body"))
                return AmenhopperBodySmoke.Run(engine);
            if (args.Contains("--amenhopper-terrain"))
                return AmenhopperTerrainSmoke.Run(engine);
            if (args.Contains("--pararoid-v1"))
                return PararoidV1Smoke.Run(engine, capturePath);
            if (args.Contains("--pararoid-r5"))
                return PararoidR5Smoke.Run(engine, keys => ((ScriptedLevelEngine) engine).Input = keys, capturePath);
            if (args.Contains("--garakuta"))
                return GarakutaRobotSmoke.Run(engine, capturePath);
            if (args.Contains("--crush-crawfish"))
                return CrushCrawfishSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--tunnel-rhino"))
                return TunnelRhinoSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--room-doors"))
                return RoomDoorSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--boss-handoff"))
                return BossHandoffSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--rangda"))
                return RangdaSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--penguin-rematch"))
                return PenguinRematchSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--eagle"))
                return EagleSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--chameleon"))
                return ChameleonSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--octopus"))
                return OctopusSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--mammoth"))
                return MammothSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--armadillo"))
                return ArmadilloSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--mandrill"))
                return MandrillSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--kuwanger"))
                return KuwangerSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--wheel-gator"))
                return WheelGatorSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--magna-centipede"))
                return MagnaCentipedeSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--crystal-snail"))
                return CrystalSnailSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--bubble-crab"))
                return BubbleCrabSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--morph-moth"))
                return MorphMothSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--wire-sponge"))
                return WireSpongeSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--flame-stag"))
                return FlameStagSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--volt-kurageil"))
            {
                var host = (ScriptedLevelEngine)engine;
                return VoltKurageilSmoke.Run(engine, keys => host.Input = keys, host.ReadStagePixels,
                    callback => host.BeforePresent = callback);
            }
            if (args.Contains("--vile-escape"))
                return VileEscapeSmoke.Run(engine, file!, keys => ((ScriptedLevelEngine)engine).Input = keys, args.Contains("--unpowered"));
            if (args.Contains("--vile-countdown"))
                return VileCountdownSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--bit-room") || args.Contains("--byte-room"))
                return PoliceRoomSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys, args.Contains("--byte-room"), file!);
            if (args.Contains("--vile-transport"))
                return VileTransportSmoke.Run(engine, file!, args.Contains("--round-trip") ? keys => ((ScriptedLevelEngine)engine).Input = keys : null, args.Contains("--destroy-vile"));
            if (args.Contains("--vile-fortress"))
                return VileFortressSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys, args.Contains("--destroy-vile"));
            if (args.Contains("--vile-mkii"))
                return VileMkIISmoke.Run(engine, file!, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--godkarmachine"))
                return GodkarmachineSmoke.Run(engine, file!, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--press-disposer"))
                return PressDisposerSmoke.Run(engine, file!, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--neon-tiger"))
                return NeonTigerSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--volt-catfish"))
                return VoltCatfishSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--toxic-seahorse"))
                return ToxicSeahorseSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--gravity-beetle"))
                return GravityBeetleSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--blast-hornet"))
                return BlastHornetSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--wind-turbine"))
                return WindTurbineSmoke.Run(engine);
            if (args.Contains("--snow-rider"))
                return SnowRiderSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys, file!);
            if (args.Contains("--blizzard-buffalo"))
                return BlizzardBuffaloSmoke.Run(engine, keys => ((ScriptedLevelEngine)engine).Input = keys);
            if (args.Contains("--ostrich-rocket"))
            {
                var host = (ScriptedLevelEngine)engine;
                return OverdriveRocketSmoke.Run(engine, keys => host.Input = keys, host.ReadStagePixels, host.ReadSpritePixels);
            }
            if (args.Contains("--idle-unreviewed"))
                return UnreviewedIdleSmoke.Run(engine);
            if (level.PrepareSubTanks)
                return SubTankSmoke.Run(engine, keys => ((ScriptedLevelEngine) engine).Input = keys);
            if (args.Contains("--player-jump-audio"))
                return CheckPlayerJumpAudio((ScriptedLevelEngine) engine, args.Contains("--jump-boots"));
            if (pauseEquipment)
                return CheckPauseEquipment((ScriptedLevelEngine) engine, capturePath, packagedEquipment);
            if (args.Contains("--buster-profile"))
                return BusterProfileSmoke.Run(engine);
            if (args.Contains("--thunder-slimer"))
                return ThunderSlimerSmoke.Run(engine);
            if (args.Contains("--flame-pillar-native-audio"))
                return FlamePillarAudioSmoke.Run(engine);
            if (args.Contains("--slidame-encounter"))
                return SlidameEncounterSmoke.Run(engine);
            if (args.Contains("--jelly-seeker-native-audio"))
                return JellySeekerAudioSmoke.Run(engine);
            if (args.Contains("--trapper-native-audio"))
                return CheckTrapperAudio(engine);
            if (args.Contains("--local-map-state"))
                return CheckLocalMapState((ScriptedLevelEngine) engine);
            if (args.Contains("--mixed-content-audio"))
                return CheckMixedContentAudio((ScriptedLevelEngine) engine);
            if (args.Contains("--penguin-native-audio"))
                return CheckPenguinNativeAudio((ScriptedLevelEngine) engine);
            if (args.Contains("--asset-precache"))
                return CheckAssetPrecache((ScriptedLevelEngine) engine);
            if (args.Contains("--ride-armor"))
                return CheckRideArmor((ScriptedLevelEngine) engine, capturePath);
            if (args.Contains("--door-outputs"))
                return DoorOutputSmoke.Run(engine, keys => ((ScriptedLevelEngine) engine).Input = keys);
            if (args.Contains("--boss-room") || args.Contains("--boss-victory") || args.Contains("--boss-room-god"))
                return CheckBossRoom((ScriptedLevelEngine) engine, capturePath, args.Contains("--boss-victory"), args.Contains("--boss-room-god"));
            if (capturePath != null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(capturePath)!);
                using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
                SharpDX.Direct3D9.Surface.ToFile(surface, capturePath, SharpDX.Direct3D9.ImageFileFormat.Png);
            }
            if (file == null)
            {
                var door = engine.Entities.OfType<XSharp.Engine.Entities.Objects.BossDoor>().Single(d => d.StartBossBattle);
                door.Open();
                var doorScene = engine.World.ForegroundLayout.GetSceneFrom(1, 29);
                if (doorScene.GetMapFrom((240, 112)).ID != engine.ResolveLevelMap("ForegroundTilemap", 0x176).ID)
                    throw new InvalidOperationException("Penguin door-open logic did not use the native map IDs.");
                door.State = XSharp.Engine.Entities.Objects.BossDoorState.OPEN;
                door.Close();
                door.State = XSharp.Engine.Entities.Objects.BossDoorState.READY;
                if (doorScene.GetMapFrom((240, 112)).ID != engine.ResolveLevelMap("ForegroundTilemap", 0x172).ID)
                    throw new InvalidOperationException("Penguin door-close logic did not restore its authored map.");
            }
            var alternatives = engine.CurrentLevelPackage.AvailableResourceStates.Where(s => s != engine.CurrentResourceState).ToArray();
            if (alternatives.Length > 0)
            {
                var alternate = alternatives[0];
                var terrain = engine.World.ForegroundLayout.GetMapByID(1);
                var originalCollision = terrain.CollisionData;
                terrain.CollisionData = originalCollision == XSharp.Engine.Collision.CollisionData.NONE
                    ? XSharp.Engine.Collision.CollisionData.SOLID : XSharp.Engine.Collision.CollisionData.NONE;
                var expectedCollision = terrain.CollisionData;
                var origin = engine.Player.Origin;
                engine.ObjectTile = alternate.ObjectTile;
                engine.BackgroundTile = alternate.BackgroundTile;
                engine.Palette = alternate.Palette;
                if (engine.CurrentResourceState != alternate || engine.Player.Origin != origin || terrain.CollisionData != expectedCollision ||
                    !ReferenceEquals(terrain, engine.World.ForegroundLayout.GetMapByID(1)))
                    throw new InvalidOperationException("Changing imported resources reset live geometry or entities.");
                terrain.CollisionData = originalCollision;
            }
            if (manager is CampaignGameManager campaignManager)
            {
                var heartOrigin = engine.Player.Origin + (0, -16);
                var initialCapacity = engine.HealthCapacity;
                engine.AddHeartTank(heartOrigin);
                for (int tick = 0; tick < 180; tick++)
                    BaseEngine.RunSingleFrame();
                if (campaignManager.Context.HeartTanks.Count != 1 || engine.HealthCapacity != initialCapacity + 2)
                    throw new InvalidOperationException("Heart collection did not update campaign progress and player capacity.");
                engine.AddSubTank(engine.Player.Origin + (3, -16));
                for (int tick = 0; tick < 120; tick++)
                    BaseEngine.RunSingleFrame();
                if (campaignManager.Context.SubTanks.Count != 1 || campaignManager.Context.SubTankEnergy.Count != 1)
                    throw new InvalidOperationException("Sub-tank collection did not update campaign inventory.");
                var repeated = engine.AddHeartTank(heartOrigin);
                for (int tick = 0; tick < 2; tick++)
                    BaseEngine.RunSingleFrame();
                if (engine.HealthCapacity != initialCapacity + 2 || campaignManager.Context.HeartTanks.Count != 1)
                    throw new InvalidOperationException("A previously collected heart was granted twice.");
                campaignManager.Context.Armor = ArmorParts.Legs;
                campaignManager.CompleteStage("previous-stage");
                int previousLives = campaignManager.Context.Lives;
                campaignManager.OnPlayerDeath(engine, engine.Player);
                if (campaignManager.Context.Lives != previousLives - 1)
                    throw new InvalidOperationException("Campaign death did not consume a contextual life.");
            }
            manager.Context.Lives = 5;
            using var saved = new MemoryStream();
            using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
                engine.Serialize(writer);
            var before = engine.Player.Origin;
            var resources = (engine.ObjectTile, engine.BackgroundTile, engine.Palette);
            manager.Context.Lives = 1;
            saved.Position = 0;
            using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
                engine.Deserialize(reader);
            if (manager.Context.Lives != 5 || engine.Player.Origin != before || resources != (engine.ObjectTile, engine.BackgroundTile, engine.Palette))
                throw new InvalidOperationException("Level/session save-state continuation changed context, position or resources.");
            if (manager is CampaignGameManager restoredCampaign &&
                (restoredCampaign.Context.HeartTanks.Count != 1 || restoredCampaign.Context.SubTanks.Count != 1 ||
                 restoredCampaign.Context.Armor != ArmorParts.Legs || !restoredCampaign.Context.CompletedStages.Contains("previous-stage")))
                throw new InvalidOperationException("Campaign inventory/progression did not survive state restoration.");
            if (level.Loaded != 2 || level.Unloaded != 1)
                throw new InvalidOperationException("Authored level lifecycle was not restored consistently.");
            for (int tick = 0; tick < 5; tick++)
                BaseEngine.RunSingleFrame();
            string report = JsonSerializer.Serialize(new
            {
                game = engine.CurrentGame.ToString(),
                level = level.Id,
                checkpoint = point,
                campaign,
                engine.FrameCounter,
                playerAlive = engine.Player.Alive,
                playerX = (double) engine.Player.Origin.X,
                playerY = (double) engine.Player.Origin.Y,
                lives = manager.Context.Lives,
                standalone = engine.ROMPath == null,
                stateRoundTrip = true,
                resourceSwitch = true,
                authoredLifecycle = true,
                authoredDoorLogic = file == null
            });
            BaseEngine.DisposeEngine();
            if (level.Unloaded != 2)
                throw new InvalidOperationException("Authored level was not unloaded on engine disposal.");
            Console.WriteLine(report);
            return 0;
        }
        catch (Exception exception) { Console.Error.WriteLine(exception); return 1; }
        finally { BaseEngine.DisposeEngine(); }
    }
    private static int CheckLocalMapState(ScriptedLevelEngine engine)
    {
        var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        var sounds = (System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", flags)!.GetValue(engine)!;
        int soundCount = sounds.Count;
        var probes = new List<(bool Background, Vector Point, int Original, int Replacement, Vector[] Aliases)>();
        foreach (bool background in new[] { false, true })
        {
            var layout = background ? (XSharp.Engine.World.Layout) engine.World.BackgroundLayout : engine.World.ForegroundLayout;
            var cells = new List<Vector>();
            XSharp.Engine.World.Map? original = null;
            for (int row = 0; row < layout.MapRowCount && cells.Count < 4; row++)
                for (int col = 0; col < layout.MapColCount && cells.Count < 4; col++)
                {
                    Vector point = (col * 16, row * 16);
                    var map = layout.GetMapFrom(point);
                    if (map == null)
                        continue;
                    original ??= map;
                    if (ReferenceEquals(original, map))
                        cells.Add(point);
                }
            if (original == null || cells.Count < 2)
                throw new InvalidOperationException("The smoke stage lacks repeated prepared maps.");
            var replacement = layout.GetMapByID(original.ID == 0 ? 1 : 0);
            if (replacement == null)
                throw new InvalidOperationException("Missing prepared replacement map.");
            layout.SetMapLocal(cells[0], replacement);
            if (!ReferenceEquals(layout.GetMapFrom(cells[0]), replacement) || cells.Skip(1).Any(p => !ReferenceEquals(layout.GetMapFrom(p), original)))
                throw new InvalidOperationException("A local map patch changed another placed cell.");
            probes.Add((background, cells[0], original.ID, replacement.ID, cells.Skip(1).ToArray()));
        }
        using var saved = new MemoryStream();
        bool authoredDoor = engine.CurrentLevelDefinition.Id == "X1/Penguin";
        if (authoredDoor)
            engine.Entities.OfType<XSharp.Engine.Entities.Objects.BossDoor>().Single(d => d.StartBossBattle).Open();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        foreach (var p in probes)
        {
            var layout = p.Background ? (XSharp.Engine.World.Layout) engine.World.BackgroundLayout : engine.World.ForegroundLayout;
            layout.SetMapLocal(p.Point, layout.GetMapByID(p.Original));
        }
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        foreach (var p in probes)
        {
            var layout = p.Background ? (XSharp.Engine.World.Layout) engine.World.BackgroundLayout : engine.World.ForegroundLayout;
            if (layout.GetMapFrom(p.Point)?.ID != p.Replacement || p.Aliases.Any(point => layout.GetMapFrom(point)?.ID != p.Original))
                throw new InvalidOperationException("Full state restoration lost or spread a placed-map patch.");
        }
        if (authoredDoor && engine.World.ForegroundLayout.GetMapFrom(new Vector(29 * 256 + 240, 256 + 112))?.ID !=
            engine.ResolveLevelMap("ForegroundTilemap", 0x176).ID)
            throw new InvalidOperationException("State restoration lost the authored open Penguin door.");
        // Strip only the new terrain envelope to exercise the existing session-v3 reader.
        byte[] bytes = saved.ToArray();
        int terrainOffset, legacyOffset;
        using (var input = new MemoryStream(bytes))
        using (var serializer = new EngineBinarySerializer(input))
        {
            serializer.ReadSnapshotHeader();
            terrainOffset = checked((int) input.Position);
            var tag = serializer.ReadString(false);
            if (tag == "xsharp-state:player-v6")
            {
                serializer.ReadValue(typeof(XSharp.Engine.Players.PlayerProfile));
                serializer.ReadValue(typeof(PlayerPhysicsProfile));
                serializer.ReadBool();
                terrainOffset = checked((int) input.Position);
                tag = serializer.ReadString(false);
            }
            if (tag == "xsharp-state:profiles-v5")
            {
                serializer.ReadValue(typeof(XSharp.Engine.Players.BusterProfile));
                serializer.ReadValue(typeof(XSharp.Engine.Players.CommonAudioProfile));
                terrainOffset = checked((int) input.Position);
                tag = serializer.ReadString(false);
            }
            if (tag != "xsharp-state:terrain-v4")
                throw new InvalidOperationException("Missing terrain state header.");
            serializer.ReadString(false);
            serializer.ReadString(false);
            legacyOffset = checked((int) input.Position);
        }
        using (var legacy = new MemoryStream(bytes[..terrainOffset].Concat(bytes[legacyOffset..]).ToArray()))
        using (var reader = new BinaryReader(legacy))
            engine.Deserialize(reader);
        foreach (var p in probes)
        {
            var layout = p.Background ? (XSharp.Engine.World.Layout) engine.World.BackgroundLayout : engine.World.ForegroundLayout;
            if (layout.GetMapFrom(p.Point)?.ID != p.Original)
                throw new InvalidOperationException("Legacy session restoration retained a later terrain mutation.");
        }
        if (sounds.Count != soundCount || !engine.LevelAssetsPrecached)
            throw new InvalidOperationException("Terrain changes grew the audio cache or unsealed precache.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            localMapState = true,
            layouts = 2,
            isolatedAliases = true,
            fullStateRoundTrip = true,
            authoredDoorState = authoredDoor,
            legacyV3Envelope = true,
            runtimeAudioCacheGrowth = false,
            soundCount
        }));
        return 0;
    }

    private static int CheckMixedContentAudio(ScriptedLevelEngine engine)
    {
        if (!engine.LevelAssetsPrecached || !engine.HasNativeSoundAssets(OriginalGame.X1) || !engine.HasNativeSoundAssets(OriginalGame.X2) || !engine.HasNativeSoundAssets(OriginalGame.X3)
            || !engine.HasNativeSoundAssets(OriginalGame.X2, "Overlay-5B"))
            throw new InvalidOperationException("Declared cross-game content lost its native audio bank during final level precache.");
        var requests = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        engine.Player.MakeInvincible();
        engine.Player.Health = engine.HealthCapacity - 3;
        engine.Player.Heal(3);
        for (int tick = 0; engine.Player.Health < engine.HealthCapacity && tick < 40; tick++)
            BaseEngine.RunSingleFrame();
        var recovery = requests.Where(r => r.Action == "Health recovery tick").ToArray();
        if (engine.Player.Health != engine.HealthCapacity || recovery.Length != 3 ||
            recovery.Any(r => r.Game != engine.CurrentGame || r.Command != 0x15 || r.ChannelIndex != 0))
            throw new InvalidOperationException("X2 health drops did not use three prepared native recovery ticks.");
        // These legacy actors are declared in OnLoaded, not placed by the stage loader.
        foreach (var type in new[] { typeof(XSharp.Engine.Entities.Enemies.GunVolt.GunVolt), typeof(XSharp.Engine.Entities.Enemies.BattonBoneG) })
        {
            var legacy = (XSharp.Engine.Entities.Enemies.Enemy) engine.Entities.Create(type, new
            {
                Origin = engine.Player.Origin + (80, -24)
            }).Target;
            legacy.Spawn();
            BaseEngine.RunSingleFrame();
            if (!legacy.Alive || legacy.CurrentAnimation == null || !engine.HasNativeSoundAssets(legacy.SoundGame))
                throw new InvalidOperationException("A declared legacy actor reached its first spawn without prepared source-game assets.");
            legacy.Kill();
            BaseEngine.RunSingleFrame();
        }
        foreach (var (type, command, width, height, bullets) in new[] {
            (typeof(XSharp.Enemies.X2.SoleSolar), 0x5E, 24, 8, 1),
            (typeof(XSharp.Enemies.X3.WalkBlaster), 0x29, 16, 8, 1),
            (typeof(XSharp.Enemies.X3.DrimoleW), 0x13, 24, 16, 1),
            (typeof(XSharp.Enemies.X1.SlideCannon), 0x33, 16, 8, 1),
            (typeof(XSharp.Enemies.X3.EarthCommander), 0x13, 32, 8, 1) })
        {
            var actor = (XSharp.Enemies.Common.ContentEnemy) engine.Entities.Create(type, new
            {
                Origin = engine.Player.Origin + (80, -16)
            }).Target;
            actor.Spawn();
            BaseEngine.RunSingleFrame();
            int previous = requests.Count(r => r.Source == type.FullName && r.Command == command);
            typeof(XSharp.Enemies.Common.ContentEnemy).GetMethod("Fire", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                .Invoke(actor, new object[] { engine.Player.Origin });
            BaseEngine.RunSingleFrame();
            var emitted = engine.Entities.OfType<XSharp.Enemies.Common.EnemyShot>().Where(shot => shot.Source?.Target == actor).ToArray();
            if (requests.Count(r => r.Source == type.FullName && r.Command == command) != previous + 1 || emitted.Length != bullets ||
                emitted.Any(shot => shot.CurrentAnimation.CurrentFrameBoundingBox.Width != width || shot.CurrentAnimation.CurrentFrameBoundingBox.Height != height))
                throw new InvalidOperationException("Primary actor sound/flight art did not match its reviewed native role.");
            actor.Kill();
            BaseEngine.RunSingleFrame();
        }
        MoleBorerAudioSmoke.Check(engine);
        AxeMaxAudioSmoke.Check(engine);
        NativeExplosionAudioSmoke.Check(engine);
        foreach (bool rainy in new[] { false, true })
        {
            int impacts = requests.Count(request => request.Action == "Weather capsule impact");
            XSharp.Enemies.X2.WeatherSeed seed = engine.Entities.Create<XSharp.Enemies.X2.WeatherSeed>(new
            {
                Origin = engine.Player.Origin + (32, -80),
                Rainy = rainy
            });
            seed.Spawn();
            for (int tick = 0; tick < 180 && requests.Count(request => request.Action == "Weather capsule impact") == impacts; tick++)
                BaseEngine.RunSingleFrame();
            if (requests.Count(request => request.Action == "Weather capsule impact") != impacts + 1)
                throw new InvalidOperationException($"Mixed-content capsule never reached its impact/hatch path: alive={seed.Alive}, spawning={seed.Spawning}, origin={seed.Origin}, velocity={seed.Velocity}, landed={seed.Landed}.");
            var childType = rainy ? typeof(XSharp.Enemies.X2.Rightod) : typeof(XSharp.Enemies.X2.Sabottein);
            if (!engine.Entities.Any(entity => entity.GetType() == childType))
                throw new InvalidOperationException("Mixed-content weather branch did not create its declared child type.");
        }
        XSharp.Enemies.X3.WallCancer crab = engine.Entities.Create<XSharp.Enemies.X3.WallCancer>(new
        {
            Origin = engine.Player.Origin + (80, -8)
        });
        crab.Spawn();
        for (int tick = 0; tick < 2; tick++)
            BaseEngine.RunSingleFrame();
        typeof(XSharp.Enemies.Common.ContentEnemy).GetMethod("Fire", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .Invoke(crab, new object[] { engine.Player.Origin });
        for (int tick = 0; tick < 2; tick++)
            BaseEngine.RunSingleFrame();
        if (requests.Count(request => request.Action == "Weather capsule impact") != 2 ||
            !requests.Any(request => request.Game == OriginalGame.X3 && request.Command == 0x47))
            throw new InvalidOperationException("Mixed-game content failed to request its original impact/volley cues.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        if (!engine.HasNativeSoundAssets(OriginalGame.X2, "Overlay-5B") ||
            !engine.PlayNativeSound(OriginalGame.X2, 0x7C, "mixed overlay restore", "LevelSmoke", "Overlay-5B"))
            throw new InvalidOperationException("Restoring a state discarded a declared non-Common audio bank.");
        if (!engine.HasNativeSoundAssets(OriginalGame.X2, "Overlay-5A") ||
            !engine.PlayNativeSound(OriginalGame.X2, 0x75, "mixed alias restore", "LevelSmoke", "Overlay-5A"))
            throw new InvalidOperationException("Restoring a state lost a prepared alias to its canonical native bank.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            mixedContentAudio = true,
            stageGame = engine.CurrentGame.ToString(),
            weatherBranches = 2,
            wallCancerVolley = true,
            declaredLegacyActors = 2,
            reviewedPrimaryAttacks = 6,
            immediateExplosionGames = 3,
            pendingX2ExplosionStateRoundTrip = true,
            overlayStateRoundTrip = true,
            nativeContextAliasStateRoundTrip = true,
            moleBorerWalkingStateRoundTrip = true,
            engine.LevelAssetsPrecached
        }));
        return 0;
    }

    private static int CheckPenguinNativeAudio(ScriptedLevelEngine engine)
    {
        var requests = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        if (!engine.PlayBusterShot(XSharp.Engine.Content.PlayerWeaponKind.SemiCharged, "Penguin audio smoke") ||
            requests.Count != 1 || requests[0].Game != XSharp.Engine.Content.OriginalGame.X1 ||
            requests[0].Command != 4 || !engine.GetSoundChannelByIndex(1).Playing)
            throw new InvalidOperationException("Missing native X1 semi-charged shot in the demo package.");
        requests.Clear();
        var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        var sounds = (System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", flags)!.GetValue(engine)!;
        int soundCount = sounds.Count;
        engine.Player.MakeInvincible();
        XSharp.Engine.Entities.Enemies.Snowball.Snowball snow = engine.Entities.Create<XSharp.Engine.Entities.Enemies.Snowball.Snowball>(new
        {
            Origin = engine.Player.Origin + (64, -40)
        });
        snow.Spawn();
        BaseEngine.RunSingleFrame();
        int expectedPieces = snow.OriginalControl.DebrisCount;
        snow.Break();
        snow.Break();
        if (requests.Count(r => r.Action == "Snowball breakup" && r.Command == 0x57 && r.Game == OriginalGame.X1) != 1 ||
            expectedPieces != 6 ||
            engine.Entities.OfType<XSharp.Engine.Entities.Enemies.Snowball.SnowballDebrisEffect>().Count() != expectedPieces ||
            !new[] { 4, 6, 7 }.Any(i => engine.GetSoundChannelByIndex(i).Stream.Source?.Names.Contains("Native/X1/Common/57") == true))
            throw new InvalidOperationException("Small snowball breakup did not prepare its six debris actors and native sound exactly once.");
        BaseEngine.RunSingleFrame();
        var boss = (XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguin) engine.Boss;
        boss.Origin = engine.Player.Origin + (96, -32);
        boss.Spawn();
        for (int i = 0; i < 2; i++)
            BaseEngine.RunSingleFrame();
        boss.Health = 32;
        boss.State = XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguinState.IDLE;
        XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.PenguinIce ice = engine.Entities.Create<XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.PenguinIce>(new
        {
            Shooter = boss
        });
        XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.PenguinSculpture sculpture = engine.Entities.Create<XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.PenguinSculpture>(new
        {
            Shooter = boss,
            Origin = boss.Origin + (32, 0)
        });
        ice.Spawn();
        sculpture.Spawn();
        BaseEngine.RunSingleFrame();
        ice.Explode();
        ice.Explode();
        sculpture.Explode();
        sculpture.Explode();
        XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.PenguinFrozenBlock block = engine.Entities.Create<XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.PenguinFrozenBlock>(new
        {
            Attacker = boss
        });
        block.Spawn();
        BaseEngine.RunSingleFrame();
        block.Explode();
        block.Explode();
        foreach (var (action, command) in new[] { ("Penguin ice projectile break", 0x78), ("Penguin ice sculpture break", 0x4C), ("Penguin frozen block break", 0x4C) })
            if (requests.Count(r => r.Action == action && r.Command == command) != 1)
                throw new InvalidOperationException($"{action} did not queue exactly once.");
        boss.State = XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguinState.SLIDING;
        for (int i = 0; i < 50; i++)
            BaseEngine.RunSingleFrame();
        if (requests.Any(r => r.Action == "Chill Penguin slide"))
            throw new InvalidOperationException("Slide cue preceded the end of the wind-up.");
        BaseEngine.RunSingleFrame();
        if (requests.Count(r => r.Action == "Chill Penguin slide" && r.Command == 0x49) != 1)
            throw new InvalidOperationException("Penguin slide did not emit its own cue once at launch.");
        var mistProperty = boss.GetType().GetProperty("Mist", flags)!;
        object mist = mistProperty.GetValue(boss)!;
        var playMist = mist.GetType().GetMethod("Play")!;
        var stopMist = mist.GetType().GetMethod("Stop")!;
        playMist.Invoke(mist, null);
        playMist.Invoke(mist, null);
        var storm = requests.Single(r => r.Action == "Chill Penguin snowstorm");
        var stormChannel = engine.GetSoundChannelByIndex(5);
        if (storm.Command != 0x73 || storm.ChannelIndex != 5 || !stormChannel.Playing || stormChannel.Stream.LoopPoint >= 0)
            throw new InvalidOperationException("Penguin snowstorm must request one finite clip per activation.");
        // Serialization can take longer than a finite clip under load.
        // Join only the output worker so the saved stream stays active.
        stormChannel.StopPlayer();
        using (var stormState = new MemoryStream())
        {
            using (var writer = new BinaryWriter(stormState, System.Text.Encoding.UTF8, true))
                engine.Serialize(writer);
            stormState.Position = 0;
            using (var reader = new BinaryReader(stormState, System.Text.Encoding.UTF8, true))
                engine.Deserialize(reader);
        }
        boss = (XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguin) engine.Boss;
        mist = mistProperty.GetValue(boss)!;
        if (!stormChannel.Playing || !stormChannel.OutputPending || !stormChannel.Stream.Source.Names.Contains("Native/X1/Common/73"))
            throw new InvalidOperationException("Restoring an active snowstorm lost its native source.");
        stopMist.Invoke(mist, null);
        stopMist.Invoke(mist, null);
        if (!stormChannel.Playing || stormChannel.Stream.LoopPoint >= 0)
            throw new InvalidOperationException("Ending the snowstorm must let the finite native tail drain.");
        playMist.Invoke(mist, null);
        stopMist.Invoke(mist, null);
        if (requests.Count(r => r.Action == "Chill Penguin snowstorm") != 2)
            throw new InvalidOperationException("Reactivating snowstorm must queue one new cue.");
        boss.Velocity = Vector.NULL_VECTOR;
        boss.State = XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguinState.BLOWING;
        for (int i = 0; i <= XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguin.PENGUIN_SHOT_START_FRAME; i++)
            BaseEngine.RunSingleFrame();
        var breath = requests.Single(r => r.Action == "Chill Penguin freezing breath");
        var channel = engine.GetSoundChannelByIndex(5);
        if (breath.Command != 0x72 || breath.ChannelIndex != 5 || !channel.Playing || channel.Stream.LoopPoint >= 0)
            throw new InvalidOperationException("Native Penguin breath must use a finite prepared clip on its sustained channel.");
        channel.StopPlayer();
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        boss = (XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguin) engine.Boss;
        if (!channel.Playing || !channel.OutputPending || !channel.Stream.Source.Names.Contains("Native/X1/Common/72"))
            throw new InvalidOperationException("Save-state restoration lost the native breath.");
        boss.Die();
        if (channel.Playing || sounds.Count != soundCount)
            throw new InvalidOperationException("Boss death failed to stop its restored breath or gameplay grew the audio cache.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            penguinNativeAudio = true,
            destructionTypes = 3,
            snowballBreakup = true,
            slide = true,
            finiteSnowstorm = true,
            snowstormStateRoundTrip = true,
            finiteBreath = true,
            sustainedChannel = 5,
            activeBreathStateRoundTrip = true,
            stoppedOnDeath = true,
            soundCount
        }));
        return 0;
    }

    private static int CheckAssetPrecache(ScriptedLevelEngine engine)
    {
        var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        var sounds = (System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", flags)!.GetValue(engine)!;
        var actions = (Dictionary<string, XSharp.Engine.Graphics.PrecacheAction>) typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        int soundCount = sounds.Count;
        int actionCount = actions.Count;
        var originalActionTypes = actions.Keys.ToHashSet();
        if (!engine.LevelAssetsPrecached || !engine.HasNativeSoundAssets(engine.CurrentGame))
            throw new InvalidOperationException("The level became playable before preparing native audio.");
        // Test the very first shot, then charge/release and the shared explosion/native command.
        engine.Player.MakeInvincible();
        engine.Input = XSharp.Engine.Keys.SHOT;
        var firstShotTime = System.Diagnostics.Stopwatch.StartNew();
        for (int tick = 0; tick < 2; tick++)
            BaseEngine.RunSingleFrame();
        firstShotTime.Stop();
        if (!engine.Entities.OfType<XSharp.Engine.Entities.Weapons.BusterLemon>().Any(shot => shot.Alive))
            throw new InvalidOperationException($"First buster input did not create a projectile: locked={engine.Player.InputLocked}, state={engine.Player.CurrentStateID}.");
        for (int tick = 2; tick < 180; tick++)
            BaseEngine.RunSingleFrame();
        engine.Input = XSharp.Engine.Keys.NONE;
        bool chargedShot = false;
        for (int tick = 0; tick < 8; tick++)
        {
            BaseEngine.RunSingleFrame();
            chargedShot |= engine.Entities.OfType<BusterWeapon>().Any(shot =>
                shot.Alive && shot.BusterKind is PlayerWeaponKind.SemiCharged or PlayerWeaponKind.Charged);
        }
        if (!chargedShot)
            throw new InvalidOperationException("Charged shot was not exercised.");
        engine.SpawnExplosion(engine.Player.Origin + (24, 0));
        engine.PlayNativeSound(engine.CurrentGame, 0x23, "precache smoke", "LevelSmoke");
        for (int tick = 0; tick < 60; tick++)
            BaseEngine.RunSingleFrame();
        CheckWeaponImpactAudio(engine);
        CheckEnemyDropPrecache(engine);
        if (sounds.Count != soundCount)
            throw new InvalidOperationException("Gameplay added an audio asset after level precache.");
        if (actions.Count != actionCount)
            throw new InvalidOperationException("Gameplay discovered an entity dependency after level precache: " + string.Join(", ", actions.Keys.Except(originalActionTypes)));
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        engine.Input = XSharp.Engine.Keys.SHOT;
        BaseEngine.RunSingleFrame();
        engine.Input = XSharp.Engine.Keys.NONE;
        for (int tick = 0; tick < 5; tick++)
            BaseEngine.RunSingleFrame();
        if (!engine.LevelAssetsPrecached || !engine.PlayNativeSound(engine.CurrentGame, 0x23, "restored smoke", "LevelSmoke"))
            throw new InvalidOperationException("Restoring a state did not rebuild prepared native bank aliases.");
        CheckEnemyDropPrecache(engine);
        if (sounds.Count != soundCount || actions.Count != actionCount)
            throw new InvalidOperationException("Enemy drops after state restoration grew the asset cache.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            assetPrecache = true,
            soundCount,
            actionCount,
            firstShot = true,
            firstShotMs = firstShotTime.Elapsed.TotalMilliseconds,
            chargeRelease = true,
            explosion = true,
            weaponImpactVariants = 3,
            enemyDropTypes = 5,
            enemyDropsAfterState = true,
            stateRoundTrip = true,
            engine.FrameCounter
        }));
        return 0;
    }

    private static void CheckWeaponImpactAudio(ScriptedLevelEngine engine)
    {
        var requests = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        try
        {
            foreach (var type in new[] { typeof(XSharp.Engine.Entities.Weapons.BusterLemon),
                typeof(XSharp.Engine.Entities.Weapons.BusterSemiCharged), typeof(XSharp.Engine.Entities.Weapons.BusterCharged) })
            {
                XSharp.Engine.Entities.Enemies.SnowShooter.SnowShooter enemy = engine.Entities.Create<XSharp.Engine.Entities.Enemies.SnowShooter.SnowShooter>(new
                {
                    Origin = engine.Player.Origin + (64, -32)
                });
                var weapon = (XSharp.Engine.Entities.Weapons.Weapon) engine.Entities.Create(type, new
                {
                    Shooter = engine.Player,
                    Origin = engine.Player.Origin + (-64, -64),
                    CheckTouchingEntities = false
                }).Target;
                enemy.Spawn();
                weapon.Spawn();
                BaseEngine.RunSingleFrame();
                enemy.Health = 10;
                enemy.Invincible = false;
                int previous = requests.Count(r => r.Source == enemy.GetType().FullName && r.Action == "Nonlethal weapon damage");
                var damage = weapon.Damage;
                if (weapon is BusterWeapon { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1 } buster)
                    damage = XSharp.Engine.Players.X1EnemyDamageData.Common[buster.NativeWeaponIndex];
                weapon.Hit(enemy);
                if (enemy.Health != 10 - damage ||
                    requests.Count(r => r.Source == enemy.GetType().FullName && r.Action == "Nonlethal weapon damage") != previous + 1)
                    throw new InvalidOperationException($"{type.Name} did not produce one native impact for one accepted hit. HP {enemy.Health}, damage {damage}.");
                bool transitioned = weapon switch
                {
                    XSharp.Engine.Entities.Weapons.BusterLemon lemon => lemon.State == XSharp.Engine.Entities.Weapons.LemonState.EXPLODING,
                    XSharp.Engine.Entities.Weapons.BusterSemiCharged semi => semi.Hitting,
                    XSharp.Engine.Entities.Weapons.BusterCharged charged => charged.Hitting,
                    _ => false
                };
                if (!transitioned)
                    throw new InvalidOperationException($"{type.Name} lost its impact animation.");
                weapon.Kill();
                enemy.Kill();
                BaseEngine.RunSingleFrame();
            }
        }
        finally { engine.NativeSoundRequested -= requests.Add; }
    }

    private static void CheckEnemyDropPrecache(ScriptedLevelEngine engine)
    {
        // Force each branch through production Enemy.OnBroke, keeping the runtime loading guard active.
        // Starting with SmallAmmoRecover reproduces the reported crash without depending on random play.
        var types = new[] { typeof(XSharp.Engine.Entities.Items.SmallAmmoRecover), typeof(XSharp.Engine.Entities.Items.BigAmmoRecover),
            typeof(XSharp.Engine.Entities.Items.SmallHealthRecover), typeof(XSharp.Engine.Entities.Items.BigHealthRecover), typeof(XSharp.Engine.Entities.Items.LifeUp) };
        foreach (var type in types)
        {
            // Exercise generic drop odds. SnowShooter uses its native drop table.
            SpinWheelSmoke.Target enemy = engine.Entities.Create<SpinWheelSmoke.Target>(new
            {
                Origin = engine.Player.Origin + (64, -32)
            });
            enemy.Spawn();
            for (int tick = 0; tick < 2; tick++)
                BaseEngine.RunSingleFrame();
            if (!enemy.Alive)
                throw new InvalidOperationException("Drop test enemy did not spawn.");
            enemy.SmallAmmoDropOdd = type == typeof(XSharp.Engine.Entities.Items.SmallAmmoRecover) ? 1UL : 0UL;
            enemy.BigAmmoDropOdd = type == typeof(XSharp.Engine.Entities.Items.BigAmmoRecover) ? 1UL : 0UL;
            enemy.SmallHealthDropOdd = type == typeof(XSharp.Engine.Entities.Items.SmallHealthRecover) ? 1UL : 0UL;
            enemy.BigHealthDropOdd = type == typeof(XSharp.Engine.Entities.Items.BigHealthRecover) ? 1UL : 0UL;
            enemy.LifeUpDropOdd = type == typeof(XSharp.Engine.Entities.Items.LifeUp) ? 1UL : 0UL;
            enemy.NothingDropOdd = 0;
            var previous = engine.Entities.ToHashSet();
            engine.RNG.UpdateSeed(1);
            enemy.Break();
            for (int tick = 0; tick < 2; tick++)
                BaseEngine.RunSingleFrame();
            var drop = engine.Entities.OfType<XSharp.Engine.Entities.Items.Item>()
                .SingleOrDefault(item => item.GetType() == type && !previous.Contains(item) && item.Alive);
            if (drop?.CurrentAnimation == null)
                throw new InvalidOperationException($"Enemy did not produce an initialized {type.Name} drop.");
            drop.Kill();
            for (int tick = 0; tick < 2; tick++)
                BaseEngine.RunSingleFrame();
        }
    }

    private static int CheckRideArmor(ScriptedLevelEngine engine, string? capturePath)
    {
        void Tick(int count)
        {
            for (int i = 0; i < count; i++)
                BaseEngine.RunSingleFrame();
        }
        void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
        engine.Player.MakeInvincible();
        XSharp.Objects.X1.RideArmor armor = engine.Entities.Create<XSharp.Objects.X1.RideArmor>(new
        {
            Origin = engine.Player.Origin + (0, -19)
        });
        armor.Spawn();
        Tick(60);
        Require(armor.Alive && armor.Landed, $"Neutral armor did not settle: {armor.Origin}, {armor.Control.State}, {armor.Velocity}");
        engine.Player.Origin = armor.Origin + (16, -12);
        engine.Player.Velocity = (0, 1);
        Tick(20);
        Require(engine.Player.MountedVehicle == armor && armor.Rider == engine.Player && !engine.Player.Visible,
            $"Automatic mount failed: X={engine.Player.Origin}, armor={armor.Origin}, state={armor.Control.State}");
        Tick(80);
        Require(armor.Control.State == XSharp.Objects.X1.RideArmorState.Idle, "Mount animation never reached idle.");
        void CheckRiderDrawOrder()
        {
            var rider = engine.Entities.OfType<XSharp.Engine.Entities.Sprite>().Single(s => s.Alive && s.GetType().Name == "RideArmorRider");
            Require(rider.Layer == armor.Layer && rider.Priority < armor.Priority, "Ride Armor no longer occludes its rider's elbows and punch windup.");
        }
        CheckRiderDrawOrder();
        // The recovery items sit at boot height, below the hidden player's hitbox.
        var ammo = engine.DropSmallAmmoRecover(armor.Origin + (5, 33), 240);
        var health = engine.DropBigHealthRecover(armor.Origin + (12, 33), 240);
        health.UseX1RecoveryMotion = true;
        Tick(5);
        Require(ammo.Collected && health.Collected && !engine.Player.CheckTouchingEntities,
            "Mounted pickup missed the armor's feet or restored combat contacts.");
        engine.Input = XSharp.Engine.Keys.RIGHT;
        Tick(12);
        Require(armor.Control.VelocityX == 0x178, "Mounted walk ignored the rider's raw input.");
        engine.Input = XSharp.Engine.Keys.NONE;
        Tick(3);
        engine.Input = XSharp.Engine.Keys.SHOT;
        Tick(1);
        engine.Input = XSharp.Engine.Keys.NONE;
        bool punch = false;
        for (int i = 0; i < 50; i++)
        {
            Tick(1);
            punch |= armor.Control.PunchActive;
        }
        Require(punch, "Mounted punch never opened its native hit window.");
        engine.Input = XSharp.Engine.Keys.RIGHT | XSharp.Engine.Keys.DASH;
        Tick(5);
        Require(armor.Control.VelocityX == 0x400, "Mounted dash did not reach 4 pixels per update.");
        var beforeJump = armor.Origin;
        engine.Input |= XSharp.Engine.Keys.JUMP;
        Tick(5);
        Require(armor.Origin.Y < beforeJump.Y && armor.Control.VelocityX == 0x400, "Dash jump lost its impulse or dash speed.");
        engine.Input = XSharp.Engine.Keys.NONE;
        Tick(90);
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        var position = armor.Origin;
        var state = armor.Control.State;
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        armor = (XSharp.Objects.X1.RideArmor) engine.Player.MountedVehicle;
        Require(armor != null && armor.Origin == position && armor.Control.State == state && armor.Rider == engine.Player,
            "Mounted save-state did not restore the reciprocal rider/vehicle references.");
        CheckRiderDrawOrder();
        Tick(3);
        if (capturePath != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capturePath)!);
            using var surface = engine.Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capturePath, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        engine.Input = XSharp.Engine.Keys.UP | XSharp.Engine.Keys.JUMP;
        Tick(2);
        Require(engine.Player.MountedVehicle == null && engine.Player.Visible && !engine.Player.InputLocked && engine.Player.Velocity.Y < 0,
            "Up + fresh jump did not restore the visible, controllable player with an upward ejection.");
        engine.Input = XSharp.Engine.Keys.JUMP;
        Tick(2);
        Require(engine.Player.Velocity.Y < 0, "Holding jump lost the vehicle ejection impulse.");
        engine.Input = XSharp.Engine.Keys.NONE;
        Tick(1);
        Require(engine.Player.Velocity.Y >= 0, "Releasing jump did not cut the ejection's ascent.");
        Tick(87);
        Require(armor.TryMount(engine.Player), "Explicit remount failed after ejection.");
        Tick(80);
        int playerHealth = engine.Player.Health.Floor();
        engine.Player.Hurt(armor, 16);
        Tick(1);
        Require(armor.Control.Overheating && engine.Player.Health.Floor() == playerHealth, "Armor damage was not isolated from rider health.");
        Tick(540);
        Require(engine.Player.MountedVehicle == null && engine.Player.Visible && !engine.Player.InputLocked && !armor.Alive,
            "Overheat destruction left a hidden or locked rider.");
        engine.Player.MakeInvincible();
        XSharp.Enemies.X1.ArmorSoldier soldier = engine.Entities.Create<XSharp.Enemies.X1.ArmorSoldier>(new
        {
            Origin = engine.Player.Origin + (72, -4)
        });
        soldier.Spawn();
        Tick(1);
        Require(!soldier.Armored && soldier.Health == 3, "Foot soldier did not start with native health.");
        int boardTicks = 0;
        while (!soldier.Armored && boardTicks++ < 200)
            Tick(1);
        Require(soldier.Armored && soldier.Health == 16, $"Soldier did not board: state={soldier.NativeState}, origin={soldier.Origin}, v={soldier.Velocity}, landed={soldier.Landed}");
        engine.Player.Hurt(soldier, 16);
        Tick(31);
        Require(!soldier.Alive && !engine.Entities.OfType<XSharp.Enemies.X1.ArmorSoldierPilot>().Any(p => p.Alive),
            "Destroyed occupied armor released an incorrect extra pilot.");
        XSharp.Enemies.X1.ArmorSoldier gunner = engine.Entities.Create<XSharp.Enemies.X1.ArmorSoldier>(new
        {
            Origin = engine.Player.Origin + (-64, -4)
        });
        gunner.Spawn();
        Tick(5);
        var stolen = engine.Entities.OfType<XSharp.Objects.X1.RideArmor>().Single(a => a.Alive);
        Require(stolen.TryMount(engine.Player), "X could not steal the waiting soldier's vehicle.");
        Tick(1);
        Require(gunner.NativeState == 0x14 && !gunner.Armored, "Stolen vehicle did not switch soldier to native gunner control.");
        Tick(80);
        stolen.Origin = (stolen.Origin.X, engine.Camera.LeftTop.Y + 264);
        Tick(1);
        Require(engine.Player.MountedVehicle == null && engine.Player.Visible && !engine.Player.InputLocked,
            "Ride Armor crossing the bottom camera boundary stranded its rider.");
        // Exercise the actual death scheduler and the imported stage's static map rewrite.
        var iglooOrigin = new Vector(4816, 880);
        XSharp.Engine.Entities.Enemies.Igloo igloo = engine.Entities.Create<XSharp.Engine.Entities.Enemies.Igloo>(new
        {
            Origin = iglooOrigin
        });
        igloo.Spawn();
        Tick(1);
        XSharp.Objects.X1.RideArmor fist = engine.Entities.Create<XSharp.Objects.X1.RideArmor>(new
        {
            Origin = engine.Player.Origin
        });
        fist.Spawn();
        Tick(1);
        foreach (int expected in new[] { 11, 6, 1, 0 })
        {
            fist.Hurt(igloo, 5);
            Require(igloo.Health == expected, "Igloo did not accept consecutive native weapon-19 hits.");
        }
        Require(igloo.Alive && !igloo.MarkedToRemove, "Igloo rewrote the map on the lethal hit instead of its next update.");
        Tick(1);
        Require(!igloo.Alive || igloo.MarkedToRemove, "Igloo death was not processed on the next update.");
        var layout = engine.World.ForegroundLayout;
        for (int row = 0; row < 4; row++)
            for (int col = 0; col < 6; col++)
            {
                int map = row == 3 ? 0x29A + col : 0;
                Require(layout.GetMapFrom(iglooOrigin + (-48 + 16 * col, -32 + 16 * row)) == layout.GetMapByID(map),
                    $"Broken igloo map patch differs at row {row}, column {col}.");
            }
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            rideArmor = true,
            nativeMount = true,
            walk = true,
            punch = true,
            dashJump = true,
            stateRoundTrip = true,
            ejection = true,
            overheat = true,
            npcBoarding = true,
            npcDestruction = true,
            stolenArmorGunner = true,
            abyssDetach = true,
            iglooRepeatedDamage = true,
            iglooMapPatch = true,
            standalone = engine.ROMPath == null
        }));
        return 0;
    }
    private static int CheckBossRoom(ScriptedLevelEngine engine, string? capturePath, bool defeatBoss, bool testGodMode = false)
    {
        if (testGodMode) { engine.Console.Enqueue("sv_cheats 1; sv_god 1"); engine.Console.Flush(); }
        var boss = engine.Boss as XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguin
            ?? throw new InvalidOperationException("The imported Penguin boss event was not registered.");
        var door = engine.Entities.OfType<XSharp.Engine.Entities.Objects.BossDoor>().Single(d => d.StartBossBattle);
        var doorSounds = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        var fillSounds = new List<(int Tick, int Health)>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Source == typeof(XSharp.Engine.Entities.Objects.BossDoor).FullName)
                doorSounds.Add(request);
            if (request.Source == boss.GetType().FullName && request.Action == "Boss health fill tick")
            {
                if (request.Game != XSharp.Engine.Content.OriginalGame.X1 || request.Command != 0x0C || request.ChannelIndex != 0)
                    throw new InvalidOperationException("Boss health fill did not use its native X1 command and fill channel.");
                fillSounds.Add((boss.HealthFillingFrameCounter, boss.Health.Floor()));
            }
        };
        bool opened = false, crossed = false, closing = false, closed = false;
        door.OpeningEvent += _ => opened = true;
        door.PlayerCrossingEvent += _ => crossed = true;
        door.ClosingEvent += _ => closing = true;
        door.ClosedEvent += _ => closed = true;
        if (boss.Alive)
            throw new InvalidOperationException("Boss spawned before room entry.");
        engine.Input = XSharp.Engine.Keys.RIGHT;
        int entryFrames = 0;
        while (!engine.BossBattle && entryFrames++ < 420)
            BaseEngine.RunSingleFrame();
        engine.Input = XSharp.Engine.Keys.NONE;
        if (!engine.BossBattle || !opened || !crossed || !closing)
            throw new InvalidOperationException($"Room entry failed: opened={opened}, crossed={crossed}, closing={closing}, closed={closed}, battle={engine.BossBattle}, player={engine.Player.Origin}, door={door.State}.");
        if (!doorSounds.TakeLast(2).Select(r => r.Command).SequenceEqual(new byte[] { 0x40, 0x41 }) ||
            doorSounds.Any(r => r.Game != XSharp.Engine.Content.OriginalGame.X1))
            throw new InvalidOperationException("The imported Penguin door did not use its native opening/closing commands.");
        var introSound = engine.GetSoundChannelByIndex(3).Stream.Source;
        string? introTrack = introSound?.RelativePath;
        if (introSound?.Names.Contains("Boss Intro") != true || boss.Alive || !engine.Player.InputLocked)
            throw new InvalidOperationException("Room close did not schedule the normal introduction before boss spawn.");
        int introductionFrames = 0;
        while ((engine.Player.InputLocked || !boss.Alive || boss.Health < boss.MaxHealth) && introductionFrames++ < 900)
            BaseEngine.RunSingleFrame();
        var battleSound = engine.GetSoundChannelByIndex(3).Stream.Source;
        if (!fillSounds.Select(c => c.Tick).SequenceEqual(Enumerable.Range(0, 32).Select(n => n * 2)) ||
            !fillSounds.Select(c => c.Health).SequenceEqual(Enumerable.Range(0, 32)))
            throw new InvalidOperationException("Boss fill did not request exactly 32 native ticks before alternate HP increments.");
        string? battleTrack = battleSound?.RelativePath;
        if (!closed || !boss.Alive || !boss.Visible || boss.Health != boss.MaxHealth || boss.HealthFilling ||
            engine.Player.InputLocked || battleSound?.Names.Contains("Boss Battle") != true)
            throw new InvalidOperationException($"Boss introduction stalled: closed={closed}, alive={boss.Alive}, health={boss.Health}, state={boss.State}, locked={engine.Player.InputLocked}, music={battleTrack}.");
        if (testGodMode)
        {
            var player = engine.Player;
            if (!player.GodMode || !engine.Console.Variables["sv_god"].Bool || player.NoClip)
                throw new InvalidOperationException("Boss room entry desynchronized god mode.");
            player.Invincible = false;
            var health = player.Health;
            player.Hurt(player, 1);
            if (player.Health != health || player.TakingDamage)
                throw new InvalidOperationException("Damage bypassed god mode after boss room entry.");
            engine.Console.Enqueue("god"); engine.Console.Flush();
            player.Hurt(player, 1);
            if (player.Health >= health)
                throw new InvalidOperationException("Disabling god mode left permanent player invincibility.");
            engine.Console.Enqueue("god"); engine.Console.Flush();
        }
        int attackFrames = 0;
        while (!engine.Entities.OfType<XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.PenguinIce>().Any(ice => ice.Alive) && attackFrames++ < 120)
            BaseEngine.RunSingleFrame();
        bool firstProjectile = engine.Entities.OfType<XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.PenguinIce>().Any(ice => ice.Alive);
        if (!firstProjectile)
            throw new InvalidOperationException("Penguin never performed its first attack after the health fill.");
        if (defeatBoss)
        {
            var previousPlayer = engine.Player;
            int lives = previousPlayer.Lives;
            ushort checkpoint = engine.CurrentCheckpoint.Point;
            string stageId = engine.CurrentLevelDefinition.Id;
            bool victoryMusic = false, teleported = false;
            // Apply lethal damage through the production damage/defeat path;
            // the explosion, victory delay, pose, teleport and fade run normally.
            typeof(XSharp.Engine.Entities.Player).GetProperty(nameof(previousPlayer.Shooting))!.SetValue(previousPlayer, true);
            previousPlayer.Velocity = (3, 0);
            previousPlayer.Hurt(boss, boss.Health);
            if (previousPlayer.Shooting || !previousPlayer.Standing || previousPlayer.Velocity != Vector.NULL_VECTOR)
                throw new InvalidOperationException("Lethal hit left X firing or moving during the defeat freeze.");
            if (boss.Health != 0)
                throw new InvalidOperationException("Controlled lethal hit was not accepted.");
            int victoryFrames = 0;
            while (victoryFrames++ < 1800)
            {
                victoryMusic |= engine.GetSoundChannelByIndex(3).Stream.Source?.Names.Contains("Boss Defeated") == true;
                teleported |= previousPlayer.Teleporting;
                BaseEngine.RunSingleFrame();
                if (!ReferenceEquals(previousPlayer, engine.Player) && engine.Player.Alive && engine.Player.Standing && !engine.Player.InputLocked)
                    break;
            }
            ushort expectedCheckpoint = engine.GameManager is DemoGameManager or LevelTestGameManager ? (ushort) 0 : checkpoint;
            if (engine.CurrentLevelDefinition.Id != stageId)
                throw new InvalidOperationException($"Victory changed the current level from {stageId} to {engine.CurrentLevelDefinition.Id}.");
            if (victoryFrames >= 1800 || !victoryMusic || !teleported || engine.CurrentCheckpoint.Point != expectedCheckpoint ||
                engine.Player.Lives != lives || engine.BossBattle || engine.BossIntroducing || engine.Boss.Alive ||
                ReferenceEquals(boss, engine.Boss) || engine.Player.Origin.X != engine.CurrentCheckpoint.CharacterPos.X)
                throw new InvalidOperationException($"Victory restart failed: frames={victoryFrames}, checkpoint={engine.CurrentCheckpoint.Point}, expected={expectedCheckpoint}, victory={victoryMusic}, teleport={teleported}, lives={engine.Player.Lives}, battle={engine.BossBattle}, introducing={engine.BossIntroducing}.");
            if (engine.GameManager is CampaignGameManager campaign && !campaign.Context.CompletedStages.Contains(stageId))
                throw new InvalidOperationException("Campaign stage completion was lost during the post-victory reload.");
            Console.WriteLine(JsonSerializer.Serialize(new
            {
                victoryFrames,
                victoryMusic,
                teleported,
                checkpoint = engine.CurrentCheckpoint.Point,
                lives = engine.Player.Lives,
                playerX = (double) engine.Player.Origin.X,
                playerY = (double) engine.Player.Origin.Y,
                cameraX = (double) engine.Camera.LeftTop.X,
                cameraY = (double) engine.Camera.LeftTop.Y,
                engine.BossBattle,
                engine.BossIntroducing,
                manager = engine.GameManager.GetType().Name
            }));
        }
        if (capturePath != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capturePath)!);
            using var surface = engine.Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capturePath, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        if (!defeatBoss)
            Console.WriteLine(JsonSerializer.Serialize(new
            {
                standalone = engine.ROMPath == null,
                persistentGodMode = testGodMode && engine.Player.GodMode && engine.Console.Variables["sv_god"].Bool,
                entryFrames,
                introductionFrames,
                attackFrames,
                firstProjectile,
                opened,
                crossed,
                closing,
                closed,
                bossAlive = boss.Alive,
                bossVisible = boss.Visible,
                bossHealth = (double) boss.Health,
                playerInputLocked = engine.Player.InputLocked,
                introTrack,
                battleTrack
            }));
        return 0;
    }

    private static int CheckTrapperAudio(BaseEngine engine)
    {
        var requests = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Action == "Trapper alarm")
                requests.Add(request);
        };
        XSharp.Enemies.X3.Trapper trapper = engine.Entities.Create<XSharp.Enemies.X3.Trapper>();
        trapper.Origin = engine.Player.Origin - (0, 48);
        trapper.Spawn();
        for (int i = 0; i < 10; i++)
            BaseEngine.RunSingleFrame();
        if (!trapper.AlarmTriggered || requests.Count != 1 ||
            requests[0].Game != OriginalGame.X3 || requests[0].Command != 0x2E ||
            !new[] { 4, 6, 7 }.Any(index => engine.GetSoundChannelByIndex(index).Stream.Source?.Names
                .Contains("Native/X3/Common/2E") == true))
            throw new InvalidOperationException("Trapper did not play its precached X3 alarm on an enemy channel.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            trapper.AlarmTriggered,
            stage = engine.CurrentGame.ToString(),
            source = "X3",
            command = "2E",
            requests = requests.Count
        }));
        return 0;
    }

    private static int CheckPlayerJumpAudio(ScriptedLevelEngine engine, bool boots)
    {
        var game = engine.PlayerProfile.SourceGame;
        if (boots)
            engine.EquipArmor(ArmorParts.Legs, new(game ?? OriginalGame.X1));
        if (!engine.Player.Landed || engine.Player.InputLocked)
            throw new InvalidOperationException("Jump audio requires an active grounded player.");
        var requests = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Action == "Player ground jump")
                requests.Add(request);
        };
        engine.Input = XSharp.Engine.Keys.JUMP;
        for (int i = 0; i < 8; i++)
            BaseEngine.RunSingleFrame();
        if (engine.Player.Velocity.Y >= 0)
            throw new InvalidOperationException("Jump input failed to move the player up.");
        byte command = game == OriginalGame.X1 ? (byte) 0x06 : (byte) 0x08;
        string alias = game is { } sourceGame ? $"Native/{sourceGame}/Common/{command:X2}" : "X Jump";
        if (!engine.GetSoundChannelByIndex(0).Stream.Source.Names.Contains(alias) ||
            requests.Count != (game.HasValue ? 1 : 0) ||
            requests.Any(request => request.Game != game || request.Command != command || request.ChannelIndex != 0))
            throw new InvalidOperationException("Jump cue did not use the selected profile or was requested more than once.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            profile = engine.PlayerProfile.Name,
            stage = engine.CurrentGame.ToString(),
            alias,
            boots,
            requests = requests.Count
        }));
        return 0;
    }

    private static int CheckPauseEquipment(ScriptedLevelEngine engine, string? capturePath, bool packaged)
    {
        string weaponId = packaged ? "fixture" : "spark";
        int capacity = packaged ? 9 : 5;
        int afterShot = capacity - 2;
        if (packaged &&
            (engine.PlayerProfile.Name != "fixture-equipment" || engine.PauseMenu?.Title != "Fixture equipment" ||
             engine.PlayerArmor.CanDash(engine.PlayerArmorParts) || !engine.TryGrantArmor(ArmorParts.Legs) ||
             !engine.PlayerArmor.CanDash(engine.PlayerArmorParts)))
            throw new InvalidOperationException("Packaged armor rules or menu presentation were not applied.");
        if (!engine.TryUnlockWeapon(weaponId))
            throw new InvalidOperationException("Weapon was not unlocked.");
        engine.Input = XSharp.Engine.Keys.START;
        BaseEngine.RunSingleFrame();
        if (!engine.Paused)
            throw new InvalidOperationException("Start did not open equipment.");
        long frame = engine.FrameCounter;
        var rng = engine.RNG.Value;
        var position = engine.Player.Origin;
        engine.Input = XSharp.Engine.Keys.DOWN;
        BaseEngine.RunSingleFrame();
        BaseEngine.RunSingleFrame(); // Holding Down must not move again.
        if (engine.SelectedSpecialWeapon?.Id != weaponId || engine.FrameCounter != frame ||
            engine.RNG.Value != rng || engine.Player.Origin != position)
            throw new InvalidOperationException("Menu navigation advanced simulation or lost selection.");
        if (capturePath != null)
        {
            using var surface = engine.Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capturePath, SharpDX.Direct3D9.ImageFileFormat.Png);
        }

        engine.Input = XSharp.Engine.Keys.START;
        BaseEngine.RunSingleFrame();
        if (engine.Paused)
            throw new InvalidOperationException("Start did not resume play.");
        engine.Input = XSharp.Engine.Keys.SHOT;
        BaseEngine.RunSingleFrame();
        if (engine.GetWeaponEnergy(weaponId) != afterShot ||
            (packaged && !engine.Entities.OfType<BusterLemon>().Any()))
            throw new InvalidOperationException("Selected weapon did not fire through player input.");
        engine.Player.ReloadAmmo(5);
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, System.Text.Encoding.UTF8, leaveOpen: true))
            engine.Serialize(writer);
        for (int i = 0; i < 30; i++)
            BaseEngine.RunSingleFrame();
        if (engine.GetWeaponEnergy(weaponId) != capacity || engine.Freezing)
            throw new InvalidOperationException("Ammo recovery did not finish at the weapon capacity.");

        state.Position = 0;
        using (var reader = new BinaryReader(state, System.Text.Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        if (!engine.Freezing || engine.SelectedSpecialWeapon?.Id != weaponId ||
            engine.GetWeaponEnergy(weaponId) != afterShot ||
            (packaged && engine.PlayerArmorParts != ArmorParts.Legs))
            throw new InvalidOperationException("Save state failed to restore the active refill.");
        for (int i = 0; i < 30; i++)
            BaseEngine.RunSingleFrame();
        if (engine.Freezing || engine.GetWeaponEnergy(weaponId) != capacity)
            throw new InvalidOperationException("Restored refill diverged from the original update sequence.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            pauseEquipment = true,
            packaged,
            simulationFrozen = true,
            pressedEdgeOnly = true,
            weapon = engine.SelectedSpecialWeapon?.Id,
            ammo = engine.GetWeaponEnergy(weaponId),
            refillStateRoundTrip = true
        }));
        return 0;
    }

    private sealed class ScriptedLevelEngine : DX9Engine
    {
        private bool sceneUnavailable;

        public override void ShowErrorMessage(string message)
        {
            if (Control is MovieSceneTraceSmoke.TraceWindow)
                throw new InvalidOperationException(message);
            base.ShowErrorMessage(message);
        }

        protected override bool BeginScene()
        {
            sceneUnavailable = !base.BeginScene();
            return !sceneUnavailable;
        }

        // A lost/resizing DX9 device exits Render before OnFrame and consumes
        // no input. Retry only that path, never a completed simulation tick.
        public void RunSceneFrame()
        {
            long start = Environment.TickCount64;
            int retries = 0;
            while (true)
            {
                BaseEngine.RunSingleFrame();
                if (!sceneUnavailable)
                {
                    if (retries != 0)
                        System.Console.WriteLine($"DX9 scene unavailable on {retries} render attempts before the update.");
                    return;
                }
                if (Environment.TickCount64 - start >= 10000)
                    throw new TimeoutException("DX9 could not begin a scene for an entity I/O update.");
                retries++;
                System.Threading.Thread.Sleep(16);
            }
        }

        public bool UseKeyboardInput { get; set; }
        public override bool IsFocused() => UseKeyboardInput || base.IsFocused();
        protected override XSharp.Engine.Input.IJoystickProvider CreateJoystickProvider()
        {
            return controllerSmokeProvider ?? base.CreateJoystickProvider();
        }

        public int[] ReadStagePixels()
        {
            var pixels = new int[stageTexture.Width * stageTexture.Height];
            ReadSnesColorPixels(stageTexture, pixels);
            return pixels;
        }

        // Draw the real actor to a clean target. No simulation step, file output
        // or controller input is involved, and other actors cannot hide errors.
        public int[] ReadSpritePixels(XSharp.Engine.Entities.Sprite actor)
        {
            if (!BeginScene()) throw new InvalidOperationException("No DX9 scene for sprite verification.");
            var backBuffer = GetRenderTarget(0);
            try
            {
                PrepareRender();
                SetRenderTarget(0, stageTexture.RenderTarget);
                Clear(new XSharp.Graphics.Color(1, 2, 3));
                actor.Render(stageTexture.RenderTarget);
            }
            finally
            {
                SetRenderTarget(0, backBuffer);
                EndScene();
            }

            return ReadStagePixels();
        }

        public void CheckRenderedSprite(XSharp.Engine.Entities.Sprite actor, string expected)
            => CheckRenderedSprite(actor, expected, mirrorX: false);

        public void CheckRenderedSprite(XSharp.Engine.Entities.Sprite actor, string expected, bool mirrorX)
        {
            var pixels = ReadSpritePixels(actor);
            // SHA-256 over visible pixels of a single actor in scanline
            // order, each encoded as x+128, y+128 relative to the actor, R, G, B.
            // Unlike a crop hash this covers the pivot, flips and overlap priority.
            var point = WorldVectorToScreen(actor.PixelOrigin, false);
            int width = stageTexture.Width, scale = width / 256;
            if (scale < 1 || width != 256 * scale || stageTexture.Height != 224 * scale)
                throw new InvalidOperationException("Expected an integer-scaled native test surface.");
            var sample = new List<byte>();
            for (int y = 0; y < 224; y++)
                for (int column = 0; column < 256; column++)
                {
                    // $80:D7AF mirrors around a pixel boundary. Read the opposite
                    // scanline order to compare both facings with one reference.
                    int x = mirrorX ? 255 - column : column;
                    int rgb = pixels[(y * scale + scale / 2) * width + x * scale + scale / 2] & 0xFFFFFF;
                    if (rgb == 0x010203) continue;
                    int dx = x - (int)point.X;
                    sample.Add(checked((byte)((mirrorX ? -dx - 1 : dx) + 128)));
                    sample.Add(checked((byte)(y - (int)point.Y + 128)));
                    sample.Add((byte)(rgb >> 16));
                    sample.Add((byte)(rgb >> 8));
                    sample.Add((byte)rgb);
                }
            string actual = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(sample.ToArray()));
            if (actual != expected)
                throw new InvalidOperationException($"{actor.SpriteSheetName} frame {actor.CurrentAnimation.CurrentFrame} " +
                    $"at {point} facing {actor.Direction} drew {sample.Count / 5} pixels, SHA-256 {actual}, expected {expected}.");
        }

        public Action? BeforePresent
        {
            get; set;
        }
        protected override void Present()
        {
            BeforePresent?.Invoke();
            base.Present();
        }
        protected override XSharp.Engine.Sound.SoundChannel CreateSoundChannel(float volume = 1)
        {
            return new XSharp.Engine.Sound.NAudioSoundChannel(volume) { Muted = true };
        }

        public XSharp.Engine.Keys Input
        {
            get; set;
        }
        protected override XSharp.Engine.Keys ReadFrameInput(out bool nextFrame)
        {
            if (UseKeyboardInput) return base.ReadFrameInput(out nextFrame);
            nextFrame = true;
            return Input;
        }
    }

    private sealed class ProbeLevel(LevelDefinition inner) : LevelDefinition(inner.Id, inner.OpenPackage)
    {
        public bool OriginalGroundJumps { get; init; }
        public bool CompareX3Movement { get; init; }
        public bool PrepareMixedAudio
        {
            get; init;
        }
        public bool PrepareSubTanks
        {
            get; init;
        }
        public bool PrepareLiftThrusters
        {
            get; init;
        }
        public bool PrepareJellyAudio
        {
            get; init;
        }
        public bool PrepareTrapperAudio
        {
            get; init;
        }
        public bool PrepareAmenhopper
        {
            get; init;
        }
        public bool PrepareRayBit { get; init; }
        public bool PrepareAxeMax { get; init; }
        public bool PrepareJamminger { get; init; }
        public bool PrepareFlammingle { get; init; }
        public bool PrepareSeaAttacker { get; init; }
        public bool PrepareGulpfer { get; init; }
        public bool PrepareLadderYadder { get; init; }
        public bool PrepareSkyClaw { get; init; }
        public bool PrepareHotarion { get; init; }
        public bool PrepareLiftCannon { get; init; }
        public bool PrepareSpiky { get; init; }
        public bool PrepareIgloo { get; init; }
        public bool PrepareSnowball { get; init; }
        public bool PrepareSnowShooter { get; init; }
        public bool PrepareFlamer
        {
            get; init;
        }
        public bool PrepareGroundSineFaller
        {
            get; init;
        }
        public bool PrepareCapsuleOverlay { get; init; }
        public bool PrepareX1CapsuleOverlay { get; init; }
        public bool PrepareX1CapsuleHologram { get; init; }
        public bool PrepareX1CapsuleDialogue { get; init; }
        public bool PrepareX1CapsulePlayer { get; init; }
        public bool PrepareX1CapsuleWorld { get; init; }
        public bool PrepareDialogue { get; init; }
        public bool PrepareX2CapsuleDialogue { get; init; }
        public bool PrepareCapsuleHologram { get; init; }
        public bool PrepareCapsuleDialogue { get; init; }
        public bool PrepareCapsuleParticle { get; init; }
        public bool PrepareCapsuleWorld { get; init; }
        public bool PrepareCapsuleAudio { get; init; }
        public bool PrepareDropTarget { get; init; }
        public bool PrepareMenuLayout { get; init; }
        public bool PrepareScripts
        {
            get; init;
        }
        public int Loaded
        {
            get; private set;
        }
        public int Unloaded
        {
            get; private set;
        }
        public override void OnLoaded(BaseEngine engine)
        {
            Loaded++;
            inner.OnLoaded(engine);
            // The package default is resolved now and Player.OnSpawn has yet
            // to capture it. Keep the live profile and command-dash rules intact.
            if (OriginalGroundJumps || CompareX3Movement && engine.PlayerPhysics is MegaManX3PhysicsProfile)
            {
                engine.PlayerPhysics = engine.PlayerPhysics with { AllowHeldDashGroundJumps = false };
                if (engine.PlayerPhysics.AllowHeldDashGroundJumps)
                    throw new InvalidOperationException("The original ground-jump profile was not applied.");
                if (OriginalGroundJumps)
                    Console.WriteLine("OriginalGroundJumps=1");
            }
            if (PrepareDropTarget) engine.PrecacheEntityAssets<SpinWheelSmoke.Target>();
            if (PrepareMenuLayout) HUDLayoutSmoke.Prepare(engine);
            if (PrepareCapsuleOverlay)
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X3ArmorCapsuleOverlayEffect>();
            if (PrepareX1CapsuleOverlay)
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X1ArmorCapsuleOverlayEffect>();
            if (PrepareX1CapsuleHologram)
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X1ArmorCapsuleHologramEffect>();
            if (PrepareX1CapsulePlayer)
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Objects.X1CapsulePlayerScene>();
            if (PrepareX1CapsuleWorld)
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Objects.ArmorCapsule>();
            if (PrepareDialogue)
            {
                engine.PrecacheDialogue(file: "Dialogs/CapsuleExample.md");
                engine.PrecacheDialogue(text: DialogueSmoke.Inline);
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.HUD.Dialogue>();
            }
            if (PrepareX2CapsuleDialogue)
            {
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X2ArmorCapsuleHologramEffect>();
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.HUD.X2CapsuleDialogueHUD>();
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.HUD.X2CapsulePortraitHUD>();
            }
            if (PrepareX1CapsuleDialogue)
            {
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.HUD.X1CapsuleDialogueHUD>();
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.HUD.X1CapsulePortraitHUD>();
            }
            if (PrepareCapsuleHologram)
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X3ArmorCapsuleHologramEffect>();
            if (PrepareCapsuleDialogue)
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.HUD.X3CapsuleDialogueHUD>();
            if (PrepareCapsuleParticle)
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X3ArmorCapsuleParticleEffect>();
            if (PrepareCapsuleWorld)
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Objects.ArmorCapsule>();
            if (PrepareCapsuleAudio)
                engine.PrecacheSoundFromManifest("$capsule.audio-stage-fixture", "Native/X2/Music/manifest.json", 0x12);
            if (PrepareLiftThrusters)
                engine.PrecacheEntityAssets<XSharp.Objects.X2.LiftPlatform>();
            if (PrepareScripts)
                ScriptingSmoke.Prepare(engine);
            if (PrepareAmenhopper)
                engine.PrecacheEntityAssets<XSharp.Enemies.X1.Amenhopper>();
            if (PrepareFlamer)
                engine.PrecacheEntityAssets<XSharp.Enemies.X1.Flamer>();
            if (PrepareRayBit)engine.PrecacheEntityAssets<XSharp.Engine.Entities.Enemies.RayBit.RayBit>();
            if (PrepareAxeMax)engine.PrecacheEntityAssets<XSharp.Engine.Entities.Enemies.AxeMax.AxeMax>();
            if (PrepareJamminger)engine.PrecacheEntityAssets<XSharp.Engine.Entities.Enemies.Jamminger>();
            if (PrepareFlammingle)engine.PrecacheEntityAssets<XSharp.Engine.Entities.Enemies.Flammingle.Flammingle>();
            if (PrepareSeaAttacker)engine.PrecacheEntityAssets<XSharp.Enemies.X1.SeaAttackerSpawner>();
            if (PrepareGulpfer)engine.PrecacheEntityAssets<XSharp.Enemies.X1.Gulpfer>();
            if (PrepareLadderYadder)engine.PrecacheEntityAssets<XSharp.Enemies.X1.LadderYadder>();
            if (PrepareSkyClaw)engine.PrecacheEntityAssets<XSharp.Enemies.X1.SkyClaw>();
            if (PrepareHotarion)engine.PrecacheEntityAssets<XSharp.Enemies.X1.Hotarion>();
            if (PrepareLiftCannon)engine.PrecacheEntityAssets<XSharp.Enemies.X1.LiftCannon>();
            if (PrepareSpiky)
            {
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Enemies.Spiky>();
                SpikySmoke.PrepareTerrain(engine);
            }
            if (PrepareIgloo)engine.PrecacheEntityAssets<XSharp.Engine.Entities.Enemies.Igloo>();
            if (PrepareSnowShooter)engine.PrecacheEntityAssets<XSharp.Engine.Entities.Enemies.SnowShooter.SnowShooter>();
            if (PrepareSnowball)
            {
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Enemies.Snowball.Snowball>();
                SnowballSmoke.PrepareTerrain(engine);
            }
            if (PrepareGroundSineFaller)
                engine.PrecacheEntityAssets<XSharp.Enemies.X1.GroundSineFaller>();
            if (PrepareSubTanks)
            {
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Items.SmallHealthRecover>();
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Items.BigHealthRecover>();
            }
            if (PrepareJellyAudio)
                engine.PrecacheEntityAssets<XSharp.Enemies.X2.JellySeeker>();
            if (PrepareTrapperAudio)
                engine.PrecacheEntityAssets<XSharp.Enemies.X3.Trapper>();
            if (PrepareMixedAudio)
            {
                engine.PrecacheEntityAssets<XSharp.Enemies.X2.WeatherSeed>();
                engine.PrecacheEntityAssets<XSharp.Enemies.X3.WallCancer>();
                engine.PrecacheEntityAssets<XSharp.Enemies.X2.Blecker>();
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Enemies.GunVolt.GunVolt>();
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Enemies.BattonBoneG>();
                engine.PrecacheEntityAssets<XSharp.Enemies.X2.CannonDriver>();
                engine.PrecacheEntityAssets<XSharp.Enemies.X2.SoleSolar>();
                engine.PrecacheEntityAssets<XSharp.Enemies.X3.WalkBlaster>();
                engine.PrecacheEntityAssets<XSharp.Enemies.X3.DrimoleW>();
                engine.PrecacheEntityAssets<XSharp.Enemies.X1.SlideCannon>();
                engine.PrecacheEntityAssets<XSharp.Enemies.X3.EarthCommander>();
                engine.PrecacheEntityAssets<XSharp.Enemies.X1.ArmorSoldier>();
                engine.PrecacheEntityAssets<XSharp.Enemies.X1.MoleBorer>();
                engine.PrecacheEntityAssets<XSharp.Engine.Entities.Enemies.AxeMax.AxeMax>();
                engine.PrecacheNativeSoundContext(XSharp.Engine.Content.OriginalGame.X2, "Overlay-5A");
            }
        }
        public override void OnUnloaded(BaseEngine engine)
        {
            Unloaded++;
            inner.OnUnloaded(engine);
        }
        public override void OnReady(BaseEngine engine)
        {
            inner.OnReady(engine);
        }

        public override void OnPlayerSpawned(BaseEngine engine)
        {
            inner.OnPlayerSpawned(engine);
        }

        public override void OnBossDoorOpening(BaseEngine engine, bool secondDoor)
        {
            inner.OnBossDoorOpening(engine, secondDoor);
        }

        public override void OnBossDoorClosed(BaseEngine engine, bool secondDoor)
        {
            inner.OnBossDoorClosed(engine, secondDoor);
        }
    }

}
