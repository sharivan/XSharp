using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Ladder = XSharp.Enemies.X1.LadderYadder;

internal static class LadderYadderSmoke
{
    internal static int Run(BaseEngine engine)
    {
        var imported = engine.Entities.OfType<Ladder>().ToArray();
        Require(imported.Length > 0, "Imported Kuwanger map did not expose its Ladder Yadder placements.");
        Vector origin = imported[0].Origin;
        foreach (var actor in engine.Entities.OfType<Enemy>().ToArray())
        { actor.SpawnOnNear = actor.Respawnable = false; actor.Kill(); }
        engine.Player.NoClip = true; engine.Player.MakeInvincible();
        engine.Camera.FocusOn = null!; engine.NoCameraConstraints = true;
        engine.Player.Origin = origin + (96, 0); engine.Camera.SetOrigin(origin, false);
        Ladder body = engine.Entities.Create<Ladder>(new { Origin = origin, KillOnOffscreen = false }); body.Spawn();
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        int Sounds() => ((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds", hidden)!.GetValue(engine)!).Count;
        int prepared = Sounds(); var cues = new List<NativeSoundRequest>(); engine.NativeSoundRequested += cues.Add;
        for (int i = 0; i < 38; i++) Tick();
        Require(body.Origin.Y != origin.Y && body.Origin.X == origin.X, "Native ladder controller remained idle or moved off its anchor.");
        Require(body.CurrentAnimationName == "Original" && body.CurrentAnimation.CurrentFrame < 3, "Native climb did not use the original program.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true)) engine.Serialize(writer);
        string[] first = Observe(120);
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true)) engine.Deserialize(reader);
        string[] second = Observe(120);
        Require(first.SequenceEqual(second), "Ladder state/animation/velocity/RNG continuation changed after save/resume.");
        body = engine.Entities.OfType<Ladder>().Single(a => a.Alive && !a.MarkedToRemove);
        var probe = new BusterProbe(); typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe, true);
        probe.Hurt(body, 7); Require(body.Health == 2, "Native normal buster must request one HP, independent of supplied fallback damage.");
        probe.Hurt(body, 7); Require(body.Health == 1, "Second normal buster did not leave one HP.");
        int items = engine.Entities.OfType<Item>().Count();
        probe.Hurt(body, 7); Tick();
        Require(!body.Alive || body.MarkedToRemove, "Third native normal buster did not retire the three-HP actor.");
        Require(engine.Entities.OfType<Item>().Count() == items, "Ladder Yadder must not invoke a pickup-drop helper.");
        Require(cues.Count(c => c.Command == 0x23 && c.Source == typeof(Ladder).FullName) == 1, "Shared explosion cue must be queued once.");
        Require(Sounds() == prepared, "Ladder interaction loaded an unprepared sound.");
        Console.WriteLine(JsonSerializer.Serialize(new { ladderYadder = true, placements = imported.Length, nativeFrames = 9,
            saveResumeFrames = 120, normalBusterHits = 3, explosionCues = 1, drops = 0, preparedSounds = true, muted = true }));
        return 0;

        void Tick() => BaseEngine.RunSingleFrame();
        string[] Observe(int count)
        {
            var rows = new List<string>();
            for (int i = 0; i < count; i++)
            {
                Tick(); var b = engine.Entities.OfType<Ladder>().Single(a => a.Alive && !a.MarkedToRemove); var c = b.OriginalControl;
                rows.Add(JsonSerializer.Serialize(new { rng = engine.RNG.Value, x = b.Origin.X.RawValue, y = b.Origin.Y.RawValue,
                    vx = b.Velocity.X.RawValue, vy = b.Velocity.Y.RawValue, c.Phase, c.Subphase, c.TurnWait, c.HoldWait, c.ReturnWait,
                    c.Attributes, c.Upward, c.Animation.Frame, c.Animation.Flags, c.Animation.Remaining, c.Animation.ScriptAddress }));
            }
            return rows.ToArray();
        }
    }
    private sealed class BusterProbe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex => 0;
    }
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
}
