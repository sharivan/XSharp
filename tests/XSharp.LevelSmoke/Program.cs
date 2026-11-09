using System.Dynamic;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            string? file = args.Length > 0 && args[0] != "--penguin" ? Path.GetFullPath(args[0]) : null;
            ushort point = args.Length > 1 ? ushort.Parse(args[1]) : (ushort)0;
            string? capturePath = args.FirstOrDefault(a => a.StartsWith("--capture=")) is { } capture
                ? Path.GetFullPath(capture[10..]) : null;
            Environment.CurrentDirectory = AppContext.BaseDirectory;
            var level = new ProbeLevel(file == null ? new XSharp.Demo.PenguinLevel() : LevelDefinition.FromFile(file));
            bool campaign = args.Contains("--campaign");
            GameManager manager = campaign ? new CampaignGameManager("XSharp.CampaignSmoke", new[] { level }, level.Id) { InitialCheckpoint = point } : file == null ? new DemoGameManager("XSharp.PenguinDemo", level) { InitialCheckpoint = point } : new LevelTestGameManager(level) { InitialCheckpoint = point };
            using var form = new Form { ClientSize = new System.Drawing.Size(768, 672), ShowInTaskbar = false };
            dynamic init = new ExpandoObject(); init.control = form;
            BaseEngine.Initialize(typeof(ScriptedLevelEngine), init, new IGameContentModule[]
            {
                new XSharp.Enemies.X1.X1EnemiesModule(), new XSharp.Objects.X1.X1ObjectsModule(),
                new XSharp.Bosses.X1.X1BossesModule(), new XSharp.Enemies.X2.X2EnemiesModule { EnableAclanda = true },
                new XSharp.Objects.X2.X2ObjectsModule(), new XSharp.Enemies.X3.X3EnemiesModule(), new XSharp.Gameplay.X2.X2GameplayModule()
            }, manager);
            var engine = BaseEngine.Engine;
            if (engine.ROMPath != null || typeof(BaseEngine).Assembly.GetReferencedAssemblies().Any(a => a.Name == "MegaEDX"))
                throw new InvalidOperationException("Production level load acquired a ROM dependency.");
            for (int channel = 0; channel < 8; channel++) engine.GetSoundChannelByIndex(channel).Volume = 0;
            for (int tick = 0; tick < 420; tick++) BaseEngine.RunSingleFrame();
            if (!engine.Player.Alive) throw new InvalidOperationException("The player did not survive normal level startup.");
            if (args.Contains("--boss-room") || args.Contains("--boss-victory"))
                return CheckBossRoom((ScriptedLevelEngine)engine, capturePath, args.Contains("--boss-victory"));
            if (capturePath != null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(capturePath)!);
                using var surface = ((DX9Engine)engine).Device.GetRenderTarget(0);
                SharpDX.Direct3D9.Surface.ToFile(surface, capturePath, SharpDX.Direct3D9.ImageFileFormat.Png);
            }
            if (file == null)
            {
                level.OnBossDoorOpening(engine, true);
                var doorScene = engine.World.ForegroundLayout.GetSceneFrom(1, 29);
                if (doorScene.GetMapFrom((240, 112)).ID != 0x176) throw new InvalidOperationException("Penguin door-open logic did not use the native map IDs.");
                level.OnBossDoorClosed(engine, true);
                if (doorScene.GetMapFrom((240, 112)).ID != 0x172) throw new InvalidOperationException("Penguin door-close logic did not restore its authored map.");
            }
            var alternatives = engine.CurrentLevelPackage.AvailableResourceStates.Where(s => s != engine.CurrentResourceState).ToArray();
            if (alternatives.Length > 0)
            {
                var alternate = alternatives[0];
                var terrain = engine.World.ForegroundLayout.GetMapByID(1);
                var originalCollision = terrain.CollisionData;
                terrain.CollisionData = originalCollision == XSharp.Engine.Collision.CollisionData.NONE
                    ? XSharp.Engine.Collision.CollisionData.SOLID : XSharp.Engine.Collision.CollisionData.NONE;
                var expectedCollision = terrain.CollisionData; var origin = engine.Player.Origin;
                engine.ObjectTile = alternate.ObjectTile; engine.BackgroundTile = alternate.BackgroundTile; engine.Palette = alternate.Palette;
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
                for (int tick = 0; tick < 180; tick++) BaseEngine.RunSingleFrame();
                if (campaignManager.Context.HeartTanks.Count != 1 || engine.HealthCapacity != initialCapacity + 2)
                    throw new InvalidOperationException("Heart collection did not update campaign progress and player capacity.");
                engine.AddSubTank(engine.Player.Origin + (3, -16));
                for (int tick = 0; tick < 120; tick++) BaseEngine.RunSingleFrame();
                if (campaignManager.Context.SubTanks.Count != 1 || campaignManager.Context.SubTankEnergy.Count != 1)
                    throw new InvalidOperationException("Sub-tank collection did not update campaign inventory.");
                var repeated = engine.AddHeartTank(heartOrigin);
                for (int tick = 0; tick < 2; tick++) BaseEngine.RunSingleFrame();
                if (engine.HealthCapacity != initialCapacity + 2 || campaignManager.Context.HeartTanks.Count != 1)
                    throw new InvalidOperationException("A previously collected heart was granted twice.");
                campaignManager.Context.Armor = ArmorParts.Legs;
                campaignManager.CompleteStage("previous-stage");
                int previousLives = campaignManager.Context.Lives;
                campaignManager.OnPlayerDeath(engine, engine.Player);
                if (campaignManager.Context.Lives != previousLives - 1) throw new InvalidOperationException("Campaign death did not consume a contextual life.");
            }
            manager.Context.Lives = 5;
            using var saved = new MemoryStream();
            using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
            var before = engine.Player.Origin; var resources = (engine.ObjectTile, engine.BackgroundTile, engine.Palette);
            manager.Context.Lives = 1; saved.Position = 0;
            using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
            if (manager.Context.Lives != 5 || engine.Player.Origin != before || resources != (engine.ObjectTile, engine.BackgroundTile, engine.Palette))
                throw new InvalidOperationException("Level/session save-state continuation changed context, position or resources.");
            if (manager is CampaignGameManager restoredCampaign &&
                (restoredCampaign.Context.HeartTanks.Count != 1 || restoredCampaign.Context.SubTanks.Count != 1 ||
                 restoredCampaign.Context.Armor != ArmorParts.Legs || !restoredCampaign.Context.CompletedStages.Contains("previous-stage")))
                throw new InvalidOperationException("Campaign inventory/progression did not survive state restoration.");
            if (level.Loaded != 2 || level.Unloaded != 1) throw new InvalidOperationException("Authored level lifecycle was not restored consistently.");
            for (int tick = 0; tick < 5; tick++) BaseEngine.RunSingleFrame();
            string report = JsonSerializer.Serialize(new { game = engine.CurrentGame.ToString(), level = level.Id,
                checkpoint = point, campaign, engine.FrameCounter, playerAlive = engine.Player.Alive, playerX = (double)engine.Player.Origin.X,
                playerY = (double)engine.Player.Origin.Y, lives = manager.Context.Lives, standalone = engine.ROMPath == null, stateRoundTrip = true, resourceSwitch = true, authoredLifecycle = true, authoredDoorLogic = file == null });
            BaseEngine.DisposeEngine();
            if (level.Unloaded != 2) throw new InvalidOperationException("Authored level was not unloaded on engine disposal.");
            Console.WriteLine(report);
            return 0;
        }
        catch (Exception exception) { Console.Error.WriteLine(exception); return 1; }
        finally { BaseEngine.DisposeEngine(); }
    }
    private static int CheckBossRoom(ScriptedLevelEngine engine, string? capturePath, bool defeatBoss)
    {
        var boss = engine.Boss as XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguin
            ?? throw new InvalidOperationException("The imported Penguin boss event was not registered.");
        var door = engine.Entities.OfType<XSharp.Engine.Entities.Objects.BossDoor>().Single(d => d.StartBossBattle);
        bool opened = false, crossed = false, closing = false, closed = false;
        door.OpeningEvent += _ => opened = true; door.PlayerCrossingEvent += _ => crossed = true;
        door.ClosingEvent += _ => closing = true; door.ClosedEvent += _ => closed = true;
        if (boss.Alive) throw new InvalidOperationException("Boss spawned before room entry.");
        engine.Input = XSharp.Engine.Keys.RIGHT;
        int entryFrames = 0;
        while (!engine.BossBattle && entryFrames++ < 420) BaseEngine.RunSingleFrame();
        engine.Input = XSharp.Engine.Keys.NONE;
        if (!engine.BossBattle || !opened || !crossed || !closing)
            throw new InvalidOperationException($"Room entry failed: opened={opened}, crossed={crossed}, closing={closing}, closed={closed}, battle={engine.BossBattle}, player={engine.Player.Origin}, door={door.State}.");
        var introSound = engine.GetSoundChannelByIndex(3).Stream.Source;
        string? introTrack = introSound?.RelativePath;
        if (introSound?.Names.Contains("Boss Intro") != true || boss.Alive || !engine.Player.InputLocked)
            throw new InvalidOperationException("Room close did not schedule the normal introduction before boss spawn.");
        int introductionFrames = 0;
        while ((engine.Player.InputLocked || !boss.Alive || boss.Health < boss.MaxHealth) && introductionFrames++ < 900)
            BaseEngine.RunSingleFrame();
        var battleSound = engine.GetSoundChannelByIndex(3).Stream.Source;
        string? battleTrack = battleSound?.RelativePath;
        if (!closed || !boss.Alive || !boss.Visible || boss.Health != boss.MaxHealth || boss.HealthFilling ||
            engine.Player.InputLocked || battleSound?.Names.Contains("Boss Battle") != true)
            throw new InvalidOperationException($"Boss introduction stalled: closed={closed}, alive={boss.Alive}, health={boss.Health}, state={boss.State}, locked={engine.Player.InputLocked}, music={battleTrack}.");
        int attackFrames = 0;
        while (!engine.Entities.OfType<XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.PenguinIce>().Any(ice => ice.Alive) && attackFrames++ < 120)
            BaseEngine.RunSingleFrame();
        bool firstProjectile = engine.Entities.OfType<XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.PenguinIce>().Any(ice => ice.Alive);
        if (!firstProjectile) throw new InvalidOperationException("Penguin never performed its first attack after the health fill.");
        if (defeatBoss)
        {
            var previousPlayer = engine.Player; int lives = previousPlayer.Lives;
            ushort checkpoint = engine.CurrentCheckpoint.Point;
            string stageId = engine.CurrentLevelDefinition.Id;
            bool victoryMusic = false, teleported = false;
            // Apply lethal damage through the production damage/defeat path;
            // the explosion, victory delay, pose, teleport and fade run normally.
            previousPlayer.Hurt(boss, boss.Health);
            if (boss.Health != 0) throw new InvalidOperationException("Controlled lethal hit was not accepted.");
            int victoryFrames = 0;
            while (victoryFrames++ < 1800)
            {
                victoryMusic |= engine.GetSoundChannelByIndex(3).Stream.Source?.Names.Contains("Boss Defeated") == true;
                teleported |= previousPlayer.Teleporting;
                BaseEngine.RunSingleFrame();
                if (!ReferenceEquals(previousPlayer, engine.Player) && engine.Player.Alive && engine.Player.Standing && !engine.Player.InputLocked)
                    break;
            }
            ushort expectedCheckpoint = engine.GameManager is DemoGameManager ? (ushort)0 : checkpoint;
            if (victoryFrames >= 1800 || !victoryMusic || !teleported || engine.CurrentCheckpoint.Point != expectedCheckpoint ||
                engine.Player.Lives != lives || engine.BossBattle || engine.BossIntroducing || engine.Boss.Alive ||
                ReferenceEquals(boss, engine.Boss) || engine.Player.Origin.X != engine.CurrentCheckpoint.CharacterPos.X)
                throw new InvalidOperationException($"Victory restart failed: frames={victoryFrames}, checkpoint={engine.CurrentCheckpoint.Point}, expected={expectedCheckpoint}, victory={victoryMusic}, teleport={teleported}, lives={engine.Player.Lives}, battle={engine.BossBattle}, introducing={engine.BossIntroducing}.");
            if (engine.GameManager is CampaignGameManager campaign && !campaign.Context.CompletedStages.Contains(stageId))
                throw new InvalidOperationException("Campaign stage completion was lost during the post-victory reload.");
            Console.WriteLine(JsonSerializer.Serialize(new { victoryFrames, victoryMusic, teleported, checkpoint = engine.CurrentCheckpoint.Point,
                lives = engine.Player.Lives, playerX = (double)engine.Player.Origin.X, playerY = (double)engine.Player.Origin.Y,
                cameraX = (double)engine.Camera.LeftTop.X, cameraY = (double)engine.Camera.LeftTop.Y,
                engine.BossBattle, engine.BossIntroducing, manager = engine.GameManager.GetType().Name }));
        }
        if (capturePath != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capturePath)!);
            using var surface = engine.Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capturePath, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        if (!defeatBoss)
            Console.WriteLine(JsonSerializer.Serialize(new { standalone = engine.ROMPath == null, entryFrames, introductionFrames, attackFrames, firstProjectile,
                opened, crossed, closing, closed, bossAlive = boss.Alive, bossVisible = boss.Visible,
                bossHealth = (double)boss.Health, playerInputLocked = engine.Player.InputLocked, introTrack, battleTrack }));
        return 0;
    }

    private sealed class ScriptedLevelEngine : DX9Engine
    {
        public XSharp.Engine.Keys Input { get; set; }
        protected override XSharp.Engine.Keys ReadFrameInput(out bool nextFrame) { nextFrame = true; return Input; }
    }

    private sealed class ProbeLevel(LevelDefinition inner) : LevelDefinition(inner.Id, inner.OpenPackage)
    {
        public int Loaded { get; private set; }
        public int Unloaded { get; private set; }
        public override void OnLoaded(BaseEngine engine) { Loaded++; inner.OnLoaded(engine); }
        public override void OnUnloaded(BaseEngine engine) { Unloaded++; inner.OnUnloaded(engine); }
        public override void OnReady(BaseEngine engine) => inner.OnReady(engine);
        public override void OnPlayerSpawned(BaseEngine engine) => inner.OnPlayerSpawned(engine);
        public override void OnBossDoorOpening(BaseEngine engine, bool secondDoor) => inner.OnBossDoorOpening(engine, secondDoor);
        public override void OnBossDoorClosed(BaseEngine engine, bool secondDoor) => inner.OnBossDoorClosed(engine, secondDoor);
    }

}
