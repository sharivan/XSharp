using System.Text;
using XSharp.Engine;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using Keys = XSharp.Engine.Keys;

internal static class DoorOutputSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        door.TargetName = "test_door";
        RemapReceiver sink = engine.Entities.Create<RemapReceiver>();
        sink.TargetName = "door_receiver";
        sink.Spawn();
        BaseEngine.RunSingleFrame();
        string[] outputs = ["OnOpen", "OnFullyOpen", "OnClose", "OnFullyClosed", "OnLockedUse"];
        engine.EntityOutputs.Configure(outputs.Select((name, i) =>
            new LevelOutputConnection(Guid.NewGuid(), "test_door", name, "door_receiver", "Receive", (i + 1).ToString())));
        engine.EntityOutputs.Bind();

        Send("Lock");
        Send("Toggle");
        Send("Open");
        Check(BossDoorState.READY, 0, 0, -1);
        Send("Unlock");
        Send("Toggle");
        Send("Toggle");
        Check(BossDoorState.OPENING, 1, 1, door.Index);
        WaitFor(() => door.State == BossDoorState.OPEN);
        Check(BossDoorState.OPEN, 2, 2, door.Index);
        Send("Lock");
        Send("Toggle");
        Check(BossDoorState.OPEN, 2, 2, door.Index);
        Send("Close");
        Check(BossDoorState.CLOSING, 3, 3, door.Index);
        WaitFor(() => door.State == BossDoorState.READY);
        Check(BossDoorState.READY, 4, 4, -1);

        input(Keys.RIGHT);
        WaitFor(() => sink.Count > 4);
        for (int i = 0; i < 10; i++)
            BaseEngine.RunSingleFrame();
        Check(BossDoorState.READY, 5, 5, engine.Player.Index);
        input(Keys.LEFT);
        for (int i = 0; i < 20; i++)
            BaseEngine.RunSingleFrame();
        Send("Unlock");
        using var approach = new MemoryStream();
        using (var writer = new BinaryWriter(approach, Encoding.UTF8, true))
            engine.Serialize(writer);
        void CancelEntry(XSharp.Engine.Entities.Triggers.BaseTrigger source, XSharp.Engine.Entities.Entity actor)
        {
            if (actor == engine.Player) source.Disable();
        }
        door.StartTriggerEvent += CancelEntry;
        input(Keys.RIGHT);
        WaitFor(() => !door.Enabled);
        Check(BossDoorState.READY, 5, 5, engine.Player.Index);
        if (engine.Player.CrossingBossDoor)
            throw new InvalidOperationException("Cancelled contact started a door crossing.");
        door.StartTriggerEvent -= CancelEntry;
        door.Enable();
        WaitFor(() => door.State == BossDoorState.OPENING);
        Check(BossDoorState.OPENING, 6, 1, door.Index);
        input(Keys.NONE);
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
            engine.Serialize(writer);
        FinishCrossing();
        Restore(saved);
        FinishCrossing();
        foreach (var phase in new[] { BossDoorState.OPENING, BossDoorState.OPEN, BossDoorState.CLOSING })
        {
            Restore(saved);
            WaitFor(() => door.State == phase);
            for (int i = 0; i < 10; i++) BaseEngine.RunSingleFrame();
            if (!engine.Player.CrossingBossDoor || !engine.FreezingSprites || door.State != phase)
                throw new InvalidOperationException($"Expected an active crossing during {phase}.");
            int before = sink.Count;
            Send("Kill");
            for (int i = 0; i < 16; i++) BaseEngine.RunSingleFrame();
            var player = engine.Player;
            if (door.Alive || player.InputLocked || player.CrossingBossDoor || !player.Animating ||
                !player.CheckCollisionWithWorld || !player.CheckCollisionWithSolidSprites ||
                engine.FreezingSprites || engine.Camera.NoConstraints || engine.Camera.FocusOn != player ||
                engine.BossBattle || engine.BossIntroducing || sink.Count != before)
                throw new InvalidOperationException($"Killing door during {phase} left a broken handoff. " +
                    $"Crossing={player.CrossingBossDoor}, locked={player.InputLocked}, frozen={engine.FreezingSprites}, " +
                    $"following={engine.Camera.FocusOn == player}, animating={player.Animating}, events={sink.Count}.");
        }
        // A contact output may take control synchronously. A door must not
        // start a crossing or steal the camera from the exit it just started.
        foreach (bool victory in new[] { false, true })
        foreach (bool early in new[] { false, true })
        {
            Restore(approach);
            bool invoked = false, triggered = false;
            void BeginExit()
            {
                invoked = true;
                engine.Player.StartTeleporting(victory);
            }
            if (early)
                door.StartTouchEvent += (_, actor) => { if (actor == engine.Player) BeginExit(); };
            door.StartTriggerEvent += (_, actor) =>
            {
                if (actor != engine.Player) return;
                triggered = true;
                if (!early) BeginExit();
            };
            input(Keys.RIGHT);
            try { WaitFor(() => invoked); }
            finally { input(Keys.NONE); }
            var player = engine.Player;
            if (triggered == early || !player.InputLocked || player.CrossingBossDoor || engine.FreezingSprites || !player.Animating ||
                engine.Camera.FocusOn != player || door.State != BossDoorState.READY || sink.Count != 5)
                throw new InvalidOperationException($"Door interrupted departure during contact (victory={victory}, early={early}, " +
                    $"door={door.State}, crossing={player.CrossingBossDoor}, frozen={engine.FreezingSprites}).");
        }
        Restore(approach);
        door.StartTriggerEvent += (source, actor) =>
        {
            if (actor == engine.Player) source.Kill();
        };
        input(Keys.RIGHT);
        try { WaitFor(() => !door.Alive || door.MarkedToRemove); }
        finally { input(Keys.NONE); }
        if (engine.Player.CrossingBossDoor || engine.Player.InputLocked || engine.FreezingSprites ||
            engine.Camera.FocusOn != engine.Player || sink.Count != 5)
            throw new InvalidOperationException("Removing the door on contact still began a crossing.");
        Console.WriteLine("Door inputs, phase outputs, restored activator and interrupted crossings passed.");
        return 0;

        void Restore(MemoryStream snapshot)
        {
            snapshot.Position = 0;
            using var reader = new BinaryReader(snapshot, Encoding.UTF8, true);
            engine.Deserialize(reader);
            door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
            sink = engine.Entities.OfType<RemapReceiver>().Single(e => e.TargetName == "door_receiver");
        }

        void FinishCrossing()
        {
            WaitFor(() => door.State == BossDoorState.OPEN);
            Send("Close");
            Send("Toggle");
            Check(BossDoorState.OPEN, 7, 2, door.Index);
            WaitFor(() => door.State == BossDoorState.CLOSING);
            Check(BossDoorState.CLOSING, 8, 3, door.Index);
            WaitFor(() => door.State == BossDoorState.READY);
            Check(BossDoorState.READY, 9, 4, engine.Player.Index);
        }

        void Send(string name)
        {
            var context = new EntityIOContext(sink, engine.Player, sink);
            engine.EntityOutputs.FireTextInput(context, "test_door", name);
            engine.EntityOutputs.Drain();
        }

        void WaitFor(Func<bool> done)
        {
            for (int i = 0; i < 420 && !done(); i++)
                BaseEngine.RunSingleFrame();
            if (!done())
                throw new InvalidOperationException($"Door timed out in {door.State} after {sink.Count} events.");
        }

        void Check(BossDoorState state, int count, int value, int activator)
        {
            engine.EntityOutputs.Drain();
            if (door.State != state || sink.Count != count ||
                (count > 0 && (sink.Caller != door.Index || sink.Activator != activator || sink.Value != value)))
                throw new InvalidOperationException($"Expected {state} #{count} ({value}, {door.Index}, {activator}), " +
                    $"got {door.State} #{sink.Count} ({sink.Value}, {sink.Caller}, {sink.Activator}).");
        }
    }
}
