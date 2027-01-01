using System;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Demos;

internal sealed partial class X3StageTaskClock
{
    private sealed partial class Sweep
    {
        private bool Player()
        {
            var x = game.Player;
            var old = before.Actors[PlayerPage];
            var now = after.Actors[PlayerPage];
            var charge = before.Charge;
            bool rise = after.Movement is PlayerState.JUMP or PlayerState.GOING_UP;
            bool beginAirDash = !before.HorizontalAirDash && after.HorizontalAirDash;
            bool airDash = before.HorizontalAirDash || beginAirDash;
            bool dashExpiry = airDash && x.ArmorAirDashAction == 0x56;
            bool airRecovery = before.AirRecovery.HasValue;
            bool firstRecovery = before.AirRecovery == 8;
            bool expired = before.AirRecovery == 1;
            bool steering = (input.Held & 0x300) != 0;
            bool exitRecovery = airRecovery && (expired || steering);
            bool touch = before.Movement == PlayerState.FALL && after.Movement is PlayerState.LAND or PlayerState.WALK;
            bool landing = touch || before.Movement == PlayerState.LAND;
            bool recoilIdle = before.Movement == PlayerState.STAND && old.Image == 51;
            if (recoilIdle && (before.Protection != 60 || now.Image != 0 || after.Ticks != 80)) return false;
            bool landedIdle = recoilIdle || before.Movement == PlayerState.STAND && old.Image is 29 or 38;
            bool landingWalk = landing && after.Movement == PlayerState.WALK;
            if ((landing || landedIdle) && (airDash || airRecovery || old.Right != now.Right ||
                old.Motion.Vy >= 0 || old.Motion.Y != now.Motion.Y || (input.Pressed & 0xC080) != 0 ||
                !recoilIdle && steering != landingWalk)) return false;
            if (landingWalk)
            {
                int speed = x.Physics.WalkingSpeed.RawValue >> 8;
                if (now.Motion.Vy != 0 || now.Motion.Vx != (now.Right ? speed : -speed) ||
                    now.Image != (after.Shooting ? 13 : 3) || after.Ticks != (before.Shooting ? 2 : 1)) return false;
            }
            else if (landing && (old.Motion != now.Motion || now.Motion.Vx != 0)) return false;
            bool enterRecoil = after.Movement == PlayerState.TAKING_DAMAGE && before.Movement != after.Movement;
            if (enterRecoil != before.PendingRecoil) return false;
            bool fall = !enterRecoil && !touch && !airDash && !airRecovery && before.Movement == PlayerState.FALL;
            bool carried = before.Actors.Values.Any(a => a.Carried);
            createShield = !before.Actors.ContainsKey(0x10D8) &&
                after.Actors.TryGetValue(0x10D8, out var newShot) && newShot.Carried;
            if (createShield && (before.Selection != 14 || after.Selection != 14 || carried ||
                before.Shooting || !after.Shooting || before.Command.Remaining != 0 ||
                before.ArmWeapons != 0 || after.Charge.Phase != 0 || (input.Held & 0x4000) != 0 ||
                charge.SaberStored != 0 || charge.PaletteLevel != 1 ||
                (charge.Phase, charge.FirstStored, charge.SecondStored) is not ((8, 1, 1) or (10, 2, 2)) ||
                !((before.Movement == PlayerState.WALK && after.Movement == PlayerState.WALK &&
                    old.Image is >= 3 and <= 12 && now.Image == old.Image + 10) ||
                  (before.Movement == PlayerState.DASH && after.Movement is PlayerState.DASH or PlayerState.POST_DASH &&
                    old.Image == 56 && now.Image == 59) ||
                  (rise && old.Image == 24 && now.Image == 33)))) return false;
            bool neutralRise = rise && now.Image is >= 23 and <= 25 &&
                (!carried && !before.Shooting && !after.Shooting || before.Actors.Values.Any(a => a.Carried && a.WaitingForIce));
            bool fromDash = rise && before.Movement is PlayerState.DASH or PlayerState.PRE_DASH;
            bool fromIdle = rise && before.Movement == PlayerState.STAND;
            bool fromWalk = rise && before.Movement == PlayerState.WALK;
            bool takeoff = fromDash || fromIdle || fromWalk;
            bool dashJump = (fromIdle || fromWalk) && (input.Pressed & 0x8080) == 0x8080;
            bool idle = before.Movement == PlayerState.STAND && !fromIdle && !landedIdle;
            bool walkStop = before.Movement == PlayerState.WALK && after.Movement == PlayerState.STAND;
            bool idleSetup = idle && old.Motion.Vx != 0 && after.Movement == PlayerState.STAND;
            bool resumeWalk = idle && after.Movement == PlayerState.WALK;
            bool walkRequest = resumeWalk || idle && after.Movement == PlayerState.PRE_WALK;
            bool stopOnEntry = walkStop && old.Image is 81 or 57 && now.Image is 3 or 13;
            bool armRecovery = before.IdleOrbit && old.Image is 84 or 85;
            bool volley = before.StartsOrbit(after);
            bool windup = idle && before.Selection == 0 && before.ArmWeapons == 0 &&
                after.Arm is { Active: true, Selector: 48, Air: false, Buffered: false, Emitted: false };
            bool armedIdle = idle && old.Image is 49 or 50;
            bool refill = before.Resuming;
            if (refill && (before.Movement, after.Movement) is not
                ((PlayerState.WALK, PlayerState.WALK) or (PlayerState.JUMP, PlayerState.FALL) or
                 (PlayerState.DASH, PlayerState.DASH or PlayerState.POST_DASH))) return false;
            bool press = (input.Pressed & 0x4000) != 0;
            bool second = before.Actors.ContainsKey(0x10D8);
            bool fullSlots = second && before.Actors.ContainsKey(0x1118);
            bool waitingDash = press && carried && after.Movement == PlayerState.DASH &&
                before.Movement is PlayerState.PRE_DASH or PlayerState.DASH;
            bool launch = press && !fullSlots && !waitingDash;
            if (press)
            {
                if (before.Selection != 14 || charge.Phase != 0) return false;
                if (carried)
                {
                    // $AE4D checks secondary stock, but +$7D still blocks
                    // charge. The waiting parent can own the only slot.
                    if (!(waitingDash || fullSlots && idle) || after.Charge.Phase != 0 ||
                        !before.Actors.Values.Any(a => a.Carried && a.WaitingForIce) ||
                        fullSlots && !before.Actors.Values.Any(a => a.Owner is X3FrostShieldWeapon { Detached: true }))
                        return false;
                }
                else if (after.Charge.Phase != 2) return false;
                if (launch)
                {
                    ushort slot = (ushort)(second ? 0x1118 : 0x10D8);
                    if (!after.Shooting || before.Command.Remaining != 0 ||
                        !after.Actors.TryGetValue(slot, out var shot) ||
                        shot.Owner is not X3FrostShieldWeapon { Charged: false } ||
                        (before.Movement, after.Movement, old.Image, now.Image) is not
                            ((PlayerState.STAND, PlayerState.STAND, 0 or 50, 49) or
                             (PlayerState.POST_DASH, PlayerState.POST_DASH, 56, 57))) return false;
                }
                else if (waitingDash)
                {
                    if (before.Shooting || after.Shooting || old.Image != 55 || now.Image is not (55 or 56)) return false;
                }
                else if (before.Movement != after.Movement || before.Shooting != after.Shooting ||
                    before.Movement is not (PlayerState.WALK or PlayerState.PRE_WALK or PlayerState.STAND))
                    return false;
            }
            if (walkStop || idleSetup)
            {
                if (old.Right != now.Right || (old.Motion with { Vx = now.Motion.Vx }) != now.Motion ||
                    (input.Held & 0x0F00) != 0 || (input.Pressed & 0x80) != 0) return false;
                if (walkStop)
                {
                    int speed = x.Physics.WalkingSpeed.RawValue >> 8;
                    if (after.WalkingResume != x.Physics.WalkingSpeedPreservationFrames ||
                        now.Motion.Vx != (now.Right ? speed : -speed)) return false;
                    if (!stopOnEntry && (old.Motion.Vx != now.Motion.Vx || old.Image is < 3 or > 22 ||
                        now.Image != old.Image || before.Ticks != after.Ticks)) return false;
                }
                else if (now.Motion.Vx != 0 || now.Image is not (0 or 49) ||
                    old.Image is not (>= 3 and <= 22 or 54 or 57)) return false;
            }
            else if (idle)
            {
                if (walkRequest && (resumeWalk != (before.WalkingResume > 1) ||
                    resumeWalk && (old.Image != now.Image || before.Ticks != after.Ticks))) return false;
                if (!walkRequest && old.Right != now.Right || old.Motion != now.Motion || old.Motion.Vx != 0 ||
                    (input.Held & 0x0F80) != (walkRequest ? now.Right ? 0x100 : 0x200 : 0)) return false;
                if (armedIdle)
                {
                    if (before.Ticks is not > 0 || (old.Image, now.Image) is not
                        ((49, 49) or (49, 50) or (50, 50) or (50, 0)) && !launch) return false;
                }
                // +$7D can still hold one or two slots after +$50 expires.
                // $AB6A skips charging, but $A617 ticks the neutral strip.
                else if (!armRecovery && !windup && !volley && !launch && (old.Image is < 0 or > 2 || now.Image is < 0 or > 2 ||
                    !walkRequest && carried && !before.Actors.Values.Any(a => a.Carried && a.IceWaitPhase.HasValue))) return false;
            }
            bool enterFall = before.Movement is PlayerState.JUMP or PlayerState.GOING_UP &&
                after.Movement == PlayerState.FALL;
            bool hurt = before.Movement == PlayerState.TAKING_DAMAGE;
            if (enterRecoil && (old.Motion.Vx != 0 || now.Motion.Vx != -138 || now.Motion.Vy != 512 ||
                now.Motion.X != old.Motion.X || now.Motion.Y != old.Motion.Y || !now.Right ||
                x.X3RecoilPresentation is not { Index: 0, Image: 51, Ticks: 4 } ||
                before.Protection != 0 || after.Protection != 0 || !carried)) return false;
            bool groundedRecoil = hurt && old.Motion.Vy < 0 && Material(old.X, old.Y + 17) == 0x3B;
            bool leaveRecoil = hurt && after.Movement != PlayerState.TAKING_DAMAGE;
            if (leaveRecoil && (after.Protection != 60 || old.Motion != now.Motion ||
                old.Image != 51 || before.Ticks != 4 || after.Ticks != 4 ||
                (groundedRecoil ? after.Movement != PlayerState.STAND || now.Image != 51 :
                    after.Movement != PlayerState.FALL || now.Image != 25))) return false;
            if (hurt && (old.Right != now.Right || old.Motion.Vx != now.Motion.Vx || before.Protection != 0 ||
                old.Motion.Vy <= -1408 || !leaveRecoil && now.Motion.Vy != (groundedRecoil ? 0 : old.Motion.Vy) - 64 || old.Image is < 51 or > 53 ||
                before.Ticks is not > 0 || !carried || charge.Phase != 0 || after.Charge.Phase != 0))
                return false;
            bool airborne = enterRecoil || rise || enterFall || fall || airDash || airRecovery || hurt;
            if (airRecovery && (before.Movement != PlayerState.FALL || after.Movement != PlayerState.FALL ||
                !carried || old.Right != now.Right || now.Motion.Vx != 0 ||
                old.Image != (firstRecovery ? 59 : 57) || now.Image != 57 ||
                (input.Held & 0x4880) != 0x80 || before.AirRecovery is < 1 or > 8 ||
                (exitRecovery ? after.AirRecovery.HasValue : after.AirRecovery != before.AirRecovery - 1) ||
                now.Motion.Vy != (firstRecovery ? 0 : old.Motion.Vy) - (exitRecovery ? 0 : 64)))
                return false;
            if (airDash && (before.Movement != PlayerState.FALL || after.Movement != PlayerState.FALL ||
                !after.HorizontalAirDash && !dashExpiry || old.Right != now.Right ||
                (beginAirDash
                    ? (input.Pressed & 0x80) == 0 || old.Image is not (34 or 35) || now.Image != 57 ||
                      !carried || !before.Shooting || !after.Shooting || now.Motion.Vy != -64 ||
                      now.Motion.Vx != (now.Right ? 1 : -1) * (x.Physics.DashSpeed.RawValue >> 8)
                    : old.Motion.Vx != now.Motion.Vx || old.Motion.Vy != now.Motion.Vy || old.Image is < 57 or > 59) ||
                now.Image is < 57 or > 59 ||
                (input.Held & 0x4880) != 0x80 || (input.Held & (now.Right ? 0x200 : 0x100)) != 0 ||
                !before.Actors.Values.Any(a => a.Owner is X3FrostShieldWeapon) ||
                charge.Phase != 0 || after.Charge.Phase != 0 || dashExpiry != (x.ArmorAirDashState.Timer == 255)))
                return false;
            bool coast = (fall || airRecovery || rise || enterFall) && now.Motion.Vx == 0 && !steering;
            bool neutralFall = fall && old.Image is >= 25 and <= 27 && now.Image is >= 25 and <= 27;
            bool restoreFall = fall && old.Image == 36 && now.Image == 27 && carried &&
                before.Shooting && !after.Shooting && before.Ticks > 1 && after.Ticks == before.Ticks - 1;
            bool resumeFall = fall && old.Image == 57 && now.Image == 27 && old.Motion.Vx == 0;
            // $04:848E consumes the previous head contact. The rise
            // image and the positive native speed survive the request.
            bool ceiling = (enterFall || fall) && old.Image == 23 && old.Motion.Vy > 0 &&
                !before.Shooting && !after.Shooting && Material(old.X, old.Y - 19) == 0x3B;
            bool ceilingRequest = enterFall && ceiling;
            bool ceilingSetup = fall && ceiling;
            if (ceiling && (old.Right != now.Right || old.Motion.Vx != now.Motion.Vx ||
                (input.Held & 0x8800) != 0x8000 || (ceilingRequest
                    ? old.Motion != now.Motion || old.Image != now.Image || before.Ticks != after.Ticks
                    : now.Motion.Vy != -64 || now.Image != 25 || after.Ticks != 3))) return false;
            // The center has passed the ledge while the rear probe
            // can still support a rightward dash. $8A81 reads the
            // previous contact before the next terrain sweep.
            bool offCenter = old.Image == 56 && old.Right && Material(old.X, old.Y + 17) == 0;
            bool edgeStep = offCenter && before.Movement == PlayerState.DASH && after.Movement == PlayerState.DASH &&
                Material(old.X - 6, old.Y + 17) == 0x3B;
            bool edgeRequest = before.Movement == PlayerState.DASH && after.Movement == PlayerState.FALL;
            bool edgeSetup = fall && old.Image == 56;
            if ((edgeRequest || edgeSetup) && (!offCenter || Material(old.X - 6, old.Y + 17) != 0 ||
                !now.Right || before.Shooting || after.Shooting || (input.Held & 0x0B80) != 0x180 ||
                old.Motion.Vy != 0 || old.Motion.Vx != (x.Physics.DashSpeed.RawValue >> 8) ||
                (edgeRequest ? old.Motion != now.Motion || now.Image != 56 || before.Ticks != after.Ticks :
                    now.Motion.Vy != -64 || now.Image != 25 || after.Ticks != 3))) return false;
            bool deferredFall = edgeSetup || ceilingSetup;
            bool steerFromRest = fall && old.Motion.Vx == 0 && steering && (input.Held & 0x80) != 0;
            if (fall && !deferredFall)
            {
                if (!steerFromRest && old.Right != now.Right || old.Motion.Vy > 0 || old.Motion.Vy < -1408 ||
                    now.Motion.Vy != old.Motion.Vy - 64 || (input.Held & 0x800) != 0)
                    return false;
                if (resumeFall)
                {
                    if (!carried || !before.Shooting || after.Ticks != 3) return false;
                }
                else if (old.Motion.Vy == 0 || !coast && !steerFromRest && old.Motion.Vx != now.Motion.Vx ||
                    !restoreFall && (neutralFall ? before.Shooting != after.Shooting :
                        !carried || old.Image is < 34 or > 36 || now.Image is < 34 or > 36))
                    return false;
            }
            bool pastApex = enterFall && old.Motion.Vy < 0;
            bool neutralEntry = enterFall && old.Image is 24 or 25 && now.Image == 25 && !before.Shooting;
            if (enterFall && !ceilingRequest)
            {
                if (now.Motion.Vy != -64 || after.Ticks != 3 ||
                    !neutralEntry && (!carried || old.Image is < 32 or > 34 || now.Image != 34) ||
                    !steering && now.Right != old.Right || (input.Held & 0x800) != 0 ||
                    !pastApex && (old.Motion.Vy == 0 || (input.Held & 0x8000) != 0 ||
                        !refill && (input.Previous & 0x8000) == 0)) return false;
            }
            int jumpSpeed = x.Physics.JumpSpeed.RawValue >> 8;
            bool verticalRise = rise && !takeoff && old.Motion.Vx == 0 && old.Image is 49 or 50 &&
                !steering && (input.Held & 0x80) == 0 && now.Image == 32;
            bool firstRise = verticalRise || fromWalk && !dashJump ||
                rise && !takeoff && old.Motion.Vx == 0 && old.Image is >= 54 and <= 59;
            if (takeoff && (old.Right != now.Right || old.Motion.Vy != 0 ||
                (input.Pressed & 0x8080) != (dashJump ? 0x8080 : 0x8000) || (input.Held & 0x8800) != 0x8000 ||
                now.Motion.Vy != jumpSpeed - (fromWalk && !dashJump ? 64 : 0))) return false;
            // $04:8A29 installs the dash cell before $A70A tests +$55.
            if (dashJump && (!now.Right || now.Motion.Vx != 0 || (input.Held & 0x80) == 0 ||
                now.Image != (before.Shooting ? 57 : 54) || after.Ticks != 2)) return false;
            if (fromDash && (old.Image != now.Image || old.Image is < 54 or > 59 || (input.Held & 0x80) == 0 ||
                System.Math.Abs((int)old.Motion.Vx) != (x.Physics.DashSpeed.RawValue >> 8) ||
                now.Motion.Vx != 0 || !steering)) return false;
            if (fromIdle && !dashJump && (old.Image != now.Image || old.Image is not (0 or 49 or 50) ||
                old.Motion.Vx != 0 || now.Motion.Vx != 0 || (input.Held & 0x380) != 0)) return false;
            if (fromWalk && !dashJump && ((input.Held & 0x80) != 0 || !steering || old.Motion.Vx != now.Motion.Vx ||
                (neutralRise ? now.Image != 23 : !carried || now.Image != 32))) return false;
            if (rise && !takeoff && (!neutralRise && !carried && !createShield || old.Right != now.Right || old.Motion.Vy <= 0 ||
                now.Motion.Vy != old.Motion.Vy - 64 || (input.Held & 0x8800) != 0x8000 ||
                (firstRise ? !verticalRise && ((input.Held & 0x80) == 0 || !steering ||
                    (neutralRise ? old.Image > 56 || now.Image != 23 : old.Image is not (57 or 58 or 59) || now.Image != 32)) :
                    !coast && old.Motion.Vx != now.Motion.Vx || (neutralRise
                        ? old.Image is < 23 or > 25
                        : !createShield && old.Image is < 32 or > 34 || now.Image is < 32 or > 34))))
                return false;
            bool dashFromStep = before.Movement == PlayerState.PRE_WALK && after.Movement == PlayerState.PRE_DASH;
            if (dashFromStep && ((input.Pressed & 0x80) == 0 || !steering || !carried ||
                before.Shooting || after.Shooting || old.Image != 81 || now.Image != 54 ||
                old.Motion.Vx != (old.Right ? 256 : -256) || now.Motion.Vx != (now.Right ? 885 : -885)))
                return false;
            bool preWalk = before.Movement == PlayerState.PRE_WALK && !dashFromStep;
            bool walking = preWalk && after.Movement == PlayerState.WALK;
            bool entering = preWalk && old.Motion.Vx == 0;
            // Once the firing strip expires, a fragment can still own
            // a slot while the ordinary pre-walk uses pose 81.
            if (preWalk && (old.Right != now.Right || now.Motion.Vx != (now.Right ? 256 : -256) ||
                (now.Image != 49 && (now.Image != 81 || carried && before.Shooting && after.Shooting)) ||
                (entering ? old.Image is not (0 or 49 or 50) || walking :
                    old.Image != now.Image || old.Motion.Vx != now.Motion.Vx)))
                return false;
            bool recover = before.Movement == PlayerState.POST_DASH;
            bool release = !recover && after.Movement == PlayerState.POST_DASH;
            bool opposite = (input.Held & (old.Right ? 0x200 : 0x100)) != 0;
            // $B583 exits immediately on reversal. With the button held,
            // only expiry at $8AA6 enters recovery after moving (checked below).
            bool timedOut = release && !opposite && (input.Held & 0x80) != 0;
            if (release || recover)
            {
                var expected = timedOut ? old.Motion.Advance(vertical: false) : old.Motion;
                if (expected != now.Motion || old.Right != now.Right || timedOut && old.Motion.Vx == 0) return false;
            }
            if (release && !createShield && (old.Image is not (56 or 59) || now.Image != old.Image)) return false;
            bool dash = release || !idle && !airborne && !recover && x.Dashing;
            bool start = dashJump || dashFromStep || dash && before.Movement == PlayerState.WALK;
            byte action = (byte)(landedIdle || landing && after.Movement == PlayerState.STAND ? 0 :
                leaveRecoil ? groundedRecoil ? 0 : 8 :
                landing ? landingWalk ? 4 : 10 : hurt || enterRecoil ? 0x0E : airDash ? 0x54 : airRecovery ? exitRecovery ? 8 : 0x56 :
                idle ? resumeWalk ? 4 : walkRequest ? 2 : 0 :
                fall || enterFall || edgeRequest ? 8 : rise ? 6 : release || recover ? 0x20 :
                dash ? 0x14 : preWalk && !walking ? 2 : 4);
            byte facing = (byte)(now.Right ? 0x62 : 0x22);
            ushort box = (ushort)(dash || airDash ? 0xB418 : 0xB404);
            bool coastDash = dash && !start && !steering && old.Right == now.Right && old.Motion.Vx == now.Motion.Vx;
            bool needsDirection = !(coastDash || landedIdle || landing && !landingWalk || release || recover ||
                walkStop || idle || fromIdle || coast || airDash || hurt || enterRecoil);
            bool switching = before.Selection != after.Selection;
            if (x.PlayingX3Zero || x.MountedVehicle != null || x.Underwater || x.InputLocked ||
                (!airborne || firstRise || takeoff) && !edgeStep && !edgeRequest && Material(old.X, old.Y + 17) != 0x3B ||
                needsDirection && (input.Held & 0x300) != (now.Right ? 0x100 : 0x200) ||
                (input.Pressed & (before.IdleOrbit || switching ? 0xC000 : 0xC030)) != (takeoff ? 0x8000 : press ? 0x4000 : 0))
                return false;
            target = Box(now, facing, box);
            var startMotion = old.Motion with
            {
                Vx = now.Motion.Vx,
                Vy = fromWalk ? (short)jumpSpeed : enterFall || ceilingSetup || firstRecovery || groundedRecoil ? (short)0 : old.Motion.Vy
            };
            bool skipMotion = enterRecoil || leaveRecoil || dashJump || edgeRequest || ceilingRequest ||
                landedIdle || landing && !landingWalk || fromIdle || fromDash || idle || walkStop ||
                release && !timedOut || recover || walking || exitRecovery;
            var step = skipMotion ? old.Motion : Move(PlayerPage, startMotion,
                airborne && !airDash ? X3MotionKind.SubtractBoth : X3MotionKind.HorizontalOnly, ay: (byte)(airborne ? 64 : 0));
            if (step.X != now.Motion.X || airborne && ((step.Y ^ now.Motion.Y) & 255) != 0) return false;
            // $04:C0F7 resolves the whole Y after motion. A floor or
            // ceiling response preserves the integrated fraction and
            // leaves the next action for the next player visit.
            bool vertical = airborne && step.Y != now.Motion.Y;
            if (vertical && step.Y != old.Motion.Y - now.Motion.Vy) return false;
            // $DA01 resolves terrain only if the item pass left the
            // camera enabled. On pickup it waits until the release.
            if (!after.Frozen)
            {
                byte contact = Terrain(PlayerPage, old, now, box, (byte)(airborne && !groundedRecoil || edgeRequest ? 8 : 0), moving: vertical);
                bool clearedLedge = edgeStep && Material(now.X - 6, now.Y + 17) == 0;
                if (contact != (vertical ? now.Motion.Vy > 0 ? 8 : 4 : groundedRecoil ? 4 : airborne || edgeRequest || clearedLedge ? 0 : 4))
                    return false;
            }
            Direct(0, 8);
            Direct(0, 8);
            Direct(0, -8);
            if (beginAirDash || dashFromStep)
            {
                Direct(14, 8, true);
                Direct(14, -1, true);
                Direct(14, -18, true);
                Direct(-14, 8, true);
                Direct(-14, -1, true);
                Direct(-14, -18, true);
            }
            if (start || walkRequest || beginAirDash)
            {
                sbyte corner = (sbyte)(old.Right ? 7 : -7);
                Direct(corner, 8, true);
                Direct(corner, -10, true);
            }

            prepass = X3PlayerPrepassClock.Ordinary(new(old.Motion.Vx, (byte)(old.Right ? 0x62 : 0x22),
                (byte)(edgeRequest || airborne && !takeoff && !ceilingRequest && !groundedRecoil ? 0 : 0x3B),
                (byte)(ceilingRequest ? 8 : edgeRequest || airborne && !takeoff && !groundedRecoil ? 0 : 4), 0, 0, (byte)(hurt ? 8 : 0), 0, 0, old.Y,
                (byte)(airborne && !takeoff ? 64 : 0), 0, 0, 0, input.Held, input.Pressed, 0, 0), out var entry);
            byte active = (byte)before.Actors.Keys.Count(p => p is >= 0x10D8 and < 0x1318);
            byte shards = (byte)before.Actors.Values.Count(a => a.Owner is X3FrostFragment);
            byte prior = (byte)(enterRecoil ? before.Movement == PlayerState.FALL ? 8 : 6 :
                dashFromStep ? 2 : leaveRecoil ? 0x0E : refill ? 0x18 : touch ? 8 : landing ? 10 :
                fromDash || edgeRequest ? 0x14 : fromWalk ? 4 : fromIdle || walkRequest ? 0 :
                beginAirDash ? 8 : exitRecovery ? 0x56 : enterFall ? 6 : action);
            var guard = new X3PlayerShoulderClock(prior, after.Selection, active, (byte)(input.Held >> 8),
                (byte)input.Pressed, charge.Phase, charge.PaletteLevel, 0,
                (byte)(before.Arm.Active ? 1 : 0), shards, 0, 0, 0, 0, 0, 0, 0, 0, 0);
            if (switching)
            {
                if ((state[0x1FC8] & 64) == 0 || state[0x1FCA] != 64 ||
                    ((state[0x1FCC] | state[0x1FCE]) & 64) != 0 ||
                    charge.Phase != after.Charge.Phase || charge.SaberStored != 0 ||
                    charge.Phase == 10 && ((input.Held & 0x4000) == 0 || charge.FirstStored != 2 || charge.SecondStored != 2))
                    return false;
                shoulders = guard.Change(before.Selection, (byte)input.Held, x.HasX3ArmUpgrade);
            }
            else shoulders = guard.Selection(out _);
            shoulders += guard.Cursor() + guard.Fang();
            var finish = new X3PlayerTailClock(action, 0, entry.Index65, facing, 0, 0x20, 64, (byte)now.Image, 0x45);
            tail = finish.BeforePose() + finish.Return(out _);
            X3SweepServiceClock.FinishPlayer(0, now.Y, Word(state, 0x1E6A), out post);

            movement = X3PlayerActionClock.Cleanup(0, out _);
            // $04:8215 consumes the saved action. Only a dash restores
            // its substate from +$A6. Walk re-enters phase zero.
            if (refill) movement += before.Movement == PlayerState.DASH ? 656 : 542;
            // $04:81EC samples the old timer for +$0E. The last
            // decrement also restores visibility and clears +$30.
            if (before.Protection > 0)
            {
                if (after.Protection != before.Protection - 1) return false;
                movement += before.Protection == 1 ? 268 : 198;
                protectedContact = true;
            }
            bool fire = (input.Held & 0x4000) != 0;
            // A full charge can keep its previous counter when $AB6A
            // returns early for a charged weapon or the $12 selection.
            bool full = charge.Phase == 10 && x.HasX3ArmUpgrade && before.Selection != 0x12 &&
                !x.ChargedBusterActive && !game.SaberWeaponsActive &&
                !before.Actors.Values.Any(a => a.Owner is X3FrostShieldWeapon { Charged: true });
            // Before the first charge effect, $ABDC can release the
            // level with the old timer intact. The tap helper also
            // owns $A8C8, so this path never adds a second countdown.
            bool firstTap = !start && before.Command.Remaining == 0 && after.Command.Remaining == 12 &&
                (input.Pressed & 0x4B80) == Joy(after.Command.Direction);
            if (windup && !before.Arm.Active)
            {
                if (fire || !x.HasX3ArmUpgrade || charge is not { Phase: 10, FirstStored: 2, SecondStored: 2, SaberStored: 0 } ||
                    after.Charge.Phase != 0 || after.Charge.Counter != 201 || old.Image > 2 || now.Image != 82 ||
                    after.Ticks != 1 || before.Command.Remaining != 0) return false;
                movement += X3PlayerActionClock.ReleaseGroundArm();
            }
            else if (!start && !carried && (charge.Phase == 2 && (!fire || charge.Counter <= 19) ||
                charge.Phase == 0 && fire && after.Charge.Phase == 2) &&
                ((input.Pressed & 0x4B80) == 0 || firstTap || press))
            {
                byte window = before.Command.Remaining;
                var tap = new X3PlayerTapClock(window, (byte)(Joy(before.Command.Direction) >> 8),
                    (byte)(window == 0 ? 0 : 2), charge.Counter, charge.Phase, 0);
                X3ChargeStart? threshold = null;
                if (fire && charge.Phase == 2 && charge.Counter == 19)
                {
                    int slot = 0;
                    while (slot < 12 && before.Actors.ContainsKey((ushort)(0x0B48 + slot * 32))) slot++;
                    if (slot == 12 || !after.Actors.TryGetValue((ushort)(0x0B48 + slot * 32), out var actor) ||
                        actor.Owner is not ChargingEffect) return false;
                    // The first free slot controls the scan. The cue's
                    // cursor and latch affect only the returned packet.
                    threshold = new(0, 0, false, slot);
                }
                var next = tap.Advance(fire, (byte)(input.Pressed >> 8), false, threshold, out _, out int setup);
                if (next.Level == after.Charge.Phase && next.Timer == after.Charge.Counter &&
                    next.Window == after.Command.Remaining)
                    movement += setup;
            }
            else if (((input.Pressed & 0x4B00) == 0 || firstTap || carried && (input.Pressed & 0x4B00) == 0x4000) &&
                (fire ? charge.Phase is 4 or 6 or 8 || full || (before.IdleOrbit || carried) && charge.Phase == 0 : charge.Phase == 0) &&
                ((input.Pressed & 0x80) == 0 || start || beginAirDash))
            {
                int setup = X3PlayerActionClock.Prepare(charge.Phase, charge.Counter, out byte phase, out byte counter, start);
                // The live input parser also advances during a held dash
                // or a charge. An accepted double tap keeps its timer.
                if (firstTap)
                    movement += X3PlayerTapClock.FirstTapCycles(input.Pressed >> 8);
                else if (before.Command.Remaining == after.Command.Remaining + 1)
                    movement += X3PlayerTapClock.CountdownCycles(after.Command.Remaining);
                // $04:C9ED uses the incoming facing, before the dash
                // selects its direction at $AF79.
                if (start && !old.Right) movement += 24;
                // $04:A941 probes both sides at $CA52 before checking
                // the corners on a dash out of action 02.
                if (dashFromStep) movement += 2604;
                // $04:A941 jumps straight to $A952 for standing X,
                // skipping the two CMP/BEQ pairs paid by a walk.
                if (dashJump && fromIdle) movement -= 64;
                // +$7D returns before reading held fire while the parent
                // still owns its slot, even during the fragment wait.
                if ((before.IdleOrbit || carried || airDash && !fire) && charge.Phase == 0 && after.Charge.Phase == 0)
                    movement += X3PlayerActionClock.PrepareCarried(start) + (press ? 46 : 0);
                else if (!carried && phase == after.Charge.Phase && counter == after.Charge.Counter)
                    movement += setup;
            }
            // $04:A414 rejects a third shot. The caller still advances
            // the previous script, including its remaining firing time.
            // In a dash $A34A rejects two slots immediately. With
            // only the parent, $A361 reaches the +$7D lock instead.
            if (waitingDash && !fullSlots) movement += 416 + 234;
            if (createShield)
            {
                // $AB6A returns after clearing both stored shots. $A32F
                // binds the firing cell without restarting its timer.
                movement += X3PlayerActionClock.ReleaseFrost(charge.Phase);
                movement += X3FrostWindupClock.ChargedFire;
                if (!release && !rise) movement += 60;
            }
            if (press && fullSlots) movement += idle ? 376 : preWalk ? 332 : 416;
            if (launch)
            {
                // $A4C2 installs the firing strip before the common tick.
                // Only the dash entry also resets the armor followers.
                movement += X3FrostWindupClock.FireCycles(recover);
                if (second) movement += 174; // One occupied slot before the reservation.
                if (idle)
                {
                    movement += X3PlayerIdleClock.Continuing(before.WalkingResume != 0, true);
                    display += X3AnimationTick.MinimumCycles(PlayerPage, false);
                    return DisplayPlayer(old, now);
                }
            }
            if (takeoff)
            {
                if (!Headroom(old)) return false;
                if (dashJump)
                {
                    // $8A29..8A5C replaces the 52-cycle entry, resets
                    // +$75 and jumps without ticking the new dash cell.
                    if ((x.X3LogicCounter & 3) == 0) return false;
                    rebindArmor = true;
                    movement += 3750 - 52 - X3AnimationStart.BaseCycles;
                    display += X3AnimationStart.BaseCycles;
                    movement += X3PlayerActionClock.GroundJump(0x14, true, 0, x.X3LogicCounter, null);
                    return DisplayPlayer(old, now);
                }
                int? dust = fromDash ? NewEffect<X3DashDust>() : null;
                byte logic = x.X3LogicCounter;
                if (fromDash && (((logic & 3) == 0 && before.DashDust < 6) != dust.HasValue)) return false;
                if (dust.HasValue)
                {
                    Direct(0, 34);
                    Direct(0, 16);
                }
                movement += X3PlayerActionClock.GroundJump(prior, old.Right, before.DashDust, logic, dust);
                if (!fromWalk) return DisplayPlayer(old, now);
            }
            if (landedIdle)
            {
                if (after.Movement != PlayerState.STAND || now.Motion.Vy != 0 || now.Motion.Vx != 0 ||
                    now.Image != (after.Shooting ? 49 : 0)) return false;
                return StartIdle(old, now);
            }
            if (landing)
            {
                // $04:8517 reads the previous floor contact. $85C1 installs
                // the landing animation before testing steering at $8602.
                if (touch)
                {
                    movement += 576 + 3016 - X3AnimationStart.BaseCycles;
                    display += X3AnimationStart.BaseCycles;
                    rebindArmor = true;
                }
                else movement += 76;
                if (!landingWalk)
                    return Land(old, now, touch);
                // $8608 transfers directly to $83E3. Both animation
                // installations run, but only the walk gets a tick.
                movement += 574;
                if (before.Shooting && !after.Shooting) movement += 60 + 1614;
            }
            if (walkStop)
            {
                // $04:83E3..8441. Release establishes +$4F and phase zero.
                // No motion or animation tick until the next player visit.
                movement += 888;
                if (stopOnEntry)
                {
                    // $83EC can initialize the strip and seed speed on
                    // the same visit as the release at $8441.
                    rebindArmor = true;
                    movement += 1658 + (old.Right ? 0 : 32);
                    display += X3AnimationStart.BaseCycles;
                }
                return DisplayPlayer(old, now);
            }
            if (idle)
            {
                if (idleSetup) return StartIdle(old, now);
                if (volley)
                {
                    // $04:93FC reaches $9CD9 with a free first slot.
                    // The marker emits without changing the current pose.
                    if (old.Image != 84 || now.Image != 84 || before.Ticks != 1 || after.Ticks != 1 ||
                        charge.Phase != 0 || after.Charge.Phase != 0 || fire) return false;
                    movement += 1792 + 1248;
                    return DisplayPlayer(old, now);
                }
                if (windup) return StartArm(old, now);
                if (armRecovery) return RecoverArm(old, now);
                bool expiry = now.Image == 0 && (armedIdle || walkRequest && x.X3IdleRestart(after.Ticks));
                movement += walkRequest
                    ? X3PlayerIdleClock.WalkRequest(old.Right, now.Right, armedIdle, expiry, before.WalkingResume)
                    : expiry ? X3PlayerIdleClock.FiringExpiry(before.WalkingResume != 0)
                    : X3PlayerIdleClock.Continuing(before.WalkingResume != 0, armedIdle);
                if (resumeWalk) return DisplayPlayer(old, now);
                if (expiry)
                {
                    // $04:A61F restores the neutral strip without a
                    // second tick even when the old cell was expiring.
                    display += X3AnimationStart.BaseCycles;
                    // $A61F changes the player script but keeps the
                    // armor followers initialized.
                    return DisplayPlayer(old, now);
                }
                if (armedIdle && old.Image == 50 && before.Ticks == 1)
                {
                    // $3F:CF4E wraps to itself. A cache hit still pays
                    // for the animation step and the relative word.
                    if (after.Ticks != 2) return false;
                    display += X3AnimationTick.MinimumCycles(PlayerPage, true) + X3AnimationTick.LoopCycles(PlayerPage);
                }
                else Tick(PlayerPage, old, now);
                // Of the three returns from the blink to image zero
                // only the last wraps to the first cell at $3F:CEBD.
                if (old.Image == 1 && now.Image == 0 && x.CurrentAnimation?.CurrentFrame == 0)
                    display += X3AnimationTick.LoopCycles(PlayerPage);
                return DisplayPlayer(old, now);
            }
            if (enterRecoil)
            {
                // $8215 consumes the pending hit. $8613 starts the pose
                // and seeds velocity but does not integrate this impulse.
                protectedContact = rebindArmor = true;
                movement += 564 - 22 + 3850 - 62 - X3AnimationStart.BaseCycles;
                display += X3AnimationStart.BaseCycles;
                return DisplayPlayer(old, now);
            }
            if (hurt)
            {
                // The terminal marker at $04:868D starts protection
                // before any new tick. Only the airborne exit sets up
                // a new strip. On the ground $82C7 runs one visit later.
                if (leaveRecoil)
                {
                    protectedContact = true;
                    // $8613..868D precedes both exits. $B8F4 installs
                    // the fall cell directly, without $A680 rebinding armor.
                    movement += 204 + (groundedRecoil ? 1118 : 2090 - X3AnimationStart.BaseCycles);
                    if (!groundedRecoil) display += X3AnimationStart.BaseCycles;
                    return DisplayPlayer(old, now);
                }
                // $04:868D checks the old terminal marker. $86B3 ticks
                // first, then $86E6 reads the new marker. The spark is
                // reserved before the short effect pool is visited.
                if (x.X3RecoilPresentation is not { } recoil || recoil.Image != now.Image) return false;
                protectedContact = true;
                movement += 76 + 180 + 150 + 98 + 68; // Entry, tick wrapper and contact tests.
                movement += 150 + 68 + 138; // Motion wrapper, pose flags and marker check.
                // $86D3 clears the floor latch and both velocity bytes before gravity.
                if (groundedRecoil) movement += 84;
                if (now.Image == 53) movement += 10; // $86E0 follows the cell's bit six.
                if (recoil.Index == 4)
                {
                    if (NewEffect<X3RecoilSpark>() is not int slot) return false;
                    movement += X3MovementSparkClock.GroundRequest(slot, null);
                }
                display += X3AnimationTick.MinimumCycles(PlayerPage, before.Ticks == 1);
                return DisplayPlayer(old, now);
            }
            if (airRecovery)
            {
                movement += X3PlayerActionClock.HorizontalRecovery(firstRecovery, expired, steering, before.Shooting);
                if (firstRecovery)
                {
                    display += X3AnimationStart.BaseCycles;
                    rebindArmor = true;
                }
                if (!exitRecovery)
                    display += X3AnimationTick.MinimumCycles(PlayerPage, before.AirRecovery == 7);
                return DisplayPlayer(old, now);
            }
            if (edgeRequest)
            {
                // $8A29 through $8A8A, then the shared $A75B exit.
                // A free particle slot search is a separate path.
                if (before.DashDust < 6 && (game.Player.X3LogicCounter & 3) == 0) return false;
                movement += 52 + 46 + (before.DashDust >= 6 ? 256 : 320) + 182 + 108 + 200 + 24 + 274;
                return DisplayPlayer(old, now);
            }
            if (ceilingRequest)
            {
                movement += X3AirActionClock.CeilingRequest;
                return DisplayPlayer(old, now);
            }
            if (firstRise)
            {
                // $04:845C steers on both sides of the first strip
                // installation. Both calls test left before right.
                int turn = !steering ? 330 : now.Right ? 522 : 500;
                movement += 168 + turn + 78 + 466 + 46 + 586 + 106 + 92 + 42;
                movement += 318 + turn + 204 + 62 + 42 + 46 + 354 + 40 + (neutralRise ? 108 : 168) + 62 + 42;
                display += X3AnimationStart.BaseCycles;
            }
            else if (airDash)
            {
                if (beginAirDash)
                {
                    movement += X3PlayerActionClock.BeginAirDash(now.Right) + X3PlayerActionClock.AirDashStrip(now.Right);
                    display += X3AnimationStart.BaseCycles;
                }
                movement += X3PlayerActionClock.HorizontalAirDash(now.Right, dashExpiry, firing: true);
                if (dashExpiry) return DisplayPlayer(old, now);
                if (old.Image == 58 && now.Image == 59)
                {
                    if (NewEffect<X3AirDashSpark>() is not int slot) return false;
                    // Both horizontal dashes call $04:B497. The air
                    // path has no preceding dust allocation.
                    movement += X3MovementSparkClock.GroundRequest(slot, null);
                }
            }
            else if (airborne)
            {
                // $04:8BB3 clears the current speed. The steering
                // branch at $8508 can still use the saved dash speed.
                int speed = System.Math.Abs((int)old.Motion.Vx);
                if (resumeFall || steerFromRest || enterFall && speed == 0 && steering)
                    speed = x.X3AirSpeed;
                var air = new X3AirActionClock(action, (byte)(input.Held >> 8 & 3), 0, (ushort)speed,
                    old.Motion.Vx, startMotion.Vy, -1408, 0);
                var next = air.Advance(out int work);
                if (next.Vx != now.Motion.Vx) return false;
                // $04:A5DE decrements the held arm timer before the tick.
                // The firing timer at +$50 may still be running after
                // the arm has returned to the unarmed fall script.
                movement += work + (neutralRise || neutralEntry || deferredFall || neutralFall && !before.Shooting ? 0 : 60);
                if (deferredFall) movement += X3AirActionClock.FallSetup(now.Right);
                if (enterFall && refill)
                {
                    // $8215 resets the jump substate. $8467 installs the
                    // rising strip before $84DA replaces it on button release.
                    if (!steering || !now.Right || neutralEntry || pastApex || !before.Shooting) return false;
                    movement += 2030;
                    display += X3AnimationStart.BaseCycles;
                }
                if (enterFall) movement += air.JumpRelease(now.Right, pastApex);
                if (resumeFall)
                {
                    // $04:84DA consumes +$87 bit two. Select the final
                    // fall cell before the common tick consumes one count.
                    movement += 122 + 74 + 512 + 236 + 92 + 42 + 272 - 76 - 250;
                    display += X3AnimationStart.BaseCycles;
                }
            }
            if (preWalk)
            {
                // $04:8379 seeds one-pixel velocity on entry. At
                // $83D2 the last decrement of +4E selects walking
                // without advancing the position or strip.
                bool armReturn = old.Image == 50 && now.Image == 81;
                movement += walking ? 828 : 1062;
                if (now.Right) movement += 54;
                if (entering)
                {
                    rebindArmor = true;
                    movement += 1542 - (now.Right ? 32 : 0);
                    display += X3AnimationStart.BaseCycles;
                }
                // $04:A619 restores the strip after the last firing
                // tick. This second installation leaves all eight ticks.
                if (armReturn)
                {
                    movement += 194;
                    display += X3AnimationStart.BaseCycles;
                }
                else if (!walking)
                {
                    if (now.Image == 49) movement += 60;
                    Tick(PlayerPage, old, now, entering);
                }
                return DisplayPlayer(old, now);
            }

            bool armedWalk = !rise && !dash && before.Movement == PlayerState.WALK && old.Image is >= 13 and <= 22;
            bool restoreWalk = armedWalk && now.Image is >= 3 and <= 12;
            bool enterWalk = landingWalk || !rise && !dash && before.Movement == PlayerState.WALK &&
                now.Image is 3 or 13 && (refill || old.Image is < 3 or > 22);
            if (enterWalk)
            {
                // $04:83EC installs the strip and seeds speed in the old
                // direction. $AF79 and $CB0B see that sign. $A62A and
                // $AF9B use the newly chosen direction on the same visit.
                movement += 168 + 148 + 46 + 500 + 46 + 586 + 198 + 42;
                display += X3AnimationStart.BaseCycles;
                movement += 348 + 46 + 22 + 46 + 150 + 320;
                if (now.Image == 13) movement += 60;
                movement += 900 + (old.Right ? 0 : 32 + 10) + (now.Right ? 188 : 134 + 32);
            }
            else if (!dash && before.Movement == PlayerState.WALK && (old.Image is >= 3 and <= 12 || armedWalk))
            {
                movement += X3PlayerActionClock.Walking(!now.Right, 0x3B, old.Motion.Vx, out _);
                // $04:A5DE decrements +$50 before the script tick. Its
                // underflow restores the matching cell of the walk.
                if (armedWalk) movement += 60 + (restoreWalk ? 1614 : 0);
            }
            bool restoreDash = dash && !release && carried && before.Shooting && !after.Shooting &&
                old.Image == 59 && now.Image == 56 && before.DashTicks == 2 && after.DashTicks == 1;
            if (dash && (release || (input.Held & 0x80) != 0))
            {
                int? dust = NewEffect<X3DashDust>();
                byte logic = game.Player.X3LogicCounter;
                byte budget = start ? (byte)0 : before.DashDust;
                if (((logic & 3) == 0 && budget < 6) == dust.HasValue)
                    movement += release ? X3PlayerActionClock.DashRelease(budget, logic, dust, opposite, timedOut)
                        : X3PlayerActionClock.Dash(start, budget, logic, false, false, dust, out _);
                // $04:AF79 spends 32 more clocks on the first left
                // dash. $8A91 and $B576 each add ten on every visit.
                if (!now.Right) movement += (start ? 32 : 0) + 20;
                // $04:A5DE tests +$50 independently of +$7D. Both
                // weapons may still be present after arm firing stops.
                if (!release && carried && before.Shooting)
                {
                    if (!after.Shooting && !restoreDash) return false;
                    movement += 60;
                }
                if (dust.HasValue)
                {
                    Direct(0, 34);
                    Direct(0, 16);
                }
                // The carried-weapon strip reaches the same ground marker.
                bool marker = (old.Image, now.Image) is (55, 56) or (58, 59);
                if (marker && NewEffect<X3GroundDashSpark>() is int spark && spark > (dust ?? -1))
                    movement += X3MovementSparkClock.GroundRequest(spark, dust);
            }

            if (recover) return RecoverGroundDash(old, now, steering, launch);
            if (release) return DisplayPlayer(old, now);

            // D041/D044 and D071/D074 are neighboring one-tick cells
            // with identical images. Only the last two-tick cell loops.
            bool sameDash = (dash || airDash) && old.Image == now.Image && before.DashTicks == 1;
            // $04:A5E0 reloads the corresponding neutral cell before
            // ticking. This change of image is not an expired cell.
            if (restoreDash || restoreFall)
            {
                movement += 1614;
                display += X3AnimationTick.MinimumCycles(PlayerPage, false);
            }
            else if (restoreWalk && before.Ticks > 1)
                display += X3AnimationTick.MinimumCycles(PlayerPage, false);
            else if (sameDash && now.Image is 55 or 58 && after.DashTicks == 1)
                display += X3AnimationTick.MinimumCycles(PlayerPage, true);
            else if (sameDash && now.Image is 56 or 59 && after.DashTicks == 2)
                display += X3AnimationTick.MinimumCycles(PlayerPage, true) + X3AnimationTick.LoopCycles(PlayerPage);
            else
            {
                // $04:A680..A686 clear +01 on all three armor slots
                // when the player installs a new movement script.
                rebindArmor = firstRise || beginAirDash || enterFall || deferredFall || resumeFall || start || enterWalk;
                Tick(PlayerPage, old, now, rebindArmor || createShield);
                // The walk reaches $3F:CEFE. Only the image read at
                // $04:B9A7 crosses the page on that three-byte entry.
                if (before.Movement == PlayerState.WALK && old.Image == 11 && now.Image == 12)
                    display += 6;
            }
            return DisplayPlayer(old, now);
        }

        private bool Land(Actor old, Actor now, bool touch)
        {
            // The final marker returns without ticking. Idle setup
            // clears vertical speed on the following visit.
            if (!touch && old.Image is 29 or 38)
            {
                if (after.Movement != PlayerState.STAND || now.Image != old.Image ||
                    after.Ticks != before.Ticks) return false;
                movement += 412;
            }
            else
            {
                if (after.Movement != PlayerState.LAND ||
                    now.Image != (after.Shooting ? 37 : 28) + (!touch && before.Ticks == 1 ? 1 : 0) ||
                    after.Ticks != (touch ? 2 : before.Ticks == 1 ? 3 : 1)) return false;
                movement += 356 + 212 + (before.Shooting ? 60 : 0);
                // $A5E0 underflow restores the neutral cell without
                // replacing the duration selected by the firing strip.
                if (before.Shooting && !after.Shooting) movement += 1614;
                Tick(PlayerPage, old, now, touch);
            }
            return DisplayPlayer(old, now);
        }

        private bool RecoverGroundDash(Actor old, Actor now, bool steering, bool launch)
        {
            // $04:8B30 installs the recovery strip before decrementing
            // +$4E. Velocity survives this entire action without moving X.
            bool first = old.Image is 56 or 59;
            if (now.Image is not (54 or 57) || !launch && now.Image != old.Image - (first ? 2 : 0)) return false;
            if (first)
            {
                rebindArmor = true;
                movement += 1396;
                display += X3AnimationStart.BaseCycles;
            }

            if (after.Movement == PlayerState.STAND)
            {
                if (first || before.Ticks != 1 || before.Ticks != after.Ticks) return false;
                movement += 464;
            }
            else if (steering)
            {
                if (after.Movement != PlayerState.WALK) return false;
                movement += 580;
            }
            else
            {
                if (after.Movement != PlayerState.POST_DASH) return false;
                movement += now.Image == 57 ? 648 : 588;
                // Both cells use the same image. Only the second cell
                // needs the full step, even when no graphics are queued.
                display += X3AnimationTick.MinimumCycles(PlayerPage, !first && before.Ticks == 1);
            }
            return DisplayPlayer(old, now);
        }

        private bool StartIdle(Actor old, Actor now)
        {
            rebindArmor = true;
            movement += X3PlayerIdleClock.Setup(old.Right);
            display += X3AnimationStart.BaseCycles;
            return DisplayPlayer(old, now);
        }

        private bool StartArm(Actor old, Actor now)
        {
            if (after.Arm.Remaining != after.Ticks) return false;
            if (!before.Arm.Active)
            {
                // $04:93FC enters $A63C to bind both followers before
                // the first script tick. The windup has no projectile yet.
                rebindArmor = true;
                movement += 358 + 2702;
            }
            else
            {
                if (before.Arm is not { Selector: 48, Air: false, Emitted: false, Buffered: false, Remaining: > 0 } ||
                    before.Arm.Remaining != before.Ticks || before.Charge.Phase != 0 || after.Charge.Phase != 0 ||
                    (input.Held & 0x4000) != 0) return false;
                bool change = before.Ticks == 1;
                if (old.Image is not (82 or 83) || now.Image != old.Image + (change ? 1 : 0) ||
                    after.Ticks != (change ? old.Image == 82 ? 5 : 1 : before.Ticks - 1)) return false;
                movement += 642;
                display += X3AnimationTick.MinimumCycles(PlayerPage, change);
            }
            return DisplayPlayer(old, now);
        }

        private bool RecoverArm(Actor old, Actor now)
        {
            if (!before.Arm.Active)
            {
                // $04:82D0 installs the idle strip one visit after
                // the arm action ends. $A63C restarts the followers.
                if (after.Arm.Active || old.Image != 85 || now.Image != 0) return false;
                return StartIdle(old, now);
            }

            // $04:93FC after the first ground shot, with no buffered shot.
            if (before.Arm is not { Selector: 48, Emitted: true, Buffered: false, Air: false, Remaining: > 0 } ||
                before.Ticks != before.Arm.Remaining || now.Image != 85) return false;
            if (!after.Arm.Active)
            {
                if (old.Image != 85 || before.Ticks != after.Ticks) return false;
                movement += 926;
            }
            else
            {
                // The two final cells have the same pose. The tick
                // enters both, but DMA only sees the change of image.
                if (after.Arm.Selector != before.Arm.Selector || after.Arm.Buffered ||
                    after.Ticks != (before.Ticks == 1 ? 7 : before.Ticks - 1)) return false;
                movement += 642;
                display += X3AnimationTick.MinimumCycles(PlayerPage, before.Ticks == 1);
            }
            return DisplayPlayer(old, now);
        }

        private bool Headroom(Actor old)
        {
            if (Material(old.X, old.Y - 20) >= 0x33 || Material(old.X + 6, old.Y - 20) >= 0x33 ||
                Material(old.X - 6, old.Y - 20) >= 0x33) return false;
            Direct(0, -20, true);
            Direct(6, -20, true);
            Direct(-6, -20, true);
            return true;
        }

        private bool DisplayPlayer(Actor old, Actor now)
        {
            var charge = before.Charge;
            var x = game.Player;
            // $B045 clears +$5B before $AF13 when switching without
            // charge, even if the Buster still had a stored second shot.
            byte level = before.Selection != after.Selection && charge.Phase == 0
                ? (byte)0 : charge.PaletteLevel;
            var palette = new X3ChargePaletteClock(level, charge.PaletteTimer, charge.PaletteIndex,
                after.Selection, false, 0, charge.FirstStored, charge.SecondStored, charge.SaberStored, now.Health, x.X3LogicCounter);
            display += palette.Advance().CpuMasterCycles;
            var pose = new X3PlayerPoseGate(0x45, 0x45, (byte)now.Image, (byte)old.Image);
            display += pose.CpuMasterCycles;
            if (pose.Requested)
            {
                int packets = PoseUploads(now.Image).Length;
                // $05:CE45 image two has an empty transfer list. It
                // still reaches $04:BC95 and tests the first length.
                if (packets == 0 && now.Image != 2) return false;
                display += 232 + 712;
                // $04:BC95 producer only. DMA belongs to the next post.
                if (packets != 0) display += 1100 * packets - 18;
            }
            if (before.Protection == 0 || (before.Protection & 1) != 0)
                Submit(0, now.Image, now.Y, now.Right, false);
            return true;
        }

        private int? NewEffect<T>()
        {
            foreach (var (page, actor) in after.Actors)
                if (actor.Owner is T && page is >= 0x1818 and < 0x1D18 && !before.Actors.ContainsKey(page))
                    return (page - 0x1818) / 32;
            return null;
        }
    }

    // $05:CE45. Each packet length counts 32-byte tiles. A missing
    // pose contributes neither transfer work nor an assumed default.
    internal static ReadOnlySpan<byte> PoseUploads(int pose) => pose switch
    {
        3 => [13, 11],
        17 or 21 or 25 or 34 or 52 => [16, 16, 2],
        53 => [16, 10],
        20 or 26 or 35 => [16, 16, 3],
        29 or 38 or 43 => [16, 16, 4],
        4 => [15, 13],
        5 or 6 or 12 or 18 or 19 or 81 or 83 => [16, 15],
        7 or 13 => [15, 14],
        8 => [15, 10],
        9 => [15, 12],
        82 => [16, 14],
        84 => [16, 11],
        10 or 14 or 85 => [16, 16],
        0 or 1 or 11 or 15 or 16 or 22 or 23 or 32 or 49 or 50 => [16, 16, 1],
        24 or 27 or 28 or 33 or 36 or 37 or 51 => [16, 16, 5],
        54 or 55 or 56 or 57 or 58 => [16, 16, 7],
        59 => [16, 16, 9],
        _ => []
    };
}
