using System;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Gameplay;

namespace XSharp.Engine.Demos;

internal sealed partial class X3StageTaskClock
{
    private readonly bool opening;

    private static bool Opening(BizHawkStart start)
    {
        // $E004 has yet to install the follow speed and focus rectangle.
        var ram = start.LowRam.Span;
        return start.ReadyFrames > 0 && ram[0x1E59] == 0 && ram[0x1E99] == 0x0E &&
            ram[0x1EAA] == 0 && Word(ram, 0xA09) == 0;
    }

    private void PrepareCamera()
    {
        // The ready sequence has already scrolled both planes into place.
        // Use the effective limits and requests from the preceding camera
        // pass. Region writes affect the next advancement of these limits.
        X2CameraLimits actual = before.Effective, target = before.Requested;
        state[0x1E58] = state[0x1E98] = 1;
        state[0x1E59] = 2;
        Set(state, 0x1E5D, before.Left);
        Set(state, 0x1E60, before.Top);
        Set(state, 0x1E62, 2);
        Set(state, 0x1E64, 8);
        Set(state, 0x1E66, actual.MinX);
        Set(state, 0x1E68, actual.MaxX);
        Set(state, 0x1E6A, actual.MinY);
        Set(state, 0x1E6C, actual.MaxY);
        Set(state, 0x1E6E, target.MinX);
        Set(state, 0x1E70, target.MaxX);
        Set(state, 0x1E78, target.MinY);
        Set(state, 0x1E7E, target.MaxY);
        Set(state, 0x1E80, 96);
        Set(state, 0x1E82, 128);
        Set(state, 0x1E84, 128);
        Set(state, 0x1E86, 128);
        // $E0C6 mode $0E. Ordinary follow is capped below the 16-pixel
        // background approach limit. Preserve the imported layer offsets.
        Set(state, 0x1E9D, (before.Left >> 1) + Word(state, 0x1EA2));
        Set(state, 0x1EA0, before.Top + Word(state, 0x1EA4));
    }

    private bool EligibleAir(bool armed)
    {
        if (before.Frozen || opening && (before.Effective == null || before.Requested == null) ||
            armed && (after.Orbs != before.Orbs || after.Selection != 0 || before.FullShots != after.FullShots ||
                before.FullShots != 0 && (before.Orbs != 0 || before.FullShots != 1 || before.Movement != PlayerState.WALL_JUMP)) ||
            before.Movement != after.Movement && !(armed && before.Movement == PlayerState.GOING_UP && after.Movement == PlayerState.FALL) ||
            after.Movement is not (PlayerState.FALL or PlayerState.GOING_UP or PlayerState.WALL_JUMP) ||
            before.Selection != after.Selection || game.Player.X3Followers == null ||
            !before.Actors.TryGetValue(PlayerPage, out var old) || !after.Actors.TryGetValue(PlayerPage, out var now) ||
            !old.Visible || !now.Visible || now.Image >= 128 || old.Image >= 128 || old.Health != now.Health ||
            !before.ChargingAfterDash && (before.Charge.Phase != 0 || after.Charge.Phase != 0))
            return false;
        foreach (var (slot, actor) in after.Actors)
        {
            if (slot is >= 0x10D8 and < 0x1318 && actor.Owner is not X3ArmOrbWeapon && actor.Buster.Id != 3 ||
                before.Actors.TryGetValue(slot, out var prior) && actor.Owner != prior.Owner)
                return false;
        }
        return true;
    }

    private sealed partial class Sweep
    {
        private bool Air()
        {
            var x = game.Player;
            var old = before.Actors[PlayerPage];
            var now = after.Actors[PlayerPage];
            bool jump = after.Movement == PlayerState.GOING_UP;
            bool release = before.Movement == PlayerState.GOING_UP && !jump;
            bool kick = after.Movement == PlayerState.WALL_JUMP;
            byte action = (byte)(kick ? 0x10 : jump ? 6 : 8);
            // $04:8837 sees the impulse countdown before DEC. Exclude
            // preparation, launch and the transition to ordinary jump.
            byte timer = 0;
            if (kick)
            {
                if (x.WallJumpAge < 7 || x.WallJumpAge > x.Physics.WallJumpDuration ||
                    old.Image != 43 || now.Image != 43) return false;
                timer = (byte)(x.Physics.WallJumpDuration + 2 - x.WallJumpAge);
            }
            bool earlyCharge = before.ChargingAfterDash;
            bool allowShot = before.FullShots != 0 || earlyCharge;
            if (x.PlayingX3Zero || x.MountedVehicle != null || x.Underwater || x.InputLocked ||
                (input.Held & (allowShot ? 0x800 : 0x4800)) != 0 || (input.Pressed & 0xC0B0) != 0 ||
                jump && (input.Held & 0x8000) == 0 || !earlyCharge && old.Motion.Vx != now.Motion.Vx || old.Motion.Vy == 0 || old.Right != now.Right)
                return false;
            byte facing = (byte)(now.Right ? 0x62 : 0x22);
            ushort descriptor = (ushort)(after.InterruptedDash ? 0xB418 : 0xB404);
            target = Box(now, facing, descriptor);
            if (release && (old.Motion.Vy <= 0 || now.Motion.Vy != -64 || (input.Held & 0x8000) != 0 ||
                (input.Previous & 0x8000) == 0 || old.Image != 25 || now.Image != 25)) return false;
            var entry = new X3AirActionClock(action, (byte)(input.Held >> 8 & 3), timer, (ushort)System.Math.Abs((int)old.Motion.Vx),
                old.Motion.Vx, release ? (short)0 : old.Motion.Vy, -1408, 0);
            var (vx, vy, _) = entry.Advance(out int body);
            if (release)
            {
                // $04:A680..A686 clear +01 before the equipment pass.
                rebindArmor = true;
                body += entry.JumpRelease(now.Right);
            }
            var step = Move(PlayerPage, old.Motion with { Vx = vx, Vy = vy }, X3MotionKind.SubtractBoth, ay: 64);
            // $04:C529 adds reach only when the airborne flag is clear.
            byte airborne = x.AirborneForEnemyReaction ? action : (byte)0;
            if (step != now.Motion || Terrain(PlayerPage, old, now, descriptor, airborne) != 0) return false;
            Direct(0, 8);
            Direct(0, 8);
            Direct(0, -8);
            prepass = X3PlayerPrepassClock.Ordinary(new(old.Motion.Vx, facing, 0, 0, 0, 0, 0, 0, 0, old.Y, 64,
                0, 0, 0, input.Held, input.Pressed, 0, 0), out var pre);
            // The $AA lock counts the trail records that survive a shot.
            var guard = new X3PlayerShoulderClock(release ? (byte)6 : action, after.Selection, before.ArmWeapons, (byte)(input.Held >> 8),
                (byte)input.Pressed, before.Charge.Phase, before.Charge.PaletteLevel, 0, 64, before.ArmTrails, 0, 0, 0, 0, 0, 0, 0, 0, 0);
            shoulders = guard.Selection(out _) + guard.Cursor() + guard.Fang();
            var finish = new X3PlayerTailClock(action, 0, pre.Index65, facing, 64, 0x20, 64, (byte)now.Image, 0x45);
            tail = finish.BeforePose() + finish.Return(out _);
            X3SweepServiceClock.FinishPlayer(0, now.Y, Word(state, 0x1E6A), out post);
            // $04:AB6A tests the occupied weapon slots after $AF13.
            // An active shot branches directly to the RTS.
            int prepare = before.ArmWeapons == 0 ? X3PlayerActionClock.Prepare(0, 0, out _, out _, false)
                : 670 + 342 + 234 + 158 + 206 + 248 + 3 * 46 + 266 + 142 + 30 + 22 + 42;
            if (earlyCharge)
            {
                // $04:ABD6. The first held charge checks the 20-update
                // threshold while the jump steers away from the wall.
                if (before.Command.Remaining != 0 || (input.Pressed & 0xB00) != 0 ||
                    (input.Held & 0x4000) == 0 || old.Image != 25 || now.Image != 25) return false;
                var tap = new X3PlayerTapClock(0, 0, 0, before.Charge.Counter, before.Charge.Phase, 0);
                var charge = tap.Advance(true, 0, false, null, out _, out prepare);
                if (charge.Level != after.Charge.Phase || charge.Timer != after.Charge.Counter) return false;
            }
            else if (before.ArmWeapons != 0)
            {
                if ((input.Pressed & 0xB00) != 0) return false;
                // $04:A8ED checks the previous direction then counts
                // down at $A938. Expiration also clears the parser.
                if (before.Command.Remaining != 0)
                {
                    if (before.Command.Remaining != after.Command.Remaining + 1) return false;
                    prepare += X3PlayerTapClock.CountdownCycles(after.Command.Remaining);
                }
            }
            movement = body + prepare + X3PlayerActionClock.Cleanup(0, out _);
            Tick(PlayerPage, old, now);
            return DisplayPlayer(old, now);
        }

        private bool Region(ushort page, CameraLockTrigger trigger)
        {
            var box = trigger.Hitbox;
            int commands = (trigger.MinimumX.HasValue ? 1 : 0) + (trigger.MaximumX.HasValue ? 1 : 0) +
                (trigger.MinimumY.HasValue ? 1 : 0) + (trigger.MaximumY.HasValue ? 1 : 0);
            var region = new X3CameraLockClock((ushort)box.Right.Floor(), (ushort)box.Left.Floor(),
                (ushort)box.Bottom.Floor(), (ushort)box.Top.Floor(), commands);
            var x = after.Actors[PlayerPage];
            bodies += region.Measure(x.X, x.Y, (ushort)after.Left, (ushort)after.Top, out _);
            return true;
        }

        // $39:BF8D and $03:C473 test the saved side before the
        // lifetime window. Setup and crossings may invoke transfers.
        private bool Marker(ushort page, Actor old, Actor? current)
        {
            if (state[0x1FAE] != 5 || old.Owner is not SplitterTrigger
                { Orientation: SplitterTriggerOrientation.VERTICAL, SpawnOnNear: true, SpawnOnCameraColumn: true } ||
                old.Owner is ChangeDynamicPropertyTrigger { Property: not (DynamicProperty.OBJECT_TILE or DynamicProperty.PALETTE) })
                return false;
            bool negative = (short)(after.Actors[PlayerPage].X - old.X) < 0;
            var side = negative ? SplitterTriggerDirection.BACKWARD : SplitterTriggerDirection.FORWARD;
            if (current is { } now && (old.Motion != now.Motion || now.MarkerSide != side)) return false;
            bodies += X3MarkerClock.AxisCycles(old.Owner is BackgroundScrollTrigger, old.MarkerSide == null, negative);
            if (old.MarkerSide.HasValue && old.MarkerSide != side)
            {
                // $06:A172 has four Catfish selectors, each with one
                // sixteen-word transfer. Tile changes have a different caller.
                if (old.Owner is not ChangeDynamicPropertyTrigger { Property: DynamicProperty.PALETTE } palette ||
                    (negative ? palette.Backward : palette.Forward) is < 0 or > 3) return false;
                bodies += X3MarkerClock.PaletteCycles(negative, 1);
            }
            if (Check(page, old, X3WindowKind.Lifetime) != current.HasValue) return false;
            if (!current.HasValue) bodies += X3MarkerClock.ReleaseCycles(linked: true);
            return true;
        }

        private bool Deck(ushort page, Actor old, Actor now)
        {
            if (now.Motion != old.Motion || old.Deck is not { } entry || now.Deck is not { } end ||
                entry.Advance(out int clocks) != end.Delay || !now.Visible || now.Image != 1 ||
                !Check(page, now, X3WindowKind.Ordinary) || !Check(page, now, X3WindowKind.Lifetime) ||
                Pair(page, Box(now, 0x29, 0xC1C8)).Hit) return false;
            bodies += clocks;
            if (entry.Delay == 0 && (!entry.Restricted || !entry.Returning &&
                X3VerticalLiftControl.CanStart(true, entry.Acquired, entry.Locked)))
                terrain += X3TerrainContactClock.Advance(0xCC8, state.AsSpan(0xCC8, 48), 0, Boxes, Material).CpuMasterCycles;
            Submit(0x41, now.Image, now.Y, false, false);
            return true;
        }

        private static byte Facing(Actor actor) =>
            (byte)((actor.Right ? 0x6D : 0x2D) | (actor.Owner is Sprite { UpsideDown: true } ? 128 : 0));

        private bool Spark(ushort page, Actor old, Actor now)
        {
            if (old.Age == 0 && old.Enemy is { Stage: < 4, Volley: 0 })
            {
                byte selector = old.Enemy.Stage;
                if (now.Age != 1 || old.Visible || now.Visible || now.Image != 11 ||
                    old.X != now.X || old.Y != now.Y || now.Enemy.Volley != 96 ||
                    now.Motion.Vx != ((selector & 1) == 0 ? -361 : 361) ||
                    now.Motion.Vy != ((selector & 2) == 0 ? 361 : -361)) return false;
                bodies += X3CrablasterShotClock.Setup(selector);
                display += X3AnimationStart.BaseCycles;
                return true;
            }
            var entry = new X3CrablasterShotClock(page, old.Visible, (byte)old.Enemy.Volley);
            if (entry.Timer == 0 || Move(page, old.Motion, X3MotionKind.SubtractBoth) != now.Motion)
                return false;
            Direct(0, 0);
            if ((Material(now.X, now.Y) & 15) != 0)
            {
                // $04:F126 stores four in +01 and +02 before any
                // player contact, tick, clipping or timer decrement.
                if (now.Enemy.Phase != 4 || now.Visible || now.Image != old.Image) return false;
                bodies += X3CrablasterShotClock.TerrainStop;
                return true;
            }
            if (entry.Advance(out int cost) != now.Enemy.Volley) return false;
            bodies += cost;
            if (entry.Submitted && TouchesPlayer(page, Box(now, Facing(now), 0xD1F9))) return false;
            Tick(page, old, now);
            if (Check(page, now, X3WindowKind.Ordinary) != now.Visible) return false;
            if (now.Visible) Submit(0x20, now.Image, now.Y, now.Right, now.Owner is Sprite { UpsideDown: true });
            return true;
        }

        // $07:B714 checks the current window before the receiver.
        // The setup visit left the previous submission clear.
        private static bool CrabReady(Actor old) => old.Visible || old.Age == 1 && old.Enemy.Volley == 48;

        private bool FireSparks(ushort page, Actor old)
        {
            bool ceiling = old.Owner is Sprite { UpsideDown: true };
            byte occupied = ProjectileSlots(page, out _, out _);
            int work = X3CrablasterClock.FirstVolley;
            for (byte side = 0; side < 2; side++)
            {
                int index = X3CrablasterClock.ReserveSpark(ceiling, ref occupied, ref work);
                if (index < 0) continue;
                var slot = (ushort)(0x1318 + 64 * index);
                if (!after.Actors.TryGetValue(slot, out var spark) || spark.Age != 0 ||
                    spark.Enemy.Family != 9 || spark.Enemy.Parent != page ||
                    spark.Enemy.Stage != side + (ceiling ? 2 : 0) || spark.Right != old.Right ||
                    spark.X != old.X + (side == 0 ? -16 : 16) || spark.Y != old.Y + (ceiling ? 10 : -10))
                    return false;
            }
            bodies += work;
            return true;
        }

        // $07:B714 still checks the body against X after $B85A diverts
        // the weapon scan to the ring. The shell is already gone here.
        private bool BrokenCrab(ushort page, Actor old, Actor now)
        {
            if (old.Enemy.Phase != 2 || old.Health == 0 || old.Health != now.Health ||
                old.Motion != now.Motion || now.Right != old.Right || !old.Visible ||
                now.Owner is Sprite { UpsideDown: true }) return false;
            if (!Check(page, old, X3WindowKind.Ordinary))
            {
                // $07:B714 exits before the tick and sets routine 04/02.
                bodies += 458;
                return !now.Visible && now.Enemy.Phase == 4;
            }
            if (!now.Visible || now.Enemy.Phase != 2) return false;

            int work;
            bool rebind = false;
            if (old.Enemy is { DischargeTicks: null, PatrolPause: null } &&
                now.Enemy is { DischargeTicks: 4, Stage: 0 } && now.Image == 1)
            {
                // $07:B889 advances the outgoing cell before rebinding
                // the shell-less pose and reserving four short records.
                if (old.Health != 3 || old.Image != 4) return false;
                for (int i = 0; i < 4; ++i)
                {
                    int index = System.Numerics.BitOperations.TrailingZeroCount(~small);
                    if (index >= 40 || !after.Actors.TryGetValue((ushort)(0x1818 + index * 32), out var piece) ||
                        piece.Enemy.Family != 0x2B) return false;
                    bodies += 1392 + 174 * index;
                    small |= 1UL << index;
                }
                display += X3AnimationStart.BaseCycles;
                rebind = true;
                work = 1654;
            }
            else if (old.Enemy.DischargeTicks is byte timer)
            {
                if (old.Image != 1 || now.Image != 1) return false;
                switch (old.Enemy.Stage, now.Enemy.Stage)
                {
                    case (0 or 1 or 4, _) when timer > 1 && old.Enemy.Stage == now.Enemy.Stage &&
                        now.Enemy.DischargeTicks == timer - 1:
                        work = old.Enemy.Stage == 4 ? 1212 : 1290;
                        break;
                    case (0, 1) when timer == 1 && now.Enemy.DischargeTicks == 29:
                        work = 1534;
                        break;
                    case (1, 4) when timer == 1 && now.Enemy.DischargeTicks == 29:
                        // $07:B989 searches the projectile pool after its pass.
                        byte occupied = ProjectileSlots(page, out _, out _);
                        int index = System.Numerics.BitOperations.TrailingZeroCount(~(uint)occupied);
                        if (index >= 8 || !after.Actors.TryGetValue((ushort)(0x1318 + 64 * index), out var ring) ||
                            ring.Age != 0 || ring.Enemy is not { Family: 9, Stage: 4 } || ring.Enemy.Parent != page)
                            return false;
                        work = 2546 + 174 * index;
                        break;
                    case (4, 2) when timer == 1 && now.Enemy.PatrolPause == 0:
                        work = 1578;
                        break;
                    default:
                        return false;
                }
            }
            else
            {
                if (old.Enemy.Stage != 2 || now.Enemy.Stage != 2) return false;
                switch (old.Enemy.PatrolPause, now.Enemy.PatrolPause)
                {
                    case (0, 9) when old.Image == 1 && now.Image == 1:
                        rebind = true;
                        work = 2620;
                        break;
                    case (>= 2 and <= 9, > 0) when now.Enemy.PatrolPause == old.Enemy.PatrolPause - 1 &&
                        old.Image == 1 && now.Image == 1:
                        work = 1190;
                        break;
                    case (1, 0) when old.Image == 1 && now.Image == 21:
                        sbyte x = (sbyte)(old.Right ? -24 : 24);
                        if ((Material(old.X + x, old.Y + 9) & 3) != 0 || (Material(old.X + x, old.Y + 17) & 7) == 0)
                            return false;
                        Direct(x, 9);
                        Direct(x, 17);
                        rebind = true;
                        work = 3626 + (old.Right ? 10 : 0);
                        break;
                    case (0, 0) when old.Image is >= 21 and <= 23 && now.Image is >= 21 and <= 23 &&
                        !old.Enemy.PatrolShifted && !now.Enemy.PatrolShifted:
                        work = 1308;
                        break;
                    default:
                        return false;
                }
            }
            Tick(page, old, now, rebind);
            Submit(0x20, now.Image, now.Y, now.Right, false);
            bodies += work;
            var box = Box(now, Facing(now), 0xBDC3);
            return (now.Enemy.Stage >= 2 || Scan(page, now, box)) && !TouchesPlayer(page, box);
        }

        // $04:F154 reads the body before the enemy pass. A suppressed
        // draw at $F17A keeps +$0E bit zero for the next contact check.
        private bool Ring(ushort page, Actor old, Actor now)
        {
            if (!before.Actors.TryGetValue(old.Enemy.Parent, out var parent) ||
                parent.Enemy is not { Family: 0x11, Stage: 2 or 4 } ||
                now.X != parent.X || now.Y != parent.Y || now.Health != 8 || now.Age != old.Age + 1 ||
                now.Owner is Sprite { UpsideDown: true }) return false;
            if (parent.Enemy.Phase == 4)
            {
                // $04:F196 defers the release until the next projectile pass.
                bodies += 764;
                return !now.Visible && now.Enemy.Phase == 4;
            }
            if (now.Enemy.Phase == 4) return false;
            if (old.Age == 0)
            {
                bodies += 2218;
                return !now.Visible && now.Image == 31;
            }
            if (old.Health != 8 || old.Image is not (30 or 31) || now.Image is not (30 or 31)) return false;
            bool first = old.Age == 1;
            var box = Box(now, Facing(now), 0xD203);
            if (!first && TouchesPlayer(page, box) || !Scan(page, old with { Visible = !first }, box)) return false;
            if (!old.RingStage.HasValue) return false;
            bodies += (first ? 1578 : 1824) + (old.RingStage == parent.Enemy.Stage ? 0 : 24);
            Tick(page, old, now);
            if (old.Image == 30 && now.Image == 31) display += X3AnimationTick.LoopCycles(page);
            if ((state[0x9CC] & 3) == 3)
            {
                bodies += 1338;
                return !now.Visible && now.Image == 31;
            }
            if (Check(page, now, X3WindowKind.Ordinary) != now.Visible) return false;
            if (now.Visible) Submit(0x20, now.Image, now.Y, now.Right, false);
            return true;
        }

        private bool IntactCrab(ushort page, Actor old, Actor now)
        {
            bool defeated = now.Enemy.Phase == 4;
            bool cracking = !defeated && now.Health == 3 && breakingIce != 0;
            if (defeated && !now.Visible && old.Health == 12 && now.Health == 12 &&
                old.Visible && old.Motion == now.Motion && old.Image == now.Image)
            {
                // $07:B71E branches directly to $B753 on a window exit.
                if (Check(page, old, X3WindowKind.Ordinary)) return false;
                bodies += 228 + 52 + 134 + 44;
                return true;
            }
            if (old.Enemy.Phase != 2 || old.Health != 12 || !cracking && now.Health != (defeated ? 0 : 12) ||
                !CrabReady(old) || !now.Visible || !Check(page, old, X3WindowKind.Ordinary)) return false;
            var destination = old.Motion;
            bool start = false;
            // $07:B817 exits the second volley before the walk
            // marker at $B766. $B786 checks terrain only on expiry.
            int countdown;
            switch (old.Enemy.PatrolPause, now.Enemy.PatrolPause)
            {
                case (null, null) when old.Enemy.Volley > 1 && now.Enemy.Volley == old.Enemy.Volley - 1:
                    countdown = 330;
                    break;
                case (null, null) when old.Enemy is { Volley: 1, Stage: 0 } &&
                    now.Enemy.Volley == 48 && (defeated || now.Enemy.Stage == 1):
                    if (!FireSparks(page, old)) return false;
                    countdown = 330;
                    break;
                case (null, 0) when old.Enemy is { Volley: 1, Stage: 1 }:
                    countdown = 330 + 106;
                    break;
                case (1, null) when old.Enemy.PatrolSteps == 7 && now.Enemy.PatrolSteps == 0 &&
                    now.Enemy.Volley == 1 && old.Right != now.Right && now.Image == 0:
                    // $07:B924 returns before either terrain read. The
                    // next volley is primed without changing the anchor.
                    countdown = 770;
                    break;
                case (1, 0) when now.Image == 2 && now.Right == old.Right:
                    // $07:B8F6 tests clearance, then support, before
                    // binding the first stride after the ordinary tick.
                    if (now.Owner is Sprite { UpsideDown: true }) return false;
                    sbyte x = (sbyte)(old.Right ? -24 : 24);
                    if ((Material(old.X + x, old.Y + 9) & 3) != 0 ||
                        (Material(old.X + x, old.Y + 17) & 7) == 0) return false;
                    Direct(x, 9);
                    Direct(x, 17);
                    countdown = 1582 + (old.Right ? 10 : 0);
                    display += X3AnimationStart.BaseCycles;
                    start = true;
                    break;
                case (0, null) when cracking && now.Image == 4 && now.Right == old.Right:
                case (0, 0) when now.Image is >= 2 and <= 9 && now.Right == old.Right:
                    // $07:B8C4 reads +$35 after the animation tick.
                    // The two marked cells each move once. On their
                    // penultimate tick $B8EE clears the latch again.
                    if (old.Enemy.PatrolShifted)
                        countdown = now.Enemy.PatrolShifted ? 430 : 454;
                    else if (now.Enemy.PatrolShifted)
                    {
                        if (now.Image is not (6 or 7)) return false;
                        int dx = old.Right ? -2 : 2;
                        destination = destination with { X = (destination.X + dx * 256) & 0xFFFFFF };
                        countdown = 784 + (old.Right ? 54 : 0);
                    }
                    else countdown = 426;
                    break;
                case (0, 9) when now.Image == 0:
                    countdown = 576;
                    display += X3AnimationStart.BaseCycles;
                    break;
                case (>= 2 and <= 9, > 0) when now.Enemy.PatrolPause == old.Enemy.PatrolPause - 1 && now.Image == 0:
                    countdown = 308;
                    break;
                default:
                    return false;
            }
            if (now.Motion != destination) return false;
            var box = Box(now, Facing(now), 0xBDC3);
            Tick(page, old, now, start);
            bodies += 228 + 108 + countdown;
            Submit(0x20, now.Image, now.Y, now.Right, now.Owner is Sprite { UpsideDown: true });
            if (cracking) return CrackShell(page, old, now, box);
            if (defeated) return ShieldStrike(page, old, now, box);
            if (!Scan(page, now, box) || TouchesPlayer(page, box)) return false;
            bodies += 434 + 190;
            return true;
        }

        private bool CrackShell(ushort page, Actor old, Actor now, X3ActorCollider box)
        {
            // $07:B733 selects phase 08 while the receiver is still alive.
            // The preceding patrol tick remains visible until $B889.
            if (iceHit || old.Enemy.PatrolPause != 0 || now.Right ||
                Winner(page, old, box) != breakingIce || shots[(breakingIce - 0x10D8) / 64] is not { Family: 0x21 } shot ||
                !before.Actors.TryGetValue(breakingIce, out var ice) || ice.Motion.Vx <= 0) return false;
            var pair = new X3ActorPairClock(page, box, shot.Collider);
            var impact = pair.Advance(Boxes, out int cost);
            // $04:D794 adjusts the horizontal point. $D81A copies Y.
            if (!impact.Hit || impact.OverlapX is not (>= -11 and < 0) || impact.OverlapY is not > 7) return false;
            collisions += cost;
            // $04:CEDC through the return to $B731, excluding the
            // repeated pair. Then the shell transition and both returns.
            bodies += 4354 + 294;

            // The surviving receiver sends $21 through $01:BD19. Reserve
            // one impact, leaving the existing ice fragments alone.
            int index = System.Numerics.BitOperations.TrailingZeroCount(~small);
            if (index >= 40) return false;
            iceImpact = (ushort)(0x1818 + 32 * index);
            if (!after.Actors.TryGetValue(iceImpact, out var effect) || effect.Owner is not X3WeaponImpact)
                return false;
            small |= 1UL << index;
            bodies += 76 + 1056 + 174 * index;
            iceHit = true;
            return true;
        }

        private bool PlacedHealth(ushort page, Actor old, Actor now)
        {
            // $01:D6BD. A placed item on support keeps its countdown.
            // Only the deployed large type uses this dispatch cost.
            const ushort shape = 0xD4D5;
            if (old.Support < 2 || now.Support < 2 || old.Motion != now.Motion ||
                !Check(page, old, X3WindowKind.Lifetime)) return false;
            Draw(page, now, now);
            if (Terrain(page, old, now, shape) != 4 || Pair(page, Box(now, 0x24, shape)).Hit) return false;
            if (old.Image is < 0 or > 7 || now.Image != ((old.Image + 1) & 7)) return false;
            bodies += 154 + 402 + 330 + 282 + 188 + 400;
            // Each pair of atlas frames is a single two-visit cell.
            // Frame six finishes the marker and jumps back to image three.
            display += X3AnimationTick.MinimumCycles(page, (old.Image & 1) == 0);
            if (old.Image == 6) display += X3AnimationTick.LoopCycles(page);
            return true;
        }

        private bool Missile(ushort page, Actor old, Actor now, byte side)
        {
            int age = now.Enemy.Volley;
            if (old.Enemy.Phase != 2 || now.Enemy.Phase != 2 || age != old.Enemy.Volley + 1 ||
                old.Health != 1 || now.Health != 1 || !now.Visible || old.Right != now.Right ||
                !Check(page, now, X3WindowKind.Ordinary)) return false;

            // $04:F6D5 moves before steering. The newly selected vertical
            // speed is first used on the following visit.
            const ushort shape = 0xD231;
            var moved = Move(page, old.Motion, X3MotionKind.SubtractBoth);
            if (moved != now.Motion with { Vy = moved.Vy } ||
                Terrain(page, old, now with { Motion = moved }, shape, reach: 1) != 0) return false;
            int? puff = null;
            if (age % 5 == 0)
            {
                int index = System.Numerics.BitOperations.TrailingZeroCount(~small);
                if (index >= 40 || !after.Actors.TryGetValue((ushort)(0x1818 + 32 * index), out var trail) ||
                    trail.Enemy is not { Family: 0x10, Phase: 16, Volley: 1 } ||
                    trail.X != now.X + (now.Right ? -11 : 10)) return false;
                small |= 1UL << index;
                puff = index;
            }
            var shot = new X3GunnerFlightClock(age, now.Right, moved.Vx, moved.Vy, old.Enemy.Stage != 0);
            bodies += shot.Measure(now.X, now.Y, target.X, target.Y, puff);
            var box = Box(now, side, shape);
            if (!Scan(page, now, box) || Pair(page, box).Hit) return false;
            Tick(page, old, now);
            if (old.Image == 20 && now.Image == 19) display += X3AnimationTick.LoopCycles(page);
            Submit(0x2A, now.Image, now.Y, now.Right, false);
            return true;
        }

        private bool Exhaust(ushort page, Actor old, Actor now, bool had)
        {
            // $02:F263. The new record inherits both fractions. The
            // late dispatcher moves it up on its first update too.
            if (now.Enemy.Volley != (had ? old.Enemy.Volley : 0) + 1 ||
                now.Motion.Vx != 0 || now.Motion.Vy != 0x50) return false;
            var start = had ? old.Motion : now.Motion with { Y = (now.Motion.Y + 0x50) & 0xFFFFFF };
            if (Move(page, start, X3MotionKind.VelocityOnly) != now.Motion) return false;
            bodies += 242 + 62 + 32;
            Tick(page, old, now, !had);
            Draw(page, now, now);
            return true;
        }

        private bool Gunner(ushort page, Actor old, Actor now)
        {
            // The outer retirement margin keeps the sprite alive
            // after the inner submission window closes.
            if (now.Owner is not IX3WeaponTarget actor) return false;
            now = now with { Visible = actor.Submitted };
            var entry = new X3HeadGunnerIdleClock(page, old.X, target.X, old.Right, true,
                old.Enemy.Phase, (byte)old.Enemy.Volley);
            if (entry.Advance(out int cost) != now.Enemy.Volley || old.Motion != now.Motion ||
                Check(page, now, X3WindowKind.Ordinary) != now.Visible ||
                !Check(page, now, X3WindowKind.Lifetime)) return false;
            var box = Box(now, (byte)(now.Right ? 0x6B : 0x2B), 0xC0A9);
            if (!Scan(page, now, box with { Descriptor = 0xC095 }) || !Scan(page, now, box) ||
                now.Visible && TouchesPlayer(page, box)) return false;
            // $04:CB3C skips the player pair after leaving the window.
            bodies += cost - (now.Visible ? 0 : 246);
            Tick(page, old, now);
            if (now.Visible) Submit(0x2A, now.Image, now.Y, now.Right, false);
            return true;
        }
    }
}
