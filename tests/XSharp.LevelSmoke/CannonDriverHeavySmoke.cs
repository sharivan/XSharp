using System.Reflection;
using System.Text;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class CannonDriverHeavySmoke
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly Assembly Content = typeof(CannonDriver).Assembly;
    internal static int Run(BaseEngine engine, string? capture)
    {
        Require(engine.PlayerBuster.SourceGame == OriginalGame.X2, "Select XSHARP_BUSTER=x2 for the native receiver check.");
        var dispatcher = CannonDriverFragmentSmoke.PrepareScene(engine);
        var spawn = typeof(X2ActorDispatcher).GetMethod("SpawnCannonDriverHeavy", Hidden)!;
        var launchType = Content.GetType("XSharp.Enemies.X2.CannonDriverLaunch")!;
        var ownerType = Content.GetType("XSharp.Enemies.X2.CannonDriverBodyMotion")!;
        var pool = (ContentObjectSlotPool) typeof(X2ActorDispatcher).GetField("projectileSlots", Hidden)!.GetValue(dispatcher)!;
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        int cached = Cached();
        Vector origin = ClearFlightOrigin();
        Spawn(origin, -640, NewOwner());
        BaseEngine.RunSingleFrame();
        var shot = Shots().Single();
        Require(!shot.Visible && shot.CurrentAnimation.CurrentFrame == 17 && shot.Health == 1 && Damage(shot) == 4, "Heavy initialization selected an enemy pose, wrong HP/contact, or drew early.");
        BaseEngine.RunSingleFrame();
        Require(shot.Origin == origin && shot.Visible, "Heavy flight moved before its firing smoke allocation.");
        for (int i = 0; i < 8; i++)
            BaseEngine.RunSingleFrame();
        Require(shot.Origin == origin + (-20, 0) && shot.CurrentAnimation.CurrentFrame == 17, "Heavy flight lost its native 8.8 velocity or own art.");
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
        Require(expected.SequenceEqual(Observe()), "Heavy position, owner count, effect, audio, slot or RNG replay diverged after restore.");
        Require(Shots().Length == 0, "Heavy projectile outlived its removal controller.");

        // The native projectile pool has eight entries; the default engine remains unlimited.
        int accepted = 0;
        for (int i = 0; i < 9; i++)
            if (TrySpawn(origin, -640, null))
                accepted++;
        Require(accepted == (engine.UseOriginalObjectSlots ? 8 : 9), "Heavy projectile capacity ignored the selected allocation policy.");
        BaseEngine.RunSingleFrame();
        foreach (var s in Shots())
            s.Kill();
        BaseEngine.RunSingleFrame();

        // Actual player weapons, with deliberately controlled placement inside this component scene.
        Spawn(origin, 640, null);
        BaseEngine.RunSingleFrame();
        BaseEngine.RunSingleFrame();
        shot = Shots().Single();
        engine.Player.Direction = Direction.RIGHT;
        engine.Player.ShootLemon();
        BaseEngine.RunSingleFrame();
        var lemon = engine.Entities.OfType<BusterLemon>().Single(e => e.Alive && !e.MarkedToRemove);
        lemon.Origin = shot.Origin;
        lemon.Velocity = Vector.NULL_VECTOR;
        int reflected = cues.Count(r => r.Command == 0x2A);
        BaseEngine.RunSingleFrame();
        Require(shot.Health == 1 && lemon.Damage == 0 && cues.Count(r => r.Command == 0x2A) == reflected + 1, "Native normal buster failed to ricochet from the heavy projectile.");
        lemon.Kill();
        // During preparation the X2 shot follows its shooter's X. Aim the
        // player before firing so the controller itself supplies contact.
        engine.Player.Origin = shot.Origin + (-16, 3);
        engine.Player.ShootSemiCharged();
        BaseEngine.RunSingleFrame();
        var semi = engine.Entities.OfType<X2StoredBuster>().Single(e => e.Alive && !e.MarkedToRemove);
        Require(semi.WeaponId == 1 && semi.CurrentAnimation.Name == "X2/SemiChargedShotNative",
            "The unarmored charge did not use the X2 muzzle sequence.");
        int before = cues.Count;
        BaseEngine.RunSingleFrame();
        Require(shot.Health == 0 && shot.Alive, "Semi charge did not defer projectile death to the native explosion controller.");
        Require(cues.Skip(before).All(r => r.Command != 0x20), "Lethal one-HP projectile damage emitted a nonlethal hit sound.");
        BaseEngine.RunSingleFrame();
        Require(Damage(shot) == 2 && shot.Hitbox.Width == 30 && shot.Hitbox.Height == 30, "Heavy impact retained its flight damage/hitbox.");
        for (int i = 0; i < 5; i++)
            BaseEngine.RunSingleFrame();
        Require(Shots().Length == 0, "Damaged heavy projectile failed to clean up.");
        foreach (var weapon in engine.Entities.OfType<Weapon>().Where(w => w.Alive && !w.MarkedToRemove).ToArray())
            weapon.Kill();

        Spawn(origin, 640, null);
        BaseEngine.RunSingleFrame();
        BaseEngine.RunSingleFrame();
        shot = Shots().Single();
        engine.Player.NoClip = false;
        engine.Player.Invincible = false;
        engine.Player.Health = 16;
        engine.Player.Origin = shot.Origin + (0, 12);
        engine.Player.Velocity = Vector.NULL_VECTOR;
        BaseEngine.RunSingleFrame();
        Require(engine.Player.Health == 12, "Heavy flight contact did not deal its original four damage.");
        engine.Player.NoClip = true;
        engine.Player.MakeInvincible();
        engine.Player.Origin = (4600, 1950);
        for (int i = 0; i < 8; i++)
            BaseEngine.RunSingleFrame();
        Require(Shots().Length == 0, "Player contact failed to terminate the projectile.");
        Require(Cached() == cached, "Heavy gameplay loaded an asset outside precache.");
        Console.WriteLine($"Cannon Driver heavy projectile: own art/flight, trail gate, reflection/source damage, 4-to-2 contact/hitbox, explosion, slot capacity/reuse, owner/sound/RNG snapshot replay and cache passed (native slots: {engine.UseOriginalObjectSlots}).");
        return 0;

        Sprite[] Shots() => engine.Entities.OfType<Sprite>().Where(e => e.Alive && !e.MarkedToRemove && e.GetType().Name == "CannonDriverHeavyProjectile").ToArray();
        int Cached() => ((System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", Hidden)!.GetValue(engine)!).Count;
        int Damage(Sprite s) => (int) (XSharp.Math.Fixed.FixedSingle) s.GetType().GetProperty("ContactDamage")!.GetValue(s)!;
        object NewOwner()
        {
            var owner = Activator.CreateInstance(ownerType, Hidden, null, new object[] { origin, Direction.LEFT, CannonDriverDeployment.Stationary }, null)!;
            // A source controller must really increment its count through a successful launch.
            var advance = ownerType.GetMethod("Advance", Hidden)!;
            var allocateType = typeof(Func<,>).MakeGenericType(launchType, typeof(bool));
            var parameter = System.Linq.Expressions.Expression.Parameter(launchType);
            var allocate = System.Linq.Expressions.Expression.Lambda(allocateType, System.Linq.Expressions.Expression.Constant(true), parameter).Compile();
            for (int i = 0; i < 120 && Count(owner) == 0; i++)
                advance.Invoke(owner, new object[] { allocate, (Action<byte>) (_ => { }), (byte) 0, Vector.NULL_VECTOR });
            Require(Count(owner) == 1, "Owner failed to count a native projectile allocation.");
            return owner;
        }
        int Count(object owner) => (byte) ownerType.GetProperty("HeavyCount", Hidden)!.GetValue(owner)!;
        bool TrySpawn(Vector p, short vx, object? owner)
        {
            var launch = Activator.CreateInstance(launchType, new object[] { (byte) 1, p, vx })!;
            return (bool) spawn.Invoke(dispatcher, new object?[] { launch, vx < 0 ? Direction.LEFT : Direction.RIGHT, owner })!;
        }
        void Spawn(Vector p, short vx, object? owner) => Require(TrySpawn(p, vx, owner), "Heavy allocation failed.");
        Vector ClearFlightOrigin()
        {
            for (int y = 1848; y < 2016; y++)
                for (int anchor = 4776; anchor < 4896; anchor += 8)
                    if (Enumerable.Range(anchor - 40, 96).All(x => (byte) (engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0) < 0x33))
                        return new(anchor, y);
            throw new InvalidOperationException("No clear flight corridor in component scene.");
        }
        string[] Observe()
        {
            var rows = new List<string>();
            var current = Shots().Single();
            var owner = current.GetType().GetField("owner", Hidden)!.GetValue(current)!;
            var slot = (SnesObjectSlot) current.GetType().GetField("slot", Hidden)!.GetValue(current)!;
            byte timer = 0;
            for (int i = 0; i < 75; i++)
            {
                int start = cues.Count;
                if (current.Alive && !current.MarkedToRemove)
                {
                    var m = current.GetType().GetProperty("Motion", Hidden)!.GetValue(current)!;
                    timer = (byte) m.GetType().GetProperty("Timer", Hidden)!.GetValue(m)!;
                }
                BaseEngine.RunSingleFrame();
                rows.Add($"{engine.RNG.Value}:{Count(owner)}:" + string.Join(';', Shots().Select(s => $"{s.Origin}:{s.Velocity}:{s.CurrentAnimation.CurrentFrame}:{s.Visible}:{Damage(s)}")) + ":" +
                    string.Join(';', engine.Entities.OfType<X2EnemyExplosion>().Where(e => e.Alive && !e.MarkedToRemove).Select(e => $"{e.Origin}:{e.OriginalState}")) + ":" +
                    string.Join(',', cues.Skip(start).Select(s => $"{s.Source}/{s.Command}")));
            }
            Require(Count(owner) == 0, "Projectile removal failed to decrement its shared owner exactly once.");
            if (engine.UseOriginalObjectSlots)
            {
                Require(pool.TryAllocate(1_000_000, out var reused) && reused.Address == slot.Address, "Heavy slot was not released for reuse.");
                Require(pool.ReadRetainedByte(1_000_000, 0x39) == timer && pool.ReadRetainedWord(1_000_000, 0x1A) == unchecked((ushort) -640), "Heavy cleanup lost retained timer/velocity fields.");
                pool.Release(1_000_000, current.Origin);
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
    }
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
