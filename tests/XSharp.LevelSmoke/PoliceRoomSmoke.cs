using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class PoliceRoomSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input, bool heavy, string file)
    {
        int frame = 0;
        bool destroy = engine.CurrentStage == 1;
        var final = engine.Boss;
        var player = engine.Player;
        var camera = engine.Camera;
        var bit = engine.Entities.OfType<BitOfficer>().Single();
        var heavyOfficer = engine.Entities.OfType<ByteOfficer>().Single();
        PoliceOfficer actor = heavy ? heavyOfficer : bit;
        var session = engine.GameManager.Context;
        var origin = actor.Origin;
        var entrance = engine.Entities.OfType<BossDoor>().Single(d => d.Style == BossDoorStyle.Room &&
            d.Origin.X == origin.X - 168 && d.Origin.Y >= origin.Y - 160 && d.Origin.Y < origin.Y + 96);
        var exit = engine.Entities.OfType<BossDoor>().Single(d => d.Style == BossDoorStyle.Room &&
            d.Origin.X == origin.X + 88 && d.Origin.Y >= origin.Y - 160 && d.Origin.Y < origin.Y + 96);
        Until(() => player.Alive && player.Landed && !player.InputLocked && !player.PlayerSpawning, 500, "landing");
        engine.PlayerGodMode = true;
        foreach (var id in new[] { "gravity_well", "tornado_fang", "triad_thunder", destroy ? "frost_shield" : "spinning_blade" })
            Require(engine.TryUnlockWeapon(id), "unlock " + id);
        if (heavy)
        {
            // Seven other weapons make admission deterministic, including unported weapons.
            foreach (var id in new[] { "acid_burst", "ray_splasher", destroy ? "spinning_blade" : "parasitic_bomb" })
                session.WeaponEnergy.Add(id, 28);
            session.BitEncounter = new(3, X3EncounterResult.Destroyed);
        }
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
        if (heavy) FightByte();
        else FightBit();
        Require(actor.Palette != null && !actor.Blinking, "indexed officer free of damage blinks during farewell");
        Speak();
        if (destroy) Until(() => actor.Exploding, 400, "destruction after farewell");
        // $07:93B0 / $3C:C933 can only release after 674 visits on destruction.
        Until(() => !engine.BossBattle && !actor.Alive, destroy ? 680 : 660, "release");
        var outcome = heavy ? session.ByteEncounter : session.BitEncounter;
        Require(engine.Boss == final && !exit.Locked && !player.InputLocked &&
            outcome?.Result == (destroy ? X3EncounterResult.Destroyed : X3EncounterResult.Retreated) &&
            !engine.Entities.Any(p => p.Alive && p is BitProjectile or ByteAttack), "exit");
        int stage = engine.CurrentStage;
        if (heavy)
        {
            Require(engine.BitDestroyed && engine.ByteDestroyed == destroy, "officer progression");
            var doppler = Path.Combine(Path.GetDirectoryName(file)!, "10.xlevel");
            engine.LoadLevel(LevelDefinition.FromFile(doppler, StageVariant.Automatic), (ushort)(destroy ? 3 : 2));
            Require(engine.Entities.OfType<PressDisposer>().Any() == destroy &&
                engine.Entities.OfType<Godkarmachine>().Any() == !destroy, "automatic Doppler I route");
        }
        Console.WriteLine($"{actor.GetType().Name} OK. Stage {stage}, {frame} updates, {outcome.Result} and room release.");
        return 0;

        void FightBit()
        {
            Until(() => bit.Control.Phase == BitPhase.Introduction, 210, "arrival");
            Require(actor.Visible && bit.Control.Pose == 0 && actor.Origin.X == actor.Room.X + 208, "arrival pose");
            Speak();
            Until(() => bit.Control.Fighting, 180, "start combat");
            Require(actor.Health == 32 && !engine.BossIntroducing && !player.InputLocked, "combat flags");
            foreach (var attack in new[] { BitAttack.Ring, BitAttack.Dash, BitAttack.Dash, BitAttack.Fireball })
            {
                Until(() => engine.Entities.OfType<BitProjectile>().Any(p => p.Alive && p.Visible && p.Attack == attack),
                    1250, attack.ToString());
                var shot = engine.Entities.OfType<BitProjectile>().First(p => p.Alive && p.Visible && p.Attack == attack);
                Require(shot.Direction == bit.Direction, "projectile facing " + attack);
                if (attack == BitAttack.Dash)
                    Until(() => !shot.Alive, 90, "end of dash flame");
            }
            if (destroy)
            {
                // Leave the final three HP for a real $0D projectile after recovery.
                player.Hurt(actor, 29);
                Require(actor.Health == 3, "preparation hit");
                Require(engine.TrySelectWeapon(BaseEngine.FrostShieldWeaponId), "select Frost Shield");
                Until(() => !actor.Invincible && bit.Control.Phase == BitPhase.Throw, 1100, "next throw");
                player.Origin = actor.Origin + (bit.Control.Right ? 30 : -30, 8);
                input(bit.Control.Right ? Keys.LEFT : Keys.RIGHT);
                for (int i = 0; i < 2; i++) { BaseEngine.RunSingleFrame(); frame++; }
                input(Keys.SHOT);
                BaseEngine.RunSingleFrame();
                frame++;
                input(Keys.NONE);
                Until(() => bit.Control.Phase == BitPhase.Defeated, 90, "Frost Shield contact");
                Require(bit.Control.Destroyed, "destruction branch");
            }
            else player.Hurt(actor, 32);
            Until(() => bit.Control.Phase == BitPhase.Farewell, 120, "defeat");
        }

        void FightByte()
        {
            var control = heavyOfficer.Control;
            Until(() => control.Phase == BytePhase.Introduction, 210, "arrival");
            Require(actor.Visible && control.Pose == 0 && actor.Origin.X == heavyOfficer.Room.X + 192, "arrival pose");
            Speak();
            Until(() => control.Fighting, 180, "start combat");
            Require(actor.Health == 32 && !engine.BossIntroducing && !player.InputLocked, "combat flags");
            Until(() => engine.Entities.OfType<ByteAttack>().Any(p => p.Alive && p.Visible && p.Attached), 150, "magnet");
            Require(engine.Entities.OfType<ByteAttack>().Single(p => p.Alive && p.Attached).Origin.X == heavyOfficer.Room.X + 8, "left wall");
            Until(() => control.Phase == BytePhase.Impact, 150, "rush to wall");
            Require(!player.IsCaptured, "god mode");
            Until(() => !engine.Entities.OfType<ByteAttack>().Any(p => p.Alive), 2, "magnet release");
            if (destroy)
            {
                player.Hurt(actor, 30);
                Require(actor.Health == 2 && engine.TrySelectWeapon(BaseEngine.TornadoFangWeaponId), "select drill");
                Until(() => !actor.Invincible && control.Phase == BytePhase.Throw, 180, "recovery");
                player.Origin = actor.Origin + (42, 23);
                input(Keys.LEFT);
                for (int i = 0; i < 2; i++) { BaseEngine.RunSingleFrame(); frame++; }
                input(Keys.SHOT);
                BaseEngine.RunSingleFrame();
                frame++;
                input(Keys.NONE);
                Until(() => control.Phase == BytePhase.Defeated, 80, "Tornado Fang contact");
                Require(control.Destroyed, "destruction branch");
            }
            else
            {
                Until(() => control.Phase == BytePhase.Windup, 240, "second rush windup");
                Require(engine.Entities.OfType<ByteAttack>().Single(p => p.Alive && p.Attached).Origin.X == heavyOfficer.Room.X + 248, "right wall");
                engine.PlayerGodMode = false;
                player.Origin = actor.Origin + (80, 23);
                player.Velocity = Vector.NULL_VECTOR;
                Until(() => control.Phase == BytePhase.Uppercut, 90, "body contact");
                Until(() => player.CaptureOwner is ByteAttack { Action: ByteAction.Lift }, 40, "uppercut");
                Until(() => !player.IsCaptured, 120, "release from throw");
                engine.PlayerGodMode = true;
                player.Hurt(actor, 32);
            }
            Until(() => control.Phase == BytePhase.Farewell, 120, "defeat");
        }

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
                $"actor={actor.Origin} {actor.Alive} {bit.Control.Phase}/{heavyOfficer.Control.Phase} HP={actor.Health} " +
                $"entrance={entrance.State} exit={exit.State} session={session.BitEncounter}/{session.ByteEncounter}");
        }
    }
}
