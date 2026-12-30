using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class VileFortressSmoke
{
    private sealed class Probe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X3;
        public byte NativeWeaponIndex => 0x13;
    }

    internal static int Run(BaseEngine engine, Action<Keys> input, bool destroy)
    {
        int frame = 0, ticks = 0;
        var player = engine.Player;
        var boss = engine.Entities.OfType<VileMkII>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        var exit = engine.Entities.OfType<BossDoor>().Single(d => d.Origin.X == 2296);
        engine.NativeSoundRequested += cue => { if (boss.Alive && cue.Command == 0x15) ticks++; };
        Until(() => player.Alive && player.Landed && !player.InputLocked && !player.PlayerSpawning, 500, "landing");
        // No checkpoint between the first elevator and the boss. Enter the real door from the corridor.
        player.Origin = (2000, 655);
        player.Velocity = Vector.NULL_VECTOR;
        engine.SetCameraConstraints(door.Origin, [], new CameraConstraintRequest(1792, 2048, 512, 736,
            CameraConstraintEdges.Left | CameraConstraintEdges.Right | CameraConstraintEdges.Top | CameraConstraintEdges.Bottom));
        engine.Camera.FocusOn = player;
        engine.Camera.SetOrigin((1920, 640), false);
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 90, "opening"); }
        finally { input(Keys.NONE); }
        Until(() => boss.Alive && engine.BossBattle, 500, "admission");
        Require(boss.Room == new Vector(2048, 512) && boss.Control.Fortress && exit.Locked, "room");
        Until(() => engine.Entities.OfType<X3CapsuleDialogueHUD>().Any(d => d.Alive && !d.MarkedToRemove), 120, "challenge");
        for (int i = 0; i < 1350 && boss.Control.Phase == VilePhase.Dialogue; i++)
        {
            input((i & 1) == 0 ? Keys.JUMP : Keys.NONE);
            Tick();
        }
        input(Keys.NONE);
        Until(() => !engine.BossIntroducing, 500, "HP fill");
        Require(boss.Health == 32 && ticks == 32 && !player.InputLocked, "first HP");
        engine.PlayerGodMode = true;
        Until(() => boss.Control.Phase == VilePhase.Punch, 150, "punch");
        Until(() => engine.Entities.OfType<VileMkIIShot>().Any(s => s.Alive && !s.Visible), 6, "impact");
        player.Hurt(boss, 32);
        Require(boss.Control.Phase == VilePhase.Eject && player.InputLocked, "ejection");
        Until(() => boss.Control.Phase == VilePhase.Land, 70, "land");
        Require(engine.Entities.OfType<VileArmorPart>().Count(p => p.Alive) == 2, "separate rider");
        Until(() => boss.Control.Phase == VilePhase.Jump, 180, "pilot");
        Require(ticks == 64 && boss.Health == 32 && !player.InputLocked && boss.Visible, "second HP");
        Until(() => boss.Control.Phase == VilePhase.Climb, 160, "pilot attack");
        Until(() => boss.Control.Phase == VilePhase.Idle, 350, "pilot recovery");
        if (destroy)
        {
            boss.Health = 5;
            var probe = new Probe();
            typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe, true);
            probe.Hurt(boss, 1);
        }
        else player.Hurt(boss, 32);
        Require(!boss.Blinking && boss.Control.Destroyed == destroy &&
            boss.Control.Phase == VilePhase.Retreat && player.InputLocked, "retreat");
        if (destroy)
        {
            Until(() => engine.Entities.OfType<X3CapsuleDialogueHUD>().Any(d => d.Alive && !d.MarkedToRemove), 100, "farewell");
            for (int i = 0; i < 1350 && !boss.Exploding; i++)
            {
                input((i & 1) == 0 ? Keys.JUMP : Keys.NONE);
                Tick();
            }
            input(Keys.NONE);
            Until(() => boss.Exploding, 400, "explosion");
        }
        var foreground = engine.World.ForegroundLayout;
        // The closed door covers the edited cells until OpenPassage restores the underlay.
        var readMap = foreground.GetType().GetMethod("GetUnderlyingMap",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        object? Underlay(int x, int y) => readMap.Invoke(foreground, [new Vector(x, y)]);
        foreground.SetMapLocal((2288, 544), engine.ResolveLevelMap("ForegroundTilemap", 0x11C));
        foreground.SetMapLocal((2304, 544), engine.ResolveLevelMap("ForegroundTilemap", 0));
        var panels = (from x in new[] { 2288, 2304 }
                      from y in new[] { 544, 560, 576 }
                      select (x, y, map: Underlay(x, y))).ToArray();
        int escapeCues = 0;
        engine.NativeSoundRequested += cue =>
        {
            if (cue.Action != "Vile escape") return;
            escapeCues++;
            Require(cue.Command == 0x23 && escapeCues == 1, "escape cue");
            Require(panels.All(p => Underlay(p.x, p.y) == p.map), "escape cue after foreground writes");
        };
        // $05:A953 flags, $05:A978 worker, then 30 visits before departure.
        Until(() => !boss.Alive, destroy ? 680 : 260, "departure");
        Require(escapeCues == 1, "missing escape cue");
        if (engine.GameManager != null) Require(engine.GameManager.Context.VileDestroyed == destroy, "progress");
        Require(!player.InputLocked && !engine.BossBattle && !exit.Locked, "escape");
        int release = frame;
        for (int row = 0; row < 3; row++)
        {
            var layout = engine.World.ForegroundLayout;
            Require(layout.GetMapFrom((2288, 544 + row * 16)) == engine.ResolveLevelMap("ForegroundTilemap", 0) &&
                layout.GetMapFrom((2304, 544 + row * 16)) == engine.ResolveLevelMap("ForegroundTilemap", 0x11C + 16 * row), "panels");
        }
        player.Origin = (2275, 565);
        player.Velocity = Vector.NULL_VECTOR;
        input(Keys.RIGHT);
        try { Until(() => exit.State == BossDoorState.OPENING, 100, "escape door"); }
        finally { input(Keys.NONE); }
        Until(() => !player.CrossingBossDoor && !player.InputLocked, 450, "escape crossing");
        Require(player.Origin.X > 2304 && engine.Camera.Left >= 2304 && !engine.BossBattle, "corridor");
        Console.WriteLine($"Vile fortress OK. Destroyed={destroy}. {ticks} HP ticks, punch, ejection, pilot, escape at {release}, corridor at {frame}.");
        return 0;

        void Tick() { BaseEngine.RunSingleFrame(); frame++; }
        void Until(Func<bool> condition, int limit, string name)
        {
            while (!condition() && limit-- > 0) Tick();
            Require(condition(), name);
        }
        void Require(bool result, string name)
        {
            if (!result) throw new InvalidOperationException($"{name} at {frame}, X={player.Origin}, camera={engine.Camera.LeftTop}, door={door.State}, exit={exit.Origin}, boss={boss.Origin}, phase={boss.Control.Phase}, HP={boss.Health}, ticks={ticks}.");
        }
    }
}
