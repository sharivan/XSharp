using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Demos;

internal sealed partial class X3StageTaskClock
{
    private sealed partial class Sweep
    {
        // The final visit still runs the controller and releases the
        // slot. Leave other removals at the previous lower bound.
        private bool Retire(ushort page, Actor old)
        {
            switch (old.Owner)
            {
                case ChargingEffect effect when createShield ||
                    before.Charge.Phase == 10 && after.Charge.Phase == 0 && after.Arm.Active:
                    var particle = new X3ChargeParticleClock(page, false, state[0x9FF], after.Selection,
                        after.Charge.Counter, after.Charge.Phase, false, true, false);
                    if (particle.Advance(effect.X3PreviousSelection, out int work).Alive) return false;
                    bodies += work;
                    return true;
                case Item { X3LaunchedHealth: true, Collected: true } item:
                    // A direct pickup and a completed refill both release
                    // through routine 04. The reserve cue has its own delay.
                    var health = new X3HealthItemClock(page, (byte)(item is SmallHealthRecover ? 2 : 0), 0, 0);
                    bodies += health.Advance(new(1, 4, 6, 0, 0, 0), new(state[0x9FF], state[0x1FD2], 0, 0)).CpuMasterCycles;
                    return true;
                case ChangeDynamicPropertyTrigger or BackgroundScrollTrigger:
                    return Marker(page, old, null);
                case X3ArmOrbWeapon when old.Orb is { Routine: 10, Variant: 0 }:
                    bodies += 492;
                    return true;
                case X3ArmOrbWeapon when old.Orb is { Routine: 10, Variant: not 0, State: 1, PatternTimer: 1 }:
                    bodies += 712;
                    return true;
                case X3ArmOrbTrail { Producer.OriginalState.Routine: 10 } when old.Age >= 2:
                    // $01:8756 releases a reader on the history sentinel.
                    bodies += 898;
                    return true;
                case X3FrostShieldWeapon { Charged: true } when old.IceWaitPhase == 1 && !old.Visible:
                    // $01:BD36 decrements both weapon counters before $02:D933.
                    if (!old.Carried) shots[(page - 0x10D8) / 64] = new(0x21, 1, default);
                    bodies += 538;
                    return true;
                case X3FrostShieldWeapon { Charged: false } when old.Flight.Routine == 10:
                    bodies += X3FrostBodyClock.Release(page);
                    return true;
                case X3DashDust:
                    // $01:FE50 checks the previous marker before motion.
                    if (old.Image == 20 && old.Motion.Vy == 24 * 16)
                        bodies += new X3DashDustClock(page, 1, 0, 0x80).Work(out _);
                    return true;
                case X3RecoilSpark when old.Image == 4 && after.Movement == PlayerState.TAKING_DAMAGE:
                    bodies += new X3MovementSparkClock(page, 1, 0, 0x80).Advance(0x0E).CpuMasterCycles;
                    return true;
                case X3GroundDashSpark spark:
                    // $01:F613 first checks the player action, then the
                    // previous marker. A surviving ground dash takes both.
                    if (spark.Subtype == 2 && before.HorizontalAirDash && game.Player.ArmorAirDashAction == 0x56)
                        bodies += new X3MovementSparkClock(page, 1, 2, 0).Advance(0x56).CpuMasterCycles;
                    else if (spark.Subtype == 1 && before.Movement is PlayerState.PRE_DASH or PlayerState.DASH &&
                        after.Movement is PlayerState.JUMP or PlayerState.FALL or PlayerState.POST_DASH)
                        bodies += new X3MovementSparkClock(page, 1, 1, (byte)(old.Image == 11 ? 128 : 0))
                            .Advance(after.Movement switch { PlayerState.JUMP => 6, PlayerState.FALL => 8, _ => 0x20 }).CpuMasterCycles;
                    else if (spark.Subtype == 1 && old.Image == 11 && after.Movement == PlayerState.DASH && game.Player.Dashing)
                        bodies += new X3MovementSparkClock(page, 1, 1, 0x80).Advance(0x14).CpuMasterCycles;
                    return true;
                case X3WeaponImpact when old.Image == 6 && old.Priority == 0xFF:
                    // $01:F540 jumps to $02:D928 with one tick left.
                    display += X3AnimationTick.MinimumCycles(page, false);
                    bodies += 508;
                    return true;
                case X3SmallExplosionEffect:
                    // $01:F31C advances from $85B0 to the terminal cell
                    // before reading the marker. No submission follows.
                    if (old.Image == 13)
                    {
                        display += X3AnimationTick.MinimumCycles(page, true);
                        bodies += new X3SmallExplosionClock(page, 1).Advance(0x80).CpuMasterCycles;
                    }
                    return true;
                default:
                    if (old.Enemy is { Family: 9, Phase: 4 })
                    {
                        if (old.Enemy.Stage == 4)
                        {
                            // $04:F1E7, attached ring after the body has left.
                            if (old.Visible || before.Actors.ContainsKey(old.Enemy.Parent)) return false;
                            bodies += 844;
                        }
                        else bodies += X3CrablasterShotClock.Release;
                        return true;
                    }
                    if (page == clearedRotor || page == clearedProjectile) return true;
                    if (old.Enemy is { Family: 3, Phase: 4 } && !old.Visible)
                    {
                        byte phase = (byte)(old.Health == 0 ? 1 : 4);
                        bodies += new X3RotorClock(page, 4, phase).Advance(0).CpuMasterCycles;
                        return true;
                    }
                    if (old.Enemy.Family == 6 && old.Age >= 2 && !old.Visible &&
                        (old.Health == 0 || old.Enemy.CommanderReleasing))
                    {
                        bodies += X3CommanderBreakClock.ReleaseBody(old.Owner.UseX3CameraEventSlot);
                        return true;
                    }
                    if (old.Enemy.Family != 4) return false;
                    if (page == clearedArc)
                    {
                        var start = new X3EarthArcClock(page, 0, 0, false);
                        bodies += start.StartRotation(old.Enemy.Stage == 0x81).CpuMasterCycles;
                    }
                    else if (old.Enemy.Phase == 4)
                    {
                        var arc = new X3EarthArcClock(page, 4, (byte)old.Enemy.Volley, old.Visible);
                        bodies += arc.Advance(null, null, null, null).CpuMasterCycles;
                    }
                    return true;
            }
        }
    }
}
