using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class BitRoomSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        int frame = 0;
        bool destroy = engine.CurrentStage == 1;
        var final = engine.Boss;
        var player = engine.Player;
        var camera = engine.Camera;
        var actor = engine.Entities.OfType<BitOfficer>().Single();
        var origin = actor.Origin;
        var entrance = engine.Entities.OfType<BossDoor>().Single(d => d.Style == BossDoorStyle.Room &&
            d.Origin.X == origin.X - 168 && d.Origin.Y >= origin.Y - 160 && d.Origin.Y < origin.Y + 96);
        var exit = engine.Entities.OfType<BossDoor>().Single(d => d.Style == BossDoorStyle.Room &&
            d.Origin.X == origin.X + 88 && d.Origin.Y >= origin.Y - 160 && d.Origin.Y < origin.Y + 96);
        Until(() => player.Alive && player.Landed && !player.InputLocked && !player.PlayerSpawning, 500, "landing");
        engine.PlayerGodMode = true;
        foreach (var id in new[] { "gravity_well", "tornado_fang", "triad_thunder", destroy ? "frost_shield" : "spinning_blade" })
            Require(engine.TryUnlockWeapon(id), "unlock " + id);
        player.Origin = entrance.Origin - (40, 6);
        player.Velocity = Vector.NULL_VECTOR;
        int left = (int)entrance.Origin.X + 8 - (int)camera.Width;
        int top = (int)origin.Y - 160;
        engine.SetCameraConstraints(entrance.Origin, Array.Empty<Vector>(),
            new CameraConstraintRequest(left, left + camera.Width, top, top + camera.Height,
                CameraConstraintEdges.Left | CameraConstraintEdges.Right | CameraConstraintEdges.Top | CameraConstraintEdges.Bottom));
        camera.FocusOn = player;
        camera.SetOrigin((left + 128, top + 128), false);
        input(Keys.RIGHT);
        Until(() => entrance.State == BossDoorState.OPENING, 90, "opening");
        input(Keys.NONE);
        Until(() => engine.BossBattle && engine.Boss == actor, 500, "admission");
        Require(exit.Locked && engine.BossIntroducing && player.InputLocked, "door lock");
        Until(() => actor.Control.Phase == BitPhase.Introduction, 210, "arrival");
        Require(actor.Visible && actor.Control.Pose == 0 && actor.Origin.X == actor.Room.X + 208, "arrival pose");
        Speak();
        Until(() => actor.Control.Fighting, 180, "start combat");
        Require(actor.Health == 32 && !engine.BossIntroducing && !player.InputLocked, "combat flags");
        foreach (var attack in new[] { BitAttack.Ring, BitAttack.Dash, BitAttack.Fireball })
            Until(() => engine.Entities.OfType<BitProjectile>().Any(p => p.Alive && p.Visible && p.Attack == attack),
                1250, attack.ToString());
        if (destroy)
        {
            // Leave the final three HP for a real $0D projectile after recovery.
            player.Hurt(actor, 29);
            Require(actor.Health == 3, "preparation hit");
            Require(engine.TrySelectWeapon(BaseEngine.FrostShieldWeaponId), "select Frost Shield");
            Until(() => !actor.Invincible && actor.Control.Phase == BitPhase.Throw, 1100, "next throw");
            player.Origin = actor.Origin + (actor.Control.Right ? 30 : -30, 8);
            input(actor.Control.Right ? Keys.LEFT : Keys.RIGHT);
            for (int i = 0; i < 2; i++) { BaseEngine.RunSingleFrame(); frame++; }
            input(Keys.SHOT);
            BaseEngine.RunSingleFrame();
            frame++;
            input(Keys.NONE);
            Until(() => actor.Control.Phase == BitPhase.Defeated, 90, "Frost Shield contact");
            Require(actor.Control.Destroyed, "destruction branch");
        }
        else player.Hurt(actor, 32);
        Until(() => actor.Control.Phase == BitPhase.Farewell, 120, "defeat");
        Speak();
        Until(() => !engine.BossBattle && !actor.Alive, 660, "release");
        Require(engine.Boss == final && !exit.Locked && !player.InputLocked &&
            engine.GameManager.Context.BitEncounter?.Result == (destroy ? X3EncounterResult.Destroyed : X3EncounterResult.Retreated) &&
            !engine.Entities.OfType<BitProjectile>().Any(p => p.Alive), "exit");
        Console.WriteLine($"Bit OK. Stage {engine.CurrentStage}, {frame} updates, all three attacks, {engine.GameManager.Context.BitEncounter.Result} and room release.");
        return 0;

        void Speak()
        {
            Until(() => engine.Entities.OfType<Dialogue>().Any(d => d.Active), 8, "speaker");
            for (int i = 0; i < 60 && engine.Entities.OfType<Dialogue>().Any(d => d.Active); i++)
            {
                input(i % 2 == 0 ? Keys.JUMP : Keys.NONE);
                BaseEngine.RunSingleFrame();
                frame++;
            }
            input(Keys.NONE);
        }
        void Until(Func<bool> done, int limit, string label)
        {
            while (!done() && limit-- > 0) { BaseEngine.RunSingleFrame(); frame++; }
            Require(done(), label);
        }
        void Require(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException($"{label} at {frame} player={player.Origin} camera={camera.LeftTop} " +
                $"bit={actor.Origin} {actor.Alive} {actor.Control.Phase} HP={actor.Health} pose={actor.Control.Pose} " +
                $"entrance={entrance.State} exit={exit.State} session={engine.GameManager.Context.BitEncounter}");
        }
    }
}
