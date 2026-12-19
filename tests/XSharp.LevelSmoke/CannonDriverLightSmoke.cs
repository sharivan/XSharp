using System.Reflection;
using System.Text;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class CannonDriverLightSmoke
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly Assembly Content = typeof(CannonDriver).Assembly;
    internal static int Run(BaseEngine engine, string? capture)
    {
        var dispatcher = CannonDriverFragmentSmoke.PrepareScene(engine);
        var factory = typeof(X2ActorDispatcher).GetMethod("SpawnCannonDriverLight", Hidden)!;
        var launchType = Content.GetType("XSharp.Enemies.X2.CannonDriverLaunch")!;
        var ownerType = Content.GetType("XSharp.Enemies.X2.CannonDriverBodyMotion")!;
        var pool = (ContentObjectSlotPool) typeof(X2ActorDispatcher).GetField("projectileSlots", Hidden)!.GetValue(dispatcher)!;
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        int cached = Cached();
        Vector origin = ClearOrigin();
        if (engine.UseOriginalObjectSlots)
        {
            Require(pool.TryAllocate(1_000_000, out _), "Cannot seed a recycled projectile slot.");
            pool.WriteRetainedWord(1_000_000, 0x1A, 2016);
            pool.WriteRetainedWord(1_000_000, 0x1C, unchecked((ushort) -800));
            pool.Release(1_000_000, (100.5, 200.25));
        }
        Spawn(origin, NewOwner());
        BaseEngine.RunSingleFrame();
        var shot = Shots().Single();
        Vector initial = engine.UseOriginalObjectSlots ? origin + (0.5, 0.25) : origin;
        Require(!shot.Visible && shot.CurrentAnimation.CurrentFrame == 17 && shot.Health == 255 && shot.Origin == initial, "Light initializer lost its own art, HP or recycled fractions.");
        Require(shot.Velocity == (engine.UseOriginalObjectSlots ? new Vector(7.875, 3.125) : Vector.NULL_VECTOR), "Light initializer overwrote retained velocity before steering.");
        BaseEngine.RunSingleFrame();
        Require(shot.Origin == initial + (0, 2) && shot.Velocity == new Vector(0, 2) && shot.Visible, "Light steering failed to replace retained velocity with the native downward heading.");
        for (int i = 0; i < 7; i++)
            BaseEngine.RunSingleFrame();
        Capture();
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
            engine.Serialize(writer);
        var expected = Observe();
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        dispatcher = engine.Entities.OfType<X2ActorDispatcher>().Single(e => e.Alive && !e.MarkedToRemove);
        pool = (ContentObjectSlotPool) typeof(X2ActorDispatcher).GetField("projectileSlots", Hidden)!.GetValue(dispatcher)!;
        Require(expected.SequenceEqual(Observe()), "Light steering, impact/wait, owner, audio or RNG replay changed after restore.");

        Spawn(origin, null);
        BaseEngine.RunSingleFrame();
        BaseEngine.RunSingleFrame();
        shot = Shots().Single();
        engine.Player.Direction = Direction.RIGHT;
        engine.Player.ShootLemon();
        BaseEngine.RunSingleFrame();
        var lemon = engine.Entities.OfType<BusterLemon>().Single(w => w.Alive && !w.MarkedToRemove);
        lemon.Origin = shot.Origin;
        lemon.Velocity = Vector.NULL_VECTOR;
        int before = cues.Count;
        BaseEngine.RunSingleFrame();
        Require(shot.Health == 255 && lemon.Damage > 0 && cues.Skip(before).All(r => r.Command is not (0x20 or 0x2A)), "Light projectile accepted or reflected a player shot despite having no weapon receiver.");
        lemon.Kill();
        shot.Kill();
        BaseEngine.RunSingleFrame();

        Spawn(origin, null);
        BaseEngine.RunSingleFrame();
        BaseEngine.RunSingleFrame();
        shot = Shots().Single();
        engine.Player.NoClip = false;
        engine.Player.Invincible = false;
        engine.Player.Health = 16;
        engine.Player.Origin = shot.Origin + (0, 12);
        engine.Player.Velocity = Vector.NULL_VECTOR;
        before = cues.Count;
        BaseEngine.RunSingleFrame();
        Require(engine.Player.Health == 14 && !shot.Visible && shot.Alive, "Light contact did not deal two damage and enter the hidden impact phase.");
        engine.Player.NoClip = true;
        engine.Player.MakeInvincible();
        engine.Player.Origin = (4600, 1950);
        BaseEngine.RunSingleFrame();
        Require(cues.Skip(before).Count(r => r.Command == 0x23 && r.Source == typeof(X2EnemyExplosion).FullName) == 1, "Light impact failed to emit exactly one explosion.");
        for (int i = 0; i < 19; i++)
            BaseEngine.RunSingleFrame();
        Require(shot.Alive && !shot.MarkedToRemove, "Light projectile released its slot before its twenty-update effect wait ended.");
        BaseEngine.RunSingleFrame();
        Require(Shots().Length == 0, "Light projectile outlived its effect wait.");

        before = cues.Count;
        Spawn(origin + (600, 0), null);
        BaseEngine.RunSingleFrame();
        BaseEngine.RunSingleFrame();
        BaseEngine.RunSingleFrame();
        Require(Shots().Length == 0 && cues.Skip(before).All(r => r.Command != 0x23), "Early camera cull emitted an impact or left a light projectile behind.");
        Require(Cached() == cached, "Light gameplay loaded an asset outside precache.");
        Console.WriteLine($"Cannon Driver light projectile: own art/steering, recycled fields, ignored player shots, two-damage contact, deferred effect/wait, silent early cull, owner/slot cleanup, cache and 180-update audio/RNG snapshot replay passed (native slots: {engine.UseOriginalObjectSlots}).");
        return 0;

        Sprite[] Shots() => engine.Entities.OfType<Sprite>().Where(e => e.Alive && !e.MarkedToRemove && e.GetType().Name == "CannonDriverLightProjectile").ToArray();
        int Cached() => ((System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", Hidden)!.GetValue(engine)!).Count;
        int Count(object owner) => (byte) ownerType.GetProperty("LightCount", Hidden)!.GetValue(owner)!;
        object NewOwner()
        {
            var owner = Activator.CreateInstance(ownerType, Hidden, null, new object[] { origin, Direction.LEFT, CannonDriverDeployment.Stationary }, null)!;
            ownerType.GetProperty("LightSelector", Hidden)!.SetValue(owner, (byte) 4);
            var parameter = System.Linq.Expressions.Expression.Parameter(launchType);
            var predicate = System.Linq.Expressions.Expression.Lambda(typeof(Func<,>).MakeGenericType(launchType, typeof(bool)), System.Linq.Expressions.Expression.Constant(true), parameter).Compile();
            ownerType.GetMethod("Advance", Hidden)!.Invoke(owner, new object[] { predicate, (Action<byte>) (_ => { }), (byte) 0, Vector.NULL_VECTOR });
            Require(Count(owner) == 1, "Source controller did not count the light allocation.");
            return owner;
        }
        void Spawn(Vector p, object? owner)
        {
            var launch = Activator.CreateInstance(launchType, new object[] { (byte) 2, p, (short) 0 })!;
            Require((bool) factory.Invoke(dispatcher, new object?[] { launch, Direction.LEFT, owner })!, "Light allocation failed.");
        }
        Vector ClearOrigin()
        {
            for (int y = 1848; y < 1960; y++)
                for (int x = 4776; x < 4896; x += 8)
                    if (Enumerable.Range(x - 8, 16).All(px => Enumerable.Range(y, 40).All(py => (byte) (engine.World.ForegroundLayout.GetMapFrom(new Vector(px, py) + Consts.WORLD_OFFSET)?.CollisionData ?? 0) == 0)))
                        return new(x, y);
            throw new InvalidOperationException("No clear initial steering corridor in component scene.");
        }
        string[] Observe()
        {
            var rows = new List<string>();
            var current = Shots().Single();
            var owner = current.GetType().GetField("owner", Hidden)!.GetValue(current)!;
            for (int i = 0; i < 180; i++)
            {
                int start = cues.Count;
                BaseEngine.RunSingleFrame();
                rows.Add($"{engine.RNG.Value}:{Count(owner)}:" + string.Join(';', Shots().Select(s => $"{s.Origin}:{s.Velocity}:{s.Visible}:{s.CurrentAnimation.CurrentFrame}")) + ":" +
                    string.Join(',', cues.Skip(start).Select(r => $"{r.Source}/{r.Command}")));
            }
            Require(Count(owner) == 0 && Shots().Length == 0, "Light removal failed to release its shared owner count exactly once.");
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
    }
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
