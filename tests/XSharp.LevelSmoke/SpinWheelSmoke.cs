using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class SpinWheelSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input, string? capturePath, Action<Action?> beforePresent)
    {
        static void Require(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
        void Tick(Keys keys = Keys.NONE)
        {
            input(engine.Demo.Mode == DemoMode.Playback ? Keys.NONE : keys);
            BaseEngine.RunSingleFrame();
            beforePresent(null);
        }
        X2SpinWheelWeapon[] Wheels() => engine.Entities.OfType<X2SpinWheelWeapon>()
            .Where(w => !w.MarkedToRemove && (w.Alive || w.Spawning)).ToArray();
        int Cached(string name) => ((System.Collections.ICollection)typeof(BaseEngine)
            .GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!).Count;
        engine.PlayerGodMode = true;
        Require(engine.LevelAssetsPrecached && engine.Player.Landed, "Spin Wheel requires a precached grounded startup.");
        Require(engine.TryUnlockWeapon("spin_wheel") && engine.TrySelectWeapon("spin_wheel"), "Native X2 Spin Wheel package was not registered.");
        var cues = new List<NativeSoundRequest>(); engine.NativeSoundRequested += cues.Add;
        int sounds = Cached("precachedSounds"), sheets = Cached("spriteSheets");
        Tick(Keys.RIGHT); Tick();
        Tick(Keys.SHOT);
        Require(Wheels() is [{ Charged: false }], "Player input did not emit one ordinary wheel.");
        Require(engine.GetWeaponEnergy("spin_wheel") == 27 * 256, "Ordinary Spin Wheel cost was not one point.");
        bool dust = false, rolled = false, damaged = false;
        Target? target = null;
        var origin = Wheels()[0].Origin;
        for (int i = 0; i < 160; i++)
        {
            Tick();
            dust |= engine.Entities.OfType<X2SpinWheelDust>().Any(d => d.Alive && d.Visible);
            rolled |= Wheels().Any(w => w.OrdinaryState.Phase == 4 && w.Origin.X > origin.X + 4);
            if (i == 75) Capture("ordinary");
            if (i == 76 && Wheels().FirstOrDefault() is { } wheel)
            {
                target = engine.Entities.Create<Target>(new { Origin = wheel.Origin + (8, 0) });
                target.Spawn();
            }
            if (target?.Alive == true && target.Health < 32) damaged = true;
        }
        Require(dust && rolled, "Ordinary wheel did not fall, drill and roll on the actual map.");
        Require(damaged, "An overlapping enemy did not receive Spin Wheel damage through gameplay collision.");
        target?.Kill();
        Clear(); engine.TrySetWeaponEnergy("spin_wheel", 28 * 256);
        Tick();
        for (int i = 0; i < 141; i++) Tick(Keys.SHOT);
        // Holding starts with an ordinary shot, whose admission must not prevent charging.
        Clear();
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, true)) engine.Serialize(writer);
        string[] expected = Trace();
        Require(expected.Any(row => row.Contains("\"fragments\":8")), "Charged wheel did not emit eight fragments.");
        Restore(); Require(expected.SequenceEqual(Trace()), "Spin Wheel full-state continuation diverged.");
        Restore();
        string movie = Path.Combine(Path.GetTempPath(), "xsharp-spin-wheel-" + Guid.NewGuid().ToString("N") + ".bk2");
        try
        {
            engine.Demo.StartRecording(movie); expected = Trace();
            Require(engine.Demo.StopRecording().FrameCount == 32, "Spin Wheel recording omitted updates.");
            engine.Demo.StartPlayback(movie);
            Require(expected.SequenceEqual(Trace()), "Spin Wheel BK2 continuation diverged.");
            engine.Demo.StopPlayback();
        }
        finally { if (File.Exists(movie)) File.Delete(movie); }
        Require(cues.Any(c => c.Command == 0x4D) && cues.Any(c => c.Command == 0x4E) &&
            cues.Any(c => c.Command == 0x4F) && cues.Any(c => c.Command == 0x50), "A source Spin Wheel sound request was missing.");
        Require(sounds == Cached("precachedSounds") && sheets == Cached("spriteSheets"), "Spin Wheel loaded an asset during gameplay.");
        for (int i = 0; i < 8; i++) Require(engine.GetSoundChannelByIndex(i) is NAudioSoundChannel { Muted: true, OutputVolume: 0 }, "Spin Wheel smoke became audible.");
        Console.WriteLine(JsonSerializer.Serialize(new { spinWheel = true, ordinaryTerrain = true, enemyDamage = true, chargedFragments = 8,
            saveUpdates = 32, bk2Updates = 32, noLateAssets = true, muted = true, noRom = engine.ROMPath == null }));
        return 0;

        string[] Trace()
        {
            var rows = new List<string>();
            for (int i = 0; i < 32; i++)
            {
                Tick();
                var wheels = Wheels();
                if (i == 0) Require(wheels is [{ Charged: true, FragmentNumber: 0 }], "Full charge did not release a charged parent.");
                Require(engine.GetWeaponEnergy("spin_wheel") == 24 * 256, "Charged wheel did not pay its one-point base plus two-point charge after the initial ordinary shot.");
                if (i == 16) Capture("charged");
                rows.Add(JsonSerializer.Serialize(new { engine.FrameCounter, seed = engine.RNG.Value,
                    player = engine.Player.Origin.ToString(), velocity = engine.Player.Velocity.ToString(),
                    energy = engine.GetWeaponEnergy("spin_wheel"), fragments = wheels.Count(w => w.FragmentNumber != 0),
                    wheels = wheels.Select(w => new { w.Charged, w.FragmentNumber, w.OrdinaryState, w.ChargedState }) }));
            }
            return rows.ToArray();
        }
        void Clear() { foreach (var wheel in Wheels()) wheel.Kill(); }
        void Restore() { state.Position = 0; using var reader = new BinaryReader(state, Encoding.UTF8, true); engine.Deserialize(reader); }
        void Capture(string suffix)
        {
            if (capturePath == null || engine.Demo.Mode != DemoMode.Idle) return;
            string path = Path.Combine(Path.GetDirectoryName(capturePath)!, Path.GetFileNameWithoutExtension(capturePath) + "-" + suffix + ".png");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            beforePresent(() => { using var surface = ((DX9Engine)engine).Device.GetRenderTarget(0);
                SharpDX.Direct3D9.Surface.ToFile(surface, path, SharpDX.Direct3D9.ImageFileFormat.Png); });
            // Capture is taken on the next scheduled update; do not add a simulation update.
        }
    }

    // A stationary, asset-free receiver exercises the real engine contact pass.
    public sealed class Target : Enemy
    {
        public override bool CanBeCrystallized => true;
        protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-8, -8), (8, 8));
        protected override Box GetCollisionBox() => GetHitbox();
        protected override void OnSpawn()
        {
            base.OnSpawn(); Health = 32; ContactDamage = 0; Visible = false;
            CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
            KillOnOffscreen = false;
        }
        protected override void DoPhysics() { }
    }
}
