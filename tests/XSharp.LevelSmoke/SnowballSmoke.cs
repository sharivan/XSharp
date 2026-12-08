using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Snowball;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class SnowballSmoke
{
    private static (int Floor, int X) Fixture(BaseEngine engine)
    {
        var spawn = engine.CurrentCheckpoint.CharacterPos;
        return ((spawn.Y.Floor() + 64) & ~15, spawn.X.Floor() + 96);
    }

    internal static void PrepareTerrain(BaseEngine engine)
    {
        // Part of the level definition, so save reload rebuilds the same immutable
        // fixture geometry. Runtime-created map definitions are not map edits.
        var (floor, x) = Fixture(engine);
        for (int col = 0; col < x + 64; col += 16)
            for (int row = floor - 128; row <= floor + 32; row += 16)
                engine.World.ForegroundLayout.AddMap((col, row), row == floor ? CollisionData.SOLID : (CollisionData)0);
    }

    internal static int Run(BaseEngine engine)
    {
        engine.Player.NoClip = true;
        engine.Player.MakeInvincible();
        engine.Camera.FocusOn = null!;
        foreach (var actor in engine.Entities.OfType<Enemy>().ToArray())
        {
            actor.SpawnOnNear = actor.Respawnable = false;
            actor.Kill();
        }
        BaseEngine.RunSingleFrame();
        var (floor, x) = Fixture(engine);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var cache = typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int cached = ((System.Collections.ICollection)cache.GetValue(engine)!).Count;
        Snowball body = engine.Entities.Create<Snowball>(new { Origin = new Vector(x, floor - 64), KillOnOffscreen = false });
        body.Spawn();
        BaseEngine.RunSingleFrame();
        Require(body.Alive && body.Health == 4, "Snowball failed its prepared spawn.");
        bool dustSeen = false;
        int ticks = 0;
        while (body.State != SnowballState.BIG && ticks++ < 140)
        {
            BaseEngine.RunSingleFrame();
            dustSeen |= engine.Entities.OfType<SnowballDustEffect>().Any(e => e.Alive || e.Spawning);
        }
        Require(body.State == SnowballState.BIG && body.ContactDamage == 3, "Native grounded growth did not reach the large pose.");
        Require(dustSeen, "Rolling did not produce its independently animated dust.");
        Require(body.CurrentAnimation.CurrentFrameBoundingBox.Width == 40, "Large Snowball did not use its native body crop.");
        int index = body.Index;
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true)) engine.Serialize(writer);
        string[] first = Observe();
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true)) engine.Deserialize(reader);
        string[] second = Observe();
        int mismatch = Enumerable.Range(0, first.Length).FirstOrDefault(i => first[i] != second[i], -1);
        Require(mismatch < 0, mismatch < 0 ? "" : $"Snowball/helper state or RNG diverged at resumed tick {mismatch}:\nexpected {first[mismatch]}\nactual {second[mismatch]}");
        body = engine.Entities.OfType<Snowball>().Single(e => e.Index == index && e.Alive && !e.MarkedToRemove);
        int expected = body.OriginalControl.DebrisCount, draws = 0;
        engine.RNG.Advanced += CountDraw;
        body.Break();
        engine.RNG.Advanced -= CountDraw;
        var debris = engine.Entities.OfType<SnowballDebrisEffect>().Where(e => e.Alive || e.Spawning).ToArray();
        Require(debris.Length == expected && draws == expected * 3, "Breakup allocation/RNG ordering differs from the reviewed source.");
        var emittedVelocities=debris.Select(e=>e.Velocity).ToArray();
        BaseEngine.RunSingleFrame();
        for(int i=0;i<debris.Length;i++)Require(debris[i].OriginalControl.Velocity==emittedVelocities[i],"Sprite initialization discarded the emitted fragment velocity.");
        for (int tick = 1; tick < 8; tick++) BaseEngine.RunSingleFrame();
        Require(debris.Where(e => e.Alive).All(e => e.CurrentAnimation.CurrentFrameBoundingBox.Width <= 16), "Debris reused a full body frame.");
        Require(cues.Any(c => c.Command == 0x57 && c.Action == "Snowball breakup"), "Breakup did not queue native57.");
        Require(((System.Collections.ICollection)cache.GetValue(engine)!).Count == cached, "Snowball loaded an unprepared sound during gameplay.");
        Console.WriteLine(JsonSerializer.Serialize(new { snowball = true, ticksToLarge = ticks, dustSeen, debris = expected, randomDraws = draws, saveResumeFrames = 30, preparedSounds = true, muted = true }));
        return 0;

        void CountDraw(ushort before, ushort after) => draws++;
        string[] Observe()
        {
            var result = new List<string>();
            for (int tick = 0; tick < 30; tick++)
            {
                BaseEngine.RunSingleFrame();
                result.Add(engine.RNG.Value + ":" + string.Join(';', engine.Entities
                    .Where(e => e.Alive && !e.MarkedToRemove && e is Snowball or SnowballDebrisEffect or SnowballDustEffect)
                    .OrderBy(e => e.Index).Select(e => JsonSerializer.Serialize(new { e.Index, x = e.Origin.X.RawValue, y = e.Origin.Y.RawValue, e.CurrentStateID,
                        vx = e is XSharp.Engine.Entities.Sprite sprite ? sprite.Velocity.X.RawValue : 0,
                        vy = e is XSharp.Engine.Entities.Sprite vertical ? vertical.Velocity.Y.RawValue : 0,
                        visible = e is XSharp.Engine.Entities.Sprite visible ? visible.Visible : false,
                        animation = e is XSharp.Engine.Entities.Sprite animated ? animated.CurrentAnimation?.CurrentFrame : null,
                        native = e is Snowball b ? b.OriginalControl.Snapshot.ToString() : e is SnowballDebrisEffect d ? d.OriginalControl.Tick.ToString() : "dust" }))));
            }
            return result.ToArray();
        }
    }
    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
