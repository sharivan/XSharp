using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class VileCountdownSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        VileCountdown Timer() => engine.Entities.OfType<VileCountdown>().Single(x => !x.IsTens);
        var timer = Timer();
        var alarms = new List<int>();
        engine.NativeSoundRequested += cue => { if (cue.Command == 0x55) alarms.Add(timer.Remaining); };
        int update = 0;
        void Tick() { BaseEngine.RunSingleFrame(); update++; }
        void Check(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException($"{message} at {update}, timer {timer.Remaining}, X={engine.Player?.Origin}, camera={engine.Camera.LeftTop}.");
        }

        while (engine.Player is not { Alive: true, InputLocked: false, Standing: true, Landed: true } && update < 600) Tick();
        Check(!timer.Alive && update < 600, "Premature countdown or missing spawn");
        engine.PlayerGodMode = true;
        input(Keys.RIGHT);
        try { while (!timer.Alive && update < 700) Tick(); }
        finally { input(Keys.NONE); }
        Check(timer.Alive && engine.Camera.Left >= 2336, "Missing camera event");
        int first = timer.Remaining;
        Check(first is 3000 or 2999, "Initial clock");
        while (timer.Remaining == first && update < 705) Tick();
        var tens = engine.Entities.OfType<VileCountdown>().Single(x => x.IsTens);
        Check(tens.Alive && timer.Visible && tens.Visible && timer.Offset == (128, 32) && tens.Offset == (120, 32), "HUD positions");
        var address = typeof(Entity).GetProperty("CameraEventSlotAddress",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        var unitsSlot = (ushort)address.GetValue(timer)!;
        var tensSlot = (ushort)address.GetValue(tens)!;
        if (engine.UseOriginalObjectSlots)
            Check(unitsSlot > 0 && tensSlot > 0 && unitsSlot != tensSlot, "Native digit slots");
        int lag = tensSlot != 0 && tensSlot < unitsSlot ? 1 : 0;
        int[] changes = [2400,2160,1944,1714,1566,1404,1260,1134,1017,907,810,729,648,576,513,459,405,360,324,288];
        using var snapshot = new MemoryStream();
        for (int left = first - 1; left >= 0; left--)
        {
            int seconds = (left + 59) / 60;
            int sampled = left + lag;
            Check(timer.Remaining == left && timer.CurrentAnimation.CurrentFrame == seconds % 10 &&
                tens.CurrentAnimation.CurrentFrame == (sampled == 540 ? 1 : (sampled + 59) / 60 / 10), "Wrong countdown or digit frame");
            Check(timer.PaletteSteps == changes.Count(at => at >= sampled), "Palette step");
            if (left == 12)
            {
                using var writer = new BinaryWriter(snapshot, System.Text.Encoding.UTF8, true);
                engine.Serialize(writer);
            }
            Tick();
        }
        Check(alarms.SequenceEqual(new[] { 2880,2640,2400,2160,1920,1800,1680,1560,1440,1320,1200,1080,960,840,688,600,540,480,420,360,300,240,180,120,60,0 }), "Alarm schedule " + string.Join(",", alarms));
        Check(!engine.Player.Dying && timer.Remaining == 0, "God mode");

        void Restore()
        {
            snapshot.Position = 0;
            using var reader = new BinaryReader(snapshot, System.Text.Encoding.UTF8, true);
            engine.Deserialize(reader);
            timer = Timer();
            engine.PlayerGodMode = false;
            Check(timer.Remaining == 12 && timer.PaletteSteps == 20, "Save state");
        }
        Restore();
        engine.Player.Invincible = true;
        for (int i = 0; i < 11; i++) Tick();
        Check(!engine.Player.Dying && timer.Remaining == 1, "Early timeout");
        Tick();
        Check(engine.Player.Health == 0 && timer.Remaining == 0, "Missing fatal damage");

        Restore();
        engine.Player.NoClip = true;
        for (int i = 0; i < 12; i++) Tick();
        Check(engine.Player.Health > 0 && timer.Remaining == 0, "NoClip");

        void EnterPad(int remaining)
        {
            Restore();
            for (int i = 12; i > remaining; i--) Tick();
            Vector center = (5064, 378);
            engine.Camera.FocusOn = engine.Player;
            engine.SetCameraConstraints(center, [], new CameraConstraintRequest(4864, 5120, 256, 480,
                CameraConstraintEdges.Left | CameraConstraintEdges.Right | CameraConstraintEdges.Top | CameraConstraintEdges.Bottom));
            engine.Camera.SetOrigin((4992, 384), false);
            engine.Player.Origin = center;
            engine.Player.Velocity = Vector.NULL_VECTOR;
        }

        EnterPad(12);
        int landingTicks = 0;
        while (!engine.Player.EncounterHeld && landingTicks < 12)
        {
            Tick();
            landingTicks++;
        }
        Check(landingTicks is > 1 and < 12, "Missing landing interval");
        EnterPad(landingTicks - 1);
        for (int i = 1; i < landingTicks; i++) Tick();
        Check(engine.Player.Health == 0 && timer.Remaining == 0, "Contact alone protected X");
        EnterPad(landingTicks);
        for (int i = 0; i < landingTicks; i++) Tick();
        Check(engine.Player.EncounterHeld && engine.Player.Health > 0 && timer.Remaining == 0, "Transport protection");
        Console.WriteLine($"Vile countdown OK. Slots {unitsSlot:X4}/{tensSlot:X4}, {update} ticks, {alarms.Count} cues, pad delay {landingTicks}, saved deadline, death and transport.");
        return 0;
    }
}
