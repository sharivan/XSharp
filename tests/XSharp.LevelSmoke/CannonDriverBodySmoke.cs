using System.Reflection;
using System.Text;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class CannonDriverBodySmoke
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
    internal static int Run(BaseEngine engine, string? capture)
    {
        Require(engine.PlayerBuster.SourceGame == XSharp.Engine.Content.OriginalGame.X2, "Select XSHARP_BUSTER=x2 for native body damage.");
        var dispatcher = CannonDriverFragmentSmoke.PrepareScene(engine);
        if (engine.UseOriginalObjectSlots)
        {
            var pool = (XSharp.Engine.Parity.ContentObjectSlotPool) typeof(X2ActorDispatcher).GetField("enemySlots", Hidden)!.GetValue(dispatcher)!;
            Require(pool.TryAllocate(1_000_000, out _), "Cannot seed a recycled body slot.");
            pool.WriteRetainedByte(1_000_000, 0x27, 4);
            pool.Release(1_000_000, (100, 100));
        }
        var body = engine.Entities.Create<CannonDriver>(new
        {
            Origin = new Vector(4832, 1957),
            Deployment = CannonDriverDeployment.Stationary,
            Respawnable = false
        }).Target;
        body.Spawn();
        BaseEngine.RunSingleFrame();
        Require(!body.UsesGenericController && !body.Visible && body.Health == (engine.UseOriginalObjectSlots ? 4 : 40), "Stationary deployment failed to initialize native control or retained HP before its first source update.");
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        int cached = Cached();
        bool armed = false;
        for (int i = 0; i < 210; i++)
        {
            BaseEngine.RunSingleFrame();
            armed |= body.CurrentAnimation.CurrentFrame >= 26;
            Require(body.OriginalState.HeavyCount <= 6 && body.OriginalState.LightCount == 0, "Stationary deployment mixed live projectile counters or enabled unrequested light fire.");
            Require(!engine.Entities.OfType<EnemyShot>().Any(s => s.Alive || s.Spawning), "Body reverted to the old generic three-shot volley.");
        }
        Require(armed && cues.Any(c => c.Command == 0x24 && c.Source == typeof(CannonDriver).FullName), "Native body never animated and fired its heavy cannon.");
        Capture();
        using var active = new MemoryStream();
        using (var writer = new BinaryWriter(active, Encoding.UTF8, true))
            engine.Serialize(writer);
        var expected = Observe(180);
        active.Position = 0;
        using (var reader = new BinaryReader(active, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Compare(expected, Observe(180), "Coupled body/projectile/owner/audio/RNG replay changed after restore.");
        body = Body();
        Require(body.Deployment == CannonDriverDeployment.Stationary, "Body lost its deployment after restore.");
        engine.Player.Origin = body.Origin + (-70, 16);
        engine.Player.Direction = Direction.RIGHT;
        // Integrate the new position before firing. The X2 arm uses the last physics request.
        BaseEngine.RunSingleFrame();
        engine.Player.ShootLemon();
        WaitForHealth(37);
        engine.Player.ShootSemiCharged();
        WaitForHealth(32);
        engine.Player.ShootCharged();
        WaitForHealth(24);
        foreach (var weapon in engine.Entities.OfType<Weapon>().Where(w => w.Alive && !w.MarkedToRemove).ToArray())
            weapon.Kill();
        engine.Player.Origin = (4600, 1950);
        body.Break();
        Require(body.Alive && body.OriginalState.Dying, "Body skipped the native destruction controller.");
        BaseEngine.RunSingleFrame();
        Require(body.OriginalState.DeathTimer == 175, "Destruction did not initialize the native175-update countdown.");
        for (int i = 0; i < 8; i++)
            BaseEngine.RunSingleFrame();
        using var dying = new MemoryStream();
        using (var writer = new BinaryWriter(dying, Encoding.UTF8, true))
            engine.Serialize(writer);
        expected = Observe(190);
        dying.Position = 0;
        using (var reader = new BinaryReader(dying, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Compare(expected, Observe(190), "Native destruction fade, burst RNG/audio, drop or cleanup changed after restore.");
        Require(!engine.Entities.OfType<CannonDriver>().Any(e => e.Alive && !e.MarkedToRemove), "Body survived its terminal native countdown.");
        Require(!engine.Entities.Any(e => e.Alive && !e.MarkedToRemove && e.GetType().Name == "CannonDriverControl"), "Body death left its linked control alive.");
        Require(cues.Any(c => c.Command is 0x23 or 0x26 && c.Source == typeof(CannonDriver).FullName), "Native destruction burst lost its source sound variants.");
        var second = engine.Entities.Create<CannonDriver>(new
        {
            Origin = new Vector(4832, 1957),
            Deployment = CannonDriverDeployment.AlternateStationary,
            Respawnable = false
        }).Target;
        second.Spawn();
        BaseEngine.RunSingleFrame();
        int countBefore = cues.Count;
        for (int i = 0; i < 120; i++)
        {
            BaseEngine.RunSingleFrame();
            Require(second.Health == 40 && second.OriginalState.LightCount == 0 && second.OriginalState.LightSelector == 2,
                "Alternate stationary deployment changed its source health or enabled the no-op light selector.");
        }
        Require(cues.Skip(countBefore).Any(c => c.Command == 0x24 && c.Source == typeof(CannonDriver).FullName), "Alternate stationary deployment failed to run the reviewed heavy control.");
        engine.Camera.LeftTop = (5400, 1840);
        BaseEngine.RunSingleFrame();
        Require(second.Alive && second.OriginalState.Dying, "Native offscreen body cleanup skipped its deferred cull state.");
        BaseEngine.RunSingleFrame();
        Require(!second.Alive || second.MarkedToRemove, "Culled body entered the175-update lethal animation.");
        if (engine.UseOriginalObjectSlots)
        {
            var currentDispatcher = engine.Entities.OfType<X2ActorDispatcher>().Single(e => e.Alive && !e.MarkedToRemove);
            var pool = (XSharp.Engine.Parity.ContentObjectSlotPool) typeof(X2ActorDispatcher).GetField("enemySlots", Hidden)!.GetValue(currentDispatcher)!;
            Require(pool.TryAllocate(1_000_000, out _), "Culled body retained its enemy slot.");
            Require(pool.ReadRetainedByte(1_000_000, 0x27) == 40, "Engine break handling replaced the culled body's retained source health with zero.");
            pool.Release(1_000_000, second.Origin);
        }
        Require(Cached() == cached, "Body combat or death loaded an asset outside precache.");
        Console.WriteLine($"Cannon Driver active body: native cannon animation/own projectiles, default selector isolation, buster3/5/8 damage,175-update destruction, native burst/drop, cleanup, cache and active/death audio/RNG snapshot replay passed (native slots: {engine.UseOriginalObjectSlots}).");
        return 0;

        CannonDriver Body() => engine.Entities.OfType<CannonDriver>().Single(e => e.Alive && !e.MarkedToRemove);
        int Cached() => ((System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", Hidden)!.GetValue(engine)!).Count;
        void WaitForHealth(int expectedHealth)
        {
            for (int i = 0; i < 35 && Body().Health > expectedHealth; i++)
                BaseEngine.RunSingleFrame();
            Require(Body().Health == expectedHealth, $"Source buster damage expected HP{expectedHealth}, got{Body().Health}.");
        }
        string[] Observe(int count)
        {
            var rows = new List<string>();
            for (int i = 0; i < count; i++)
            {
                int start = cues.Count;
                BaseEngine.RunSingleFrame();
                rows.Add(engine.RNG.Value + ":" + string.Join(';', engine.Entities.OfType<CannonDriver>().Where(e => e.Alive && !e.MarkedToRemove).Select(e => $"{e.Origin}:{e.Health}:{e.CurrentAnimation.CurrentFrame}:{e.Visible}:{e.OriginalState}")) + ":" +
                    string.Join(';', engine.Entities.OfType<Sprite>().Where(e => e.Alive && !e.MarkedToRemove && (e.GetType().Name.StartsWith("CannonDriver") || e is X2EnemyExplosion or Item)).Select(e => $"{e.GetType().Name}:{e.Origin}:{e.Velocity}:{e.CurrentAnimation?.CurrentFrame}:{e.Visible}")) + ":" +
                    string.Join(',', cues.Skip(start).Select(c => $"{c.Source}/{c.Command}")));
            }
            return rows.ToArray();
        }
        void Capture()
        {
            if (capture == null)
                return;
            Directory.CreateDirectory(Path.GetDirectoryName(capture)!);
            using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        void Compare(string[] expectedRows, string[] actualRows, string message)
        {
            for (int i = 0; i < expectedRows.Length; i++)
                if (expectedRows[i] != actualRows[i])
                    throw new InvalidOperationException($"{message} Update{i}: expected {expectedRows[i]}, actual {actualRows[i]}");
        }
    }
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
