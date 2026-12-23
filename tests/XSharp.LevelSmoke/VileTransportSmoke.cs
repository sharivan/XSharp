using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

internal static class VileTransportSmoke
{
    internal static int Run(BaseEngine engine, string file, Action<XSharp.Engine.Keys>? visit, bool destroy)
    {
        if (destroy && visit == null) throw new ArgumentException("Use --destroy-vile with --round-trip.");
        ushort source = engine.CurrentStage;
        Vector pad = source switch
        {
            2 => (3912, 1914),
            5 => (840, 2970),
            6 => (3144, 1930),
            _ => throw new ArgumentException("Expected an X3 entrance stage.")
        };
        int frame = 0;
        engine.LoadLevel(LevelDefinition.FromFile(file, source == 2 ? StageVariant.CatfishDefeated : StageVariant.VileAccessible));
        // The full visits omit Triad Thunder. Only Buffalo simulates Catfish's defeat.
        // The isolated transfer tests also exercise inventory with the weapon.
        engine.TryUnlockWeapon(destroy ? BaseEngine.SpinningBladeWeaponId : source == 2 || visit != null ? "tornado_fang" : "triad_thunder");
        engine.TryUnlockWeapon("frost_shield");
        if (engine.GameManager.Context.WeaponEnergy.Count != 2)
            throw new InvalidOperationException("Expected two acquired X3 weapons.");
        Ready();
        if (visit == null) engine.PlayerGodMode = true;
        var inventory = engine.GameManager.Context.WeaponEnergy.ToDictionary();
        Transfer(pad, 9, 0);
        if (engine.CurrentStageVariant != (source == 2 ? StageVariant.CatfishDefeated : StageVariant.Automatic))
            throw new InvalidOperationException($"Lost the caller's power selection on entry from {source}: {engine.CurrentStageVariant}.");
        if (visit != null)
        {
            frame += VileRoundTripSmoke.Run(engine, visit, source, destroy);
            if (destroy)
            {
                int remaining = engine.GetWeaponEnergy(BaseEngine.SpinningBladeWeaponId);
                if (remaining >= inventory[BaseEngine.SpinningBladeWeaponId])
                    throw new InvalidOperationException("No ammunition spent.");
                inventory[BaseEngine.SpinningBladeWeaponId] = remaining;
            }
            Ready();
        }
        else
        {
            engine.GameManager.Context.VileDestroyed = true;
            Transfer((5064, 378), source, source == 5 ? 0 : 1);
        }
        if (!inventory.OrderBy(p => p.Key).SequenceEqual(engine.GameManager.Context.WeaponEnergy.OrderBy(p => p.Key)) ||
            engine.GameManager.Context.VileDestroyed != (destroy || visit == null) ||
            engine.CurrentStageVariant != (source == 2 ? StageVariant.CatfishDefeated : StageVariant.Original))
            throw new InvalidOperationException("Lost inventory, fortress result or return route.");
        if (engine.GameManager.Context.VileOrigin != null || engine.CurrentStage != source ||
            engine.CurrentCheckpoint.Point != (source == 5 ? 0 : 1) || !engine.Player.Visible)
            throw new InvalidOperationException("Unexpected caller state after returning from the fortress.");
        PlaceAt(pad);
        for (int i = 0; i < 12; i++) Tick();
        if (engine.Player.InputLocked || engine.Entities.OfType<VileTransporter>().Single().Visible)
            throw new InvalidOperationException("A completed fortress reopened on return.");
        Console.WriteLine($"Vile transporter OK. {source} -> 9 -> {source} checkpoint {engine.CurrentCheckpoint.Point}, {frame} ticks.");
        if (source == 2 || visit != null)
        {
            // The same package must pick the next encounter from session progress.
            string doppler = Path.Combine(Path.GetDirectoryName(file)!, "11.xlevel");
            engine.LoadLevel(LevelDefinition.FromFile(doppler), 2);
            bool alive = visit != null && !destroy;
            if (engine.CurrentStage != (alive ? 14 : 11) ||
                engine.Entities.OfType<VileMkII>().Count() != (alive ? 1 : 0) ||
                engine.Entities.OfType<VoltKurageil>().Count() != (alive ? 0 : 1))
                throw new InvalidOperationException("Doppler II did not follow the fortress result.");
            Console.WriteLine($"Automatic Doppler II OK. Stage {engine.CurrentStage}, Vile alive={alive}.");
        }
        return 0;

        void Tick() { BaseEngine.RunSingleFrame(); frame++; }
        void Ready() => Until(() => engine.Player is { Alive: true, Landed: true, InputLocked: false, Standing: true }, 620, "spawn");

        void PlaceAt(Vector center)
        {
            var player = engine.Player;
            engine.Camera.FocusOn = player;
            int left = center.X.Floor() / 256 * 256, top = center.Y.Floor() / 256 * 256;
            engine.SetCameraConstraints(center, [], new CameraConstraintRequest(left, left + 256, top, top + 224,
                CameraConstraintEdges.Left | CameraConstraintEdges.Right | CameraConstraintEdges.Top | CameraConstraintEdges.Bottom));
            engine.Camera.SetOrigin((left + 128, top + 128), false);
            player.Origin = center;
            player.Velocity = Vector.NULL_VECTOR;
        }

        void Transfer(Vector center, int target, int checkpoint)
        {
            PlaceAt(center);
            var player = engine.Player;
            Until(() => player.EncounterHeld, 40, "contact");
            if (player.Origin.Y.Floor() != center.Y.Floor() + 3 || !player.Standing ||
                !engine.Entities.OfType<VileTransporter>().Single().Visible)
                throw new InvalidOperationException($"Invalid pad contact at {player.Origin}, pose {player.State}.");
            var cameraX = engine.Camera.Left;
            int previous = 0;
            for (int i = 1; i <= 23; i++)
            {
                Tick();
                if (source == 2 && target == source && i == 12)
                {
                    using var snapshot = new MemoryStream();
                    using (var writer = new BinaryWriter(snapshot, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
                    engine.GameManager.Context.VileOrigin = null;
                    snapshot.Position = 0;
                    using var reader = new BinaryReader(snapshot);
                    engine.Deserialize(reader);
                    player = engine.Player;
                    if (engine.GameManager.Context.VileOrigin?.Stage != source || !player.EncounterHeld)
                        throw new InvalidOperationException("Loading a mid-transfer save lost the caller or player hold.");
                }
                int offset = (player.Origin.X - center.X).Floor();
                if (System.Math.Abs(offset) != i || previous * offset > 0 || engine.Camera.Left != cameraX || !player.InputLocked)
                    throw new InvalidOperationException($"Bad transfer step {i} at {player.Origin}, camera {engine.Camera.Left}.");
                previous = offset;
            }
            Tick();
            if (player.Visible) throw new InvalidOperationException("Player still visible at transfer tick 24.");
            for (int i = 1; i < 24; i++) Tick();
            if (engine.CurrentStage == target) throw new InvalidOperationException("Early stage change.");
            Tick();
            if (engine.CurrentStage != target) throw new InvalidOperationException("Late stage change.");
            Ready();
            if (engine.CurrentCheckpoint.Point != checkpoint || !engine.Player.Visible ||
                (target == 9 ? engine.GameManager.Context.VileOrigin?.Stage != source : engine.GameManager.Context.VileOrigin != null))
                throw new InvalidOperationException("Unexpected destination checkpoint or invisible player.");
        }

        void Until(Func<bool> condition, int limit, string name)
        {
            while (!condition() && limit-- > 0) Tick();
            if (!condition()) throw new InvalidOperationException($"{name} at tick {frame}, stage {engine.CurrentStage}, X={engine.Player?.Origin}, camera={engine.Camera.LeftTop}");
        }
    }
}
