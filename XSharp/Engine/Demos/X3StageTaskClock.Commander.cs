using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Demos;

internal sealed partial class X3StageTaskClock
{
    // The previous occupant ran $04:ECD5 or $04:F207. The new arc belongs
    // to a later enemy visit and cannot run on this projectile pass.
    private static bool ArcTransfer(ushort slot, Actor old, Actor now, Scene scene) =>
        slot is >= 0x1318 and < 0x1518 && (old.Enemy is { Family: 4, Phase: 4 } or { Family: 9, Phase: 4, Stage: < 4 }) &&
        now.Enemy is { Family: 4, Phase: 0 or 6, Volley: 0 } && now.Age == 0 &&
        scene.Actors.TryGetValue(now.Enemy.Parent, out var body) && body.Enemy.Family == 6;

    private sealed partial class Sweep
    {
        private ushort clearedRotor;

        // $04:EB26 sees the carried weapon before the body moves.
        // $04:CC0E scans in the opposite order after the body has
        // reserved its arcs. The second contact releases the rotor.
        private bool ClearRotor(ushort weapon, X3ActorCollider shield, ushort page, Actor rotor)
        {
            if (clearedRotor != 0 || !rotor.Visible || rotor.Health != 12 ||
                !before.Actors.TryGetValue(rotor.Enemy.Parent, out var body) || body.Enemy.Family != 6 ||
                !after.Actors.TryGetValue(rotor.Enemy.Parent, out var falling) || falling.Enemy.Phase != 4 ||
                !before.Actors.TryGetValue(weapon, out var frost) || !frost.Carried ||
                !Check(page, rotor, X3WindowKind.Lifetime)) return false;
            var box = Box(rotor, (byte)(rotor.Right ? 0x6B : 0x2B), 0xD14D);
            if (Winner(page, rotor, box) != weapon) return false;
            var impact = new X3ActorPairClock(page, box, shield).Advance(Boxes, out int repeated);
            if (!new X3ActorPairClock(weapon, shield, box).Advance(Boxes, out int late).Hit) return false;
            collisions += repeated + late;
            bodies += new X3RotorClock(page, 2, 0).FrostDefeat(impact, frost.Motion.Vx, rotor.Right,
                shield.X >= box.X, carried: true).CpuMasterCycles;
            display += X3AnimationTick.MinimumCycles(page, false);
            clearedRotor = page;
            return true;
        }

        private bool RotateArc(ushort page, Actor old, Actor now, byte side)
        {
            var arc = old.Enemy;
            if (arc.Stage is not (0x80 or 0x81) || arc.ArcSegment is not byte segment ||
                now.Enemy.Phase != 6 || now.Enemy.Stage != arc.Stage ||
                !before.Actors.TryGetValue(arc.Parent, out var owner) || owner.Enemy.Family != 6 ||
                !owner.Visible || !Check(page, now, X3WindowKind.Lifetime)) return false;

            var clock = new X3EarthArcClock(page, 2, (byte)arc.Volley, old.Visible);
            var step = clock.Rotate(old.Right != now.Right, segment, owner.Motion.Vx, owner.Motion.Vy);
            int next = arc.Volley == 1 ? (segment + 1) & 3 : segment;
            if (now.Enemy.Volley != step.Timer || now.Enemy.ArcSegment != next) return false;
            // Segment zero starts with a two-tick cell. The other
            // scripts advance immediately after being installed.
            Tick(page, old, now, arc.Volley == 1 && next == 0);
            var box = arc.Stage == 0x80 ? Box(now, side, 0xD15F) : Box(now, (byte)(side | 128), 0xD173);
            if (old.Visible && TouchesPlayer(page, box) || !Draw(page, now, now)) return false;
            bodies += step.CpuMasterCycles;
            return true;
        }

        private bool Shatter(Actor old, Actor now, bool rotor, bool blastOnly = false)
        {
            if (old.Health != (blastOnly ? 5 : 0) || now.Health != old.Health || now.Visible || old.X != now.X || old.Y != now.Y)
                return false;
            var clock = new X3CommanderBreakClock(rotor, old.X, after.Actors[PlayerPage].X);
            var (pieces, blast) = clock.Advance(small, out int work, blastOnly);
            for (int i = 0; i < 40; ++i)
            {
                ulong bit = 1UL << i;
                if (((pieces | blast) & bit) == 0) continue;
                if (!after.Actors.TryGetValue((ushort)(0x1818 + 32 * i), out var effect) ||
                    (bit == blast ? effect.Owner is not X3SmallExplosionEffect :
                        effect.Enemy is not { Family: 0x2B, Stage: 9 }))
                    return false;
            }
            small |= pieces | blast;
            bodies += work;
            return true;
        }

        private bool Commander(ushort page, Actor old, Actor now, byte side)
        {
            if (old.Enemy is { Phase: 6, Flight.Wait: 0, CommanderReleasing: false } &&
                old.Health == 5 && now.Enemy.CommanderReleasing)
                return Shatter(old, now, rotor: false, blastOnly: true);
            if (old.Age >= 2 && old.Health == 0) return Shatter(old, now, rotor: false);
            if (old.Age == 0 && now.Age == 1)
                return CommanderSetup(page, old, now);
            if (now.Age < 2 || old.Enemy.Phase is not (0 or 2 or 4 or 6)) return false;
            byte occupied = ProjectileSlots(page, out byte rotor, out byte reused);
            bool ground = old.Enemy.Phase is 4 or 6;
            byte? first = null, last = null;
            bool timeout = old.Enemy is { Phase: 6, Flight.Wait: 1 };
            if (timeout)
            {
                if (rotor != 0 || old.Motion != now.Motion || now.Enemy.Flight.Wait != 0 ||
                    old.Enemy.Volley == 0 || old.Health != 5 || now.Health != 5) return false;
            }
            else if (ground)
            {
                // $07:9BA8 probes both sides of the integration. Running
                // accelerates before the first check. A landing installs
                // the run speed only after the second check.
                bool running = old.Enemy.Phase == 6;
                // The rotor retains its slot through the first fall
                // step while $04:EBD2 emits the fragments.
                if (running ? rotor != 0 || old.Enemy.Flight.Wait <= 1 : rotor is not (0 or 4)) return false;
                byte reach = (byte)(running ? 0 : 1);
                var startActor = running ? old with { Motion = old.Motion with { Vx = now.Motion.Vx } } : old;
                first = Terrain(page, old, startActor, 0xBCD3, reach);
                if (first != (running ? 4 : 0)) return false;
                var move = Move(page, startActor.Motion, X3MotionKind.SubtractBoth, ay: (byte)(running ? 0 : 64));
                if (move.X != now.Motion.X) return false;
                var moving = now with { Motion = now.Motion with { Vy = move.Vy } };
                last = Terrain(page, old, moving, 0xBCD3, reach, moving: true);
            }
            else if (rotor is not (2 or 4) || (rotor == 4) != (now.Enemy.Phase == 4)) return false;
            var box = Box(now, side, 0xBCD3);
            ushort winner = Winner(page, old, box);
            if (winner == 0 && old.Visible && TouchesPlayer(page, box)) return false;
            // Losing the rotor installs $3F:85F7 before the tick.
            // The new six-tick image counts down without advancing.
            Tick(page, old, now, rotor == 4);
            bool? draw = winner == 0 ? Draw(page, now, now) : null;

            var actor = old.Enemy;
            var flight = actor.Flight;
            var start = new X3CommanderState(1, 2, actor.Phase, flight.Side, actor.Stage, flight.Angle,
                flight.TurnDelay, flight.Wait, (byte)actor.Volley, old.Motion.Vx, old.Motion.Vy);
            var service = new X3CommanderServices(now.X, now.Y, after.Actors[PlayerPage].X,
                flight.Home, occupied, ground ? null : rotor, old.Visible, winner == 0 && old.Visible ? false : null,
                winner, draw, first, last);
            var clock = new X3EarthCommanderClock(page);
            X3CommanderStep step;
            if (winner == 0) step = clock.Advance(start, service);
            else
            {
                if (old.Health != 5 || now.Health != 0 || !before.Actors.TryGetValue(winner, out var arm) ||
                    shots[(winner - 0x10D8) / 64] is not { } shield) return false;
                var pair = new X3ActorPairClock(page, box, shield.Collider);
                var impact = pair.Advance(Boxes, out int repeated);
                collisions += repeated;
                if (shield is { Family: 0x0D, Collider.Descriptor: 0xB9F4 } &&
                    after.Actors.TryGetValue(winner, out var shot) && shot.Flight is { Routine: 6, Phase: 2 } &&
                    shot.Motion.Vx > 0 && shield.Collider.X < box.X)
                {
                    step = ground
                        ? clock.ShieldDefeat(start, service, impact, shot.Motion.Vx, now.Right, projectile: true)
                        : clock.IceDefeat(start, service, impact, shot.Motion.Vx, now.Right, projectile: true);
                }
                else if (ground && arm.Carried && shield.Family == 0x16)
                    step = clock.ShieldDefeat(start, service, impact, arm.Motion.Vx, now.Right,
                        shield.Collider.X >= box.X);
                else if (!ground && !iceHit && winner == breakingIce && shield.Family == 0x21)
                {
                    step = clock.IceDefeat(start, service, impact, arm.Motion.Vx, now.Right,
                        shield.Collider.X >= box.X);
                    iceHit = true;
                }
                else return false;
            }
            if ((step.Allocated & reused) != reused) return false;
            if (timeout)
            {
                if (step.Move != null || step.State is not { Routine: 4, Phase: 2 } ||
                    step.State.Volley != now.Enemy.Volley) return false;
            }
            else if (ground)
            {
                if (step.Move != X3MotionKind.SubtractBoth || winner == 0 && step.State.Phase != now.Enemy.Phase ||
                    step.State.Vx != now.Motion.Vx || step.State.Vy != now.Motion.Vy ||
                    step.State.Volley != now.Enemy.Volley) return false;
            }
            else if (step.Move is { } flightMove)
                Move(page, old.Motion, flightMove, ay: (byte)(flightMove == X3MotionKind.SubtractXAddY ? 16 : 0));
            bodies += step.CpuMasterCycles;
            return true;
        }

        private bool CommanderSetup(ushort page, Actor old, Actor now)
        {
            if (now.Visible || now.Health != 5 || old.X != now.X || old.Y != now.Y ||
                now.Enemy is not { Phase: 0, Volley: 8 } || now.Motion.Vx != 0 || now.Motion.Vy != 208)
                return false;
            ushort player = after.Actors[PlayerPage].X;
            byte occupied = ProjectileSlots(page, out _, out _);
            var service = new X3CommanderServices(now.X, now.Y, player, now.Y, occupied, null, false, null, null, null);
            var start = new X3CommanderState(1, 0, 0, 0, 0, now.Enemy.Flight.Angle, 0, 0, 0, 0, 0);
            var setup = new X3EarthCommanderClock(page).Advance(start, service);
            if (setup.InstalledRotor is not ushort slot || !after.Actors.TryGetValue(slot, out var rotor) ||
                rotor.Enemy.Family != 3 || rotor.Enemy.Parent != page || rotor.Visible ||
                rotor.X != now.X || rotor.Y != now.Y || rotor.Right != now.Right ||
                now.Right != ((short)(player - now.X) >= 0)) return false;
            bodies += setup.CpuMasterCycles;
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
                if (page == clearedRotor)
                {
                    occupied |= (byte)(1 << ((page - 0x1318) / 64));
                    if (before.Actors[page].Enemy.Parent == owner) rotor = 4;
                    continue;
                }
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
