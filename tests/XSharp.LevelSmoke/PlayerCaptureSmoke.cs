using System.Reflection;
using System.Text;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Menus;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class PlayerCaptureSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        foreach (var enemy in engine.Entities.OfType<Enemy>().Where(e => e.Alive).ToArray())
        {
            enemy.Respawnable = false;
            enemy.Kill();
        }
        input(Keys.NONE);
        BaseEngine.RunSingleFrame();
        var player = engine.Player;
        player.MakeInvincible();
        // A standard simulation entity owns control; no enemy module or backend-specific captor is required.
        var owner = engine.Entities.Create<Camera>(new
        {
            Width = (FixedSingle) 16,
            Height = (FixedSingle) 16
        }).Target;
        owner.NoConstraints = true;
        owner.Spawn();
        BaseEngine.RunSingleFrame();
        Require(player.TryCapture(owner), "A live independent entity could not acquire player control.");
        var point = player.Origin + (4, -2);
        Require(player.SetCapturedPose(owner, point, hidden: true, allowWeapons: true), "Captor could not set its held pose.");
        input(Keys.START);
        BaseEngine.RunSingleFrame();
        Require(engine.Paused, "Capture suppressed pause input.");
        input(Keys.NONE);
        BaseEngine.RunSingleFrame();
        if (engine.PauseMenu?.SourceGame != null)
        {
            for (int tick = 0; engine.NativePausePhase != NativePauseMenuPhase.Active && tick < 96; tick++)
                AdvanceTransition();
            Require(engine.NativePausePhase == NativePauseMenuPhase.Active, "Capture blocked pause menu entry.");
        }
        input(Keys.START);
        BaseEngine.RunSingleFrame();
        input(Keys.NONE);
        for (int tick = 0; engine.Paused && tick < 96; tick++)
            AdvanceTransition();
        Require(!engine.Paused && player.IsCaptured && player.Origin == point, "Pause/resume lost captured control.");
        BaseEngine.RunSingleFrame();
        int ownerIndex = owner.Index;
        var cache = typeof(BaseEngine).GetField("precachedSounds", BindingFlags.NonPublic | BindingFlags.Instance)!;
        int cached = ((System.Collections.ICollection) cache.GetValue(engine)!).Count;
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
            engine.Serialize(writer);
        string[] first = Observe();
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        player = engine.Player;
        Require(player.IsCaptured && player.CaptureOwner?.Index == ownerIndex, "Save restore lost the capture owner.");
        Require(first.SequenceEqual(Observe()), "Captured buster/charge/pose/RNG continuation diverged after save restore.");
        owner = (Camera) player.CaptureOwner!;
        Require(player.ReleaseCapture(owner, (0, -4)), "Captor could not release the player.");
        Require(!player.IsCaptured && player.Visible && !player.Static && player.Velocity == new Vector(0, -4), "Explicit release lost player flags or impulse.");
        Require(player.TryCapture(owner), "A released player could not be captured again.");
        player.SetCapturedPose(owner, point, true, false);
        owner.Kill();
        input(Keys.NONE);
        BaseEngine.RunSingleFrame();
        Require(!player.IsCaptured && player.Visible && !player.Static, "Removed captor stranded the player.");
        Require(((System.Collections.ICollection) cache.GetValue(engine)!).Count == cached, "Capture gameplay loaded an unprepared sound.");
        Console.WriteLine($"Player capture: owned pose/hidden input, pause/resume, stationary normal and charged buster, full save/RNG continuation, release impulse, owner-loss cleanup and prepared audio passed ({engine.PlayerBuster.Name}).");
        return 0;

        void AdvanceTransition()
        {
            BaseEngine.RunSingleFrame();
            Require(player.IsCaptured && !player.Visible && player.Origin == point,
                "Pause transition exposed or moved the held player.");
        }

        string[] Observe()
        {
            var rows = new List<string>();
            bool normalShot = false, chargedShot = false;
            int held = engine.PlayerBuster.FullChargeFrames + engine.PlayerBuster.MinimumChargeFrames + 24;
            for (int frame = 0; frame < held + 8; frame++)
            {
                input((frame < held ? Keys.SHOT : Keys.NONE) | Keys.RIGHT | Keys.JUMP);
                BaseEngine.RunSingleFrame();
                Require(player.IsCaptured && !player.Visible && player.Origin == point && player.Velocity == Vector.NULL_VECTOR,
                    "Weapon input moved or exposed the held player.");
                var weapons = engine.Entities.OfType<Weapon>().Where(w => w.Alive && !w.MarkedToRemove && w.Shooter == player).OrderBy(w => w.Index).ToArray();
                normalShot |= weapons.Any(w => w is BusterWeapon { BusterKind: PlayerWeaponKind.Lemon });
                chargedShot |= weapons.Any(w => w is BusterWeapon { BusterKind: PlayerWeaponKind.Charged });
                rows.Add($"{engine.RNG.Value}:{player.Origin}:{player.Velocity}:{player.Visible}:" +
                    string.Join(';', weapons.Select(w => $"{w.GetType().Name}:{w.Index}:{w.Origin}:{w.Velocity}:{w.CurrentAnimation?.CurrentFrame}")));
            }
            Require(normalShot && chargedShot, "The current buster profile did not shoot normally and release a full charge while captured.");
            return rows.ToArray();
        }
    }
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
