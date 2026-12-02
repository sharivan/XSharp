using System.Reflection;
using System.Text;
using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;

internal static class GroundSineFallerSmoke
{
    internal static int Run(BaseEngine engine)
    {
        engine.Player.NoClip = true;
        engine.Player.MakeInvincible();
        engine.Camera.FocusOn = null!;
        foreach (var other in engine.Entities.OfType<Sprite>().Where(e => e.Alive && e is ContentEnemy or XSharp.Engine.Entities.Enemies.SineFaller).ToArray())
        {
            other.Respawnable = false;
            other.Kill();
        }
        BaseEngine.RunSingleFrame();
        var cache = typeof(BaseEngine).GetField("precachedSounds", BindingFlags.NonPublic | BindingFlags.Instance)!;
        int cached = ((System.Collections.ICollection) cache.GetValue(engine)!).Count;
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        GroundSineFaller body = engine.Entities.Create<GroundSineFaller>(new
        {
            Origin = engine.Player.Origin + (32, 3)
        });
        body.Spawn();
        int index = body.Index;
        var modes = new HashSet<byte>();
        for (int i = 0; i < 120 && body.Motion?.Phase != 6; i++)
        {
            BaseEngine.RunSingleFrame();
            Require(body.Alive && !body.MarkedToRemove, "Ground Sine Faller disappeared before settling.");
            modes.Add(body.Motion.Mode);
        }
        Require(modes.Contains(4) && modes.Contains(10) && body.Motion.Phase == 6, "Ground pursuit/floor/settling state was not reached.");
        for (int i = 0; i < 30; i++)
            BaseEngine.RunSingleFrame();
        Require(body.CurrentAnimation.CurrentFrame == 24, "The grounded actor did not use its own terminal assembly frame24.");
        Require(!cues.Any(e => e.Source == typeof(GroundSineFaller).FullName), "Ground Sine Faller invented an action cue.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
            engine.Serialize(writer);
        string[] first = Observe();
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Require(first.SequenceEqual(Observe()), "Ground actor diverged after save restore.");
        body = engine.Entities.OfType<GroundSineFaller>().Single(e => e.Index == index && e.Alive && !e.MarkedToRemove);
        engine.Player.ShootLemon();
        BaseEngine.RunSingleFrame();
        var shot = engine.Entities.OfType<BusterLemon>().Last(e => e.Alive && !e.MarkedToRemove);
        shot.Hurt(body, 1);
        Require(body.MarkedToRemove, "One native normal buster hit did not destroy the one-HP ground actor.");
        BaseEngine.RunSingleFrame();
        Require(cues.Any(e => e.Source == typeof(GroundSineFaller).FullName && e.Command == 0x23), "Native centered explosion cue was not emitted.");
        Require(((System.Collections.ICollection) cache.GetValue(engine)!).Count == cached, "Gameplay loaded an unprepared sound.");
        Console.WriteLine("Ground Sine Faller: native25-frame art, terrain pursuit/ground settling, silent actions, one-HP weapon death, explosion23, prepared audio and save/RNG continuation passed.");
        return 0;
        string[] Observe()
        {
            var rows = new List<string>();
            for (int i = 0; i < 20; i++)
            {
                BaseEngine.RunSingleFrame();
                var b = engine.Entities.OfType<GroundSineFaller>().Single(e => e.Index == index);
                rows.Add($"{engine.RNG.Value}:{b.Origin}:{b.Motion.Mode}:{b.Motion.Phase}:{b.CurrentAnimation.CurrentFrame}");
            }
            return rows.ToArray();
        }
    }
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
