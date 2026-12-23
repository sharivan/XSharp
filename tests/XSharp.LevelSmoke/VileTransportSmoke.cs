using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

internal static class VileTransportSmoke
{
    internal static int Run(BaseEngine engine, string file)
    {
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
        engine.TryUnlockWeapon("triad_thunder");
        engine.TryUnlockWeapon("frost_shield");
        if (engine.GameManager.Context.WeaponEnergy.Count != 2)
            throw new InvalidOperationException("Expected two acquired X3 weapons.");
        Ready();
        engine.PlayerGodMode = true;
        var inventory = engine.GameManager.Context.WeaponEnergy.ToArray();
        Transfer(pad, 9, 0);
        engine.GameManager.Context.VileDestroyed = true;
        Transfer((5064, 378), source, source == 5 ? 0 : 1);
        if (!inventory.OrderBy(p => p.Key).SequenceEqual(engine.GameManager.Context.WeaponEnergy.OrderBy(p => p.Key)) ||
            engine.GameManager.Context.VileDestroyed != true ||
            engine.CurrentStageVariant != (source == 2 ? StageVariant.CatfishDefeated : StageVariant.Original))
            throw new InvalidOperationException("Lost inventory, fortress result or return route.");
        PlaceAt(pad);
        for (int i = 0; i < 12; i++) Tick();
        if (engine.Player.InputLocked || engine.Entities.OfType<VileTransporter>().Single().Visible)
            throw new InvalidOperationException("A completed fortress reopened on return.");
        Console.WriteLine($"Vile transporter OK. {source} -> 9 -> {source} checkpoint {engine.CurrentCheckpoint.Point}, {frame} ticks.");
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
