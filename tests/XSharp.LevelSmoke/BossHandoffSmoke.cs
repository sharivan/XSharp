using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class BossHandoffSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 11 || engine.CurrentCheckpoint?.Point != 5)
            throw new InvalidOperationException("Use X1/11 checkpoint 5.");

        int frame = 0;
        var boss = engine.Boss;
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.Origin.X == 4344);
        Require(boss is { Alive: false } && boss.Origin == new Vector(4576, 640) && door.StartBossBattle,
            "Incorrect final room placement.");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 200, "Door did not open."); }
        finally { input(Keys.NONE); }
        Require(engine.FreezingSprites && engine.Player.CrossingBossDoor, "No door freeze.");
        using var crossing = Save();
        engine.ReloadLevel();
        Require(!engine.FreezingSprites && engine.FreezingSpritesFrames == 0 &&
            engine.FreezingSpritesFrameCounter == 0 && engine.OnFreezeSpritesComplete == null,
            "Door freeze survived checkpoint reload.");
        Restore(crossing);
        boss = engine.Boss;
        Require(engine.FreezingSprites && engine.Player.CrossingBossDoor, "Save lost door freeze.");
        Until(() => engine.BossBattle, 500, "Final door did not start battle.");
        int admitted = frame;
        Require(engine.Camera.LeftTop == new Vector(4352, 512) && engine.BossIntroducing &&
            ReferenceEquals(engine.Boss, boss) && ReferenceEquals(engine.DelayedAction?.Target, boss),
            "Final room did not take control.");
        for (int i = 0; i < 10; i++) Tick();
        int elapsed = engine.DelayedActionFrameCounter, delay = engine.DelayedActionFrames;
        Require(elapsed > 0 && elapsed < delay && !boss.Alive, "Missing pending spawn.");
        using var data = Save();
        // Load while callbacks from the outgoing scene still reference its actors.
        bool checkedUnload = false, callbackRan = false;
        engine.Freeze(1, () => callbackRan = true);
        engine.FreezeSprites(1, () => callbackRan = true);
        void CheckUnload(BaseEngine host)
        {
            Require(!host.BossBattle && !host.BossIntroducing && host.DelayedAction == null &&
                host.DelayedActionFrames == 0 && host.DelayedActionFrameCounter == 0 && host.Boss == null,
                $"Previous room survived reload. Action={host.DelayedAction?.Method.Name}, timer={host.DelayedActionFrameCounter}/{host.DelayedActionFrames}.");
            Require(!host.Freezing && !host.FreezingSprites && host.OnFreezeComplete == null &&
                host.OnFreezeSpritesComplete == null, "Freeze callback survived level unload.");
            checkedUnload = true;
        }
        engine.LevelLoading += CheckUnload;
        try { engine.ReloadLevel(); }
        finally { engine.LevelLoading -= CheckUnload; }
        Require(checkedUnload && engine.Boss != null && !ReferenceEquals(engine.Boss, boss), "Boss not replaced.");
        for (int i = 0; i <= delay; i++) Tick();
        Require(!engine.BossBattle && !engine.Boss.Alive && !boss.Alive, "Stale spawn fired after reload.");

        Require(!callbackRan, "An abandoned freeze callback ran in the new room.");
        Restore(data);
        var restored = engine.Boss;
        Require(restored is { Alive: false } && ReferenceEquals(engine.DelayedAction?.Target, restored) &&
            engine.BossBattle && engine.BossIntroducing && engine.DelayedActionFrameCounter == elapsed &&
            engine.DelayedActionFrames == delay, "Save lost the pending introduction.");
        for (int i = elapsed; i < delay; i++) Tick();
        Require(!restored.Alive && !restored.Spawning, "Boss spawned early.");
        Tick();
        Require((restored.Alive || restored.Spawning) && engine.DelayedAction == null,
            "Restored spawn did not execute at its deadline.");
        Console.WriteLine(JsonSerializer.Serialize(new { bossHandoff = true, admitted, elapsed, delay, frame }));
        return 0;

        MemoryStream Save()
        {
            var data = new MemoryStream();
            using var writer = new BinaryWriter(data, Encoding.UTF8, true);
            engine.Serialize(writer);
            return data;
        }

        void Restore(MemoryStream data)
        {
            data.Position = 0;
            using var reader = new BinaryReader(data, Encoding.UTF8, true);
            engine.Deserialize(reader);
        }

        void Tick()
        {
            BaseEngine.RunSingleFrame();
            frame++;
        }

        void Until(Func<bool> condition, int budget, string message)
        {
            while (!condition() && budget-- > 0) Tick();
            Require(condition(), message);
        }

        void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException($"{message} Frame={frame}, X={engine.Player?.Origin}, camera={engine.Camera?.LeftTop}.");
        }
    }
}
