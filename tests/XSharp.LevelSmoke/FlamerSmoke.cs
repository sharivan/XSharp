using System.Reflection;
using System.Text;
using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;

internal static class FlamerSmoke
{
    internal static int Run(BaseEngine engine)
    {
        engine.Player.NoClip = true;
        engine.Player.MakeInvincible();
        engine.Camera.FocusOn = null!;
        foreach (var other in engine.Entities.OfType<ContentEnemy>().Where(e => e.Alive).ToArray())
        {
            other.Respawnable = false;
            other.Kill();
        }
        BaseEngine.RunSingleFrame();
        var cache = typeof(BaseEngine).GetField("precachedSounds", BindingFlags.NonPublic | BindingFlags.Instance)!;
        int cached = ((System.Collections.ICollection) cache.GetValue(engine)!).Count;
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        Flamer body = engine.Entities.Create<Flamer>(new
        {
            Origin = engine.Player.Origin + (64, 0)
        });
        body.Spawn();
        int index = body.Index;
        for (int i = 0; i < 40; i++)
            BaseEngine.RunSingleFrame();
        var links = engine.Entities.OfType<FlamerFlame>().Where(e => e.Alive && !e.MarkedToRemove).ToArray();
        Require(links.Length == 4, "Flamer did not allocate all four independent links.");
        Require(links.All(e => e.CurrentAnimation.CurrentFrame is >= 4 and <= 7 && e.IgnoreShots), "A flame uses body art or accepts weapons.");
        Require(!cues.Any(e => e.Source.Contains("Flamer", StringComparison.Ordinal)), "Flamer invented a firing cue.");
        Require(body.Health == 6 && body.ContactDamage == 3, "Flamer combat stats differ from the source.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
            engine.Serialize(writer);
        string[] first = Observe();
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Require(first.SequenceEqual(Observe()), "Flamer/link continuation diverged after restoring a save state.");
        body = engine.Entities.OfType<Flamer>().Single(e => e.Index == index && e.Alive && !e.MarkedToRemove);
        engine.Player.ShootLemon();
        BaseEngine.RunSingleFrame();
        var shot = engine.Entities.OfType<BusterLemon>().Last(e => e.Alive && !e.MarkedToRemove);
        shot.Hurt(body, 1);
        Require(body.Health == 5, "Native normal buster damage did not remove one HP.");
        for (int i = 0; i < 5; i++)
            shot.Hurt(body, 1);
        Require(body.MarkedToRemove, "Lethal buster damage did not destroy Flamer.");
        for (int i = 0; i < 25; i++)
            BaseEngine.RunSingleFrame();
        Require(!engine.Entities.OfType<FlamerFlame>().Any(e => e.Alive && !e.MarkedToRemove), "Flames survived their owner's removal.");
        Require(cues.Any(e => e.Source == typeof(Flamer).FullName && e.Command == 0x11) &&
            cues.Any(e => e.Source == typeof(Flamer).FullName && e.Command == 0x23), "Common native damage/destruction cues were not emitted.");
        Require(((System.Collections.ICollection) cache.GetValue(engine)!).Count == cached, "Flamer loaded an unprepared sound during gameplay.");
        Console.WriteLine("Flamer: four own-script flame links, silent attack, native HP/buster/hit/explosion audio, owner cleanup, prepared sounds and save/RNG continuation passed.");
        return 0;
        string[] Observe()
        {
            var result = new List<string>();
            for (int i = 0; i < 30; i++)
            {
                BaseEngine.RunSingleFrame();
                result.Add(engine.RNG.Value + ":" + string.Join(';', engine.Entities.OfType<FlamerFlame>()
                    .Where(e => e.Alive && !e.MarkedToRemove).OrderBy(e => e.Index)
                    .Select(e => $"{e.Index}:{e.Origin}:{e.Motion.Mode}:{e.Motion.Wait}:{e.CurrentAnimation.CurrentFrame}")));
            }
            return result.ToArray();
        }
    }
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
