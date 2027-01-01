using XSharp.Engine.Parity;

namespace XSharp.Engine.Demos;

internal sealed partial class X3StageTaskClock
{
    // The previous occupant ran $04:ECD5. The new arc belongs
    // to a later enemy visit and cannot run on this projectile pass.
    private static bool ArcTransfer(ushort slot, Actor old, Actor now, Scene scene) =>
        slot is >= 0x1318 and < 0x1518 && old.Enemy is { Family: 4, Phase: 4 } &&
        now.Enemy is { Family: 4, Phase: 0 or 6, Volley: 0 } && now.Age == 0 &&
        scene.Actors.TryGetValue(now.Enemy.Parent, out var body) && body.Enemy.Family == 6;

    private sealed partial class Sweep
    {
        private bool Commander(ushort page, Actor old, Actor now, byte side)
        {
            if (now.Age < 2 || old.Enemy.Phase > 2) return false;
            byte occupied = ProjectileSlots(page, out byte rotor, out byte reused);
            if (rotor is not (2 or 4) || (rotor == 4) != (now.Enemy.Phase == 4)) return false;
            var box = Box(now, side, 0xBCD3);
            if (!Scan(page, old, box) || old.Visible && Pair(page, box).Hit) return false;
            // Losing the rotor installs $3F:85F7 before the tick.
            // The new six-tick image counts down without advancing.
            Tick(page, old, now, rotor == 4);
            bool draw = Draw(page, now, now);

            var actor = old.Enemy;
            var flight = actor.Flight;
            var start = new X3CommanderState(1, 2, actor.Phase, flight.Side, actor.Stage, flight.Angle,
                flight.TurnDelay, flight.Wait, (byte)actor.Volley, old.Motion.Vx, old.Motion.Vy);
            var service = new X3CommanderServices(now.X, now.Y, after.Actors[PlayerPage].X,
                flight.Home, occupied, rotor, old.Visible, old.Visible ? false : null, 0, draw);
            var step = new X3EarthCommanderClock(page).Advance(start, service);
            if ((step.Allocated & reused) != reused) return false;
            if (step.Move is { } move)
                Move(page, old.Motion, move, ay: (byte)(move == X3MotionKind.SubtractXAddY ? 16 : 0));
            bodies += step.CpuMasterCycles;
            return true;
        }

        // $07:9BC9 runs after projectiles. Count survivors and slots
        // claimed by earlier owners. The new arcs do not run until the
        // following projectile pass. Unknown claims stay a lower bound.
        private byte ProjectileSlots(ushort owner, out byte rotor, out byte reused)
        {
            rotor = reused = 0;
            byte occupied = 0;
            for (ushort page = 0x1318; page < 0x1518; page += 64)
            {
                if (!after.Actors.TryGetValue(page, out var shot)) continue;
                if (shot.Enemy.Family == 3 && shot.Enemy.Parent == owner)
                    rotor = shot.Enemy.Phase;
                byte bit = (byte)(1 << ((page - 0x1318) / 64));
                bool had = before.Actors.TryGetValue(page, out var previous);
                if (had && previous.Owner != shot.Owner && shot.Enemy.Parent == owner)
                    reused |= bit;
                if (had && previous.Owner == shot.Owner || shot.Enemy.Parent != 0 && shot.Enemy.Parent < owner)
                    occupied |= bit;
            }
            return occupied;
        }
    }
}
