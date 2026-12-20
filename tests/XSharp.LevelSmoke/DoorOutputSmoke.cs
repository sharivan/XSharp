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
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        sink = engine.Entities.OfType<RemapReceiver>().Single(e => e.TargetName == "door_receiver");
        FinishCrossing();
        Console.WriteLine("Door inputs, phase outputs, lock, touch and restored activator passed.");
        return 0;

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
