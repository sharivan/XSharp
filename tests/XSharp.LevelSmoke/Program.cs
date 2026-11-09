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
            Environment.CurrentDirectory = AppContext.BaseDirectory;
            var level = new ProbeLevel(file == null ? new XSharp.Demo.PenguinLevel() : LevelDefinition.FromFile(file));
            GameManager manager = file == null ? new DemoGameManager("XSharp.PenguinDemo", level) : new LevelTestGameManager(level) { InitialCheckpoint = point };
            using var form = new Form { ClientSize = new System.Drawing.Size(768, 672), ShowInTaskbar = false };
            dynamic init = new ExpandoObject(); init.control = form;
            BaseEngine.Initialize(typeof(DX9Engine), init, new IGameContentModule[]
            {
                new XSharp.Enemies.X1.X1EnemiesModule(), new XSharp.Objects.X1.X1ObjectsModule(),
                new XSharp.Bosses.X1.X1BossesModule(), new XSharp.Enemies.X2.X2EnemiesModule { EnableAclanda = true },
                new XSharp.Objects.X2.X2ObjectsModule(), new XSharp.Enemies.X3.X3EnemiesModule()
            }, manager);
            var engine = BaseEngine.Engine;
            if (engine.ROMPath != null || typeof(BaseEngine).Assembly.GetReferencedAssemblies().Any(a => a.Name == "MegaEDX"))
                throw new InvalidOperationException("Production level load acquired a ROM dependency.");
            for (int channel = 0; channel < 8; channel++) engine.GetSoundChannelByIndex(channel).Volume = 0;
            for (int tick = 0; tick < 420; tick++) BaseEngine.RunSingleFrame();
            if (!engine.Player.Alive) throw new InvalidOperationException("The player did not survive normal level startup.");
            if (file == null)
            {
                level.OnBossDoorOpening(engine, true);
                var doorScene = engine.World.ForegroundLayout.GetSceneFrom(1, 29);
                if (doorScene.GetMapFrom((240, 112)).ID != 0x176) throw new InvalidOperationException("Penguin door-open logic did not use the native map IDs.");
                level.OnBossDoorClosed(engine, true);
                if (doorScene.GetMapFrom((240, 112)).ID != 0x172) throw new InvalidOperationException("Penguin door-close logic did not restore its authored map.");
            }
            var alternate = engine.CurrentLevelPackage.AvailableResourceStates.FirstOrDefault(s => s != engine.CurrentResourceState);
            if (alternate != default || alternate != engine.CurrentResourceState)
            {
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
            manager.Context.Lives = 5;
            using var saved = new MemoryStream();
            using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
            var before = engine.Player.Origin; var resources = (engine.ObjectTile, engine.BackgroundTile, engine.Palette);
            manager.Context.Lives = 1; saved.Position = 0;
            using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
            if (manager.Context.Lives != 5 || engine.Player.Origin != before || resources != (engine.ObjectTile, engine.BackgroundTile, engine.Palette))
                throw new InvalidOperationException("Level/session save-state continuation changed context, position or resources.");
            if (level.Loaded != 2 || level.Unloaded != 1) throw new InvalidOperationException("Authored level lifecycle was not restored consistently.");
            for (int tick = 0; tick < 5; tick++) BaseEngine.RunSingleFrame();
            string report = JsonSerializer.Serialize(new { game = engine.CurrentGame.ToString(), level = level.Id,
                checkpoint = point, engine.FrameCounter, playerAlive = engine.Player.Alive, playerX = (double)engine.Player.Origin.X,
                playerY = (double)engine.Player.Origin.Y, lives = manager.Context.Lives, standalone = engine.ROMPath == null, stateRoundTrip = true, resourceSwitch = true, authoredLifecycle = true, authoredDoorLogic = file == null });
            BaseEngine.DisposeEngine();
            if (level.Unloaded != 2) throw new InvalidOperationException("Authored level was not unloaded on engine disposal.");
            Console.WriteLine(report);
            return 0;
        }
        catch (Exception exception) { Console.Error.WriteLine(exception); return 1; }
        finally { BaseEngine.DisposeEngine(); }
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
