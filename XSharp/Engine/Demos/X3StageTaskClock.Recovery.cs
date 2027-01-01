using System;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Demos;

internal sealed partial class X3StageTaskClock
{
    private sealed partial class Sweep
    {
        private bool Recovery()
        {
            bool contact = !before.Frozen;
            bool release = !after.Frozen;
            if (!release && (before.Left != after.Left || before.Top != after.Top)) return false;
            if (!(contact ? Player() : HeldPlayer()) || !PrepareSlots()) return false;
            bool deferred = before.Actors.Values.Any(a => a.Carried);
            Span<X3RecoveryPool> masks = stackalloc X3RecoveryPool[Pools.Length];
            bool awarded = false;
            for (byte pool = 0; pool < 7; pool++)
            {
                var (first, stride, count) = Pools[pool];
                // $1F35 can move the two weapon lists past the item.
                bool early = pool is 2 or 3 || pool < 2 && !deferred;
                bool stopped = early ? before.Frozen : after.Frozen;
                ulong active = 0, positive = 0, visible = 0, frozen = 0;
                int switches = 0;
                for (int i = 0; i < count; i++)
                {
                    ushort page = (ushort)(first + i * stride);
                    ulong bit = 1UL << i;
                    if (stopped) frozen |= bit;
                    bool has = after.Actors.TryGetValue(page, out var now);
                    if (!before.Actors.TryGetValue(page, out var old))
                    {
                        // The resumed camera may reserve a body after its pool ran.
                        if (has && !(release && pool == 4 && now.Age == 0)) return false;
                        continue;
                    }
                    if (has && old.Owner != now.Owner) return false;
                    // $DACE and $DB38 still dispatch negative headers.
                    // Ordinary objects can only resubmit their previous pose.
                    if (pool == 3 && old.Owner is SmallHealthRecover or BigHealthRecover)
                    {
                        if (awarded || !has || old.Owner is not Item { Collected: true }) return false;
                        if (!(contact ? HealthItem(page, old, now) : HeldItem(page, old))) return false;
                        awarded = true;
                        if (contact || release)
                        {
                            switches++;
                            stopped = !stopped;
                        }
                    }
                    else if (!stopped || pool == 5 && old.Owner is PaletteAnimation or X3FrostFragment ||
                        pool == 1 && old.Owner is ChargingEffect && has ||
                        contact && old.Owner is X3GroundDashSpark)
                    {
                        if (!Visit(page, old, now, true, has)) return false;
                    }
                    else if (pool == 5 && old.Owner is X3GroundDashSpark { Subtype: 1 })
                    {
                        if (has) return false;
                        bodies += new X3MovementSparkClock(page, 1, 1, 0).Advance(0x18).CpuMasterCycles;
                    }
                    else
                    {
                        // $02:D636 tests the old rotor position. $07:9BE3
                        // updates the anchor before $03:8F70 reads the record.
                        bool anchored = release && old.Enemy.Family == 3;
                        if (!has || pool is 1 or 3 or 6 || !anchored && old.Motion != now.Motion || old.Image != now.Image)
                            return false;
                        if (release && old.Owner is X3FrostShieldWeapon { Charged: false } shield)
                            shots[i] = new(shield.NativeWeaponIndex, old.Flight.Disabled,
                                Box(old, (byte)(old.Right ? 0x66 : 0x26), shield.FlightBox));
                        positive |= bit;
                        if (!old.Visible) continue;
                        visible |= bit;
                        if (!Check(page, old, pool == 4 ? X3WindowKind.Large : X3WindowKind.Ordinary)) continue;
                        if (old.Enemy.Family == 9)
                            Submit(0x20, old.Image, old.Y, old.Right, old.Owner is Sprite { UpsideDown: true });
                        else
                            Submit(anchored ? now : old);
                        continue;
                    }
                    active |= bit;
                    // The item wrapper at $DAFA saves no origin. The
                    // short-object walker already includes the table lookup.
                    wrappers += pool == 3 && before.Frozen ? 186 + 42 + 62 : new X3ActorWrapperClock(pool, 0).ActiveCpuMasterCycles;
                }
                masks[pool] = new(active, frozen, positive, visible, switches);
            }
            if (!awarded || !Followers(out ulong armor)) return false;
            masks[7] = new(armor, 0, 0, 0, 0);
            pools = X3RecoverySweepClock.CpuMasterCycles(contact, !contact, release, masks);
            services = X3SweepServiceClock.EmptyVehicle(0);
            if (release) services += X3SweepServiceClock.ApplyScrollAnchor(state);
            else post = 0;
            return true;
        }

        private bool HeldItem(ushort page, Actor item)
        {
            if (!Check(page, item, X3WindowKind.Lifetime)) return false;
            bool small = item.Owner is SmallHealthRecover;
            int elapsed = before.HeldVisits - 1;
            int remaining = (small ? 2 : 8) - elapsed / 4;
            bool releasing = !after.Frozen;
            if (elapsed < 0 || remaining < 0 || !releasing && remaining == 0 ||
                releasing && (elapsed % 4 != 0 || remaining != 0 && before.Actors[PlayerPage].Health != state[0x1FD2]))
                return false;
            var current = new X3HealthItemState(129, 2, 6, (byte)(releasing ? 4 : 2),
                (byte)(4 - elapsed % 4), (byte)remaining);
            var meter = new X3HealthItemMeters(before.Actors[PlayerPage].Health, state[0x1FD2], before.FirstReserve, SavedAction);
            var step = new X3HealthItemClock(page, (byte)(small ? 2 : 0), item.Motion.Vy, 0).Advance(current, meter);
            bodies += step.CpuMasterCycles;
            return meter.Health + step.HealthGain == after.Actors[PlayerPage].Health;
        }

        private byte SavedAction => before.Movement switch
        {
            PlayerState.DASH => 0x14,
            PlayerState.JUMP => 6,
            PlayerState.WALK => 4,
            _ => 0
        };

        private bool HeldPlayer()
        {
            var old = before.Actors[PlayerPage];
            var now = after.Actors[PlayerPage];
            byte action = SavedAction;
            if (action == 0 || !old.Visible || !now.Visible || before.Movement != after.Movement || old.Motion != now.Motion ||
                old.Image != now.Image || now.Image >= 128 || old.Right != now.Right ||
                game.Player.PlayingX3Zero || game.Player.Underwater || game.Player.MountedVehicle != null ||
                before.Protection > 0 || before.Charge.Phase is not (0 or 6 or 8) || before.Charge.Phase != after.Charge.Phase) return false;
            bool air = action == 6;
            bool entering = before.HeldVisits == 1;
            byte facing = (byte)(old.Right ? 0x62 : 0x22);
            ushort box = (ushort)(action == 0x14 ? 0xB418 : 0xB404);
            target = Box(now, facing, box);
            if (!after.Frozen)
            {
                // $D962 has not refreshed the pre-pickup origin yet.
                var saved = old with { Motion = old.Motion with { X = Word(state, 0x9FA) << 8, Y = Word(state, 0x9FC) << 8 } };
                if (Terrain(PlayerPage, saved, now, box, (byte)(air ? 8 : 0)) != (air ? 0 : 4)) return false;
                X3SweepServiceClock.FinishPlayer(0, now.Y, Word(state, 0x1E6A), out post);
            }
            Direct(0, 8);
            Direct(0, 8);
            Direct(0, -8);
            prepass = X3PlayerPrepassClock.Ordinary(new(old.Motion.Vx, facing, (byte)(air ? 0 : 0x3B),
                (byte)(air ? 0 : 4), 0, 0, 0, 0, 0, old.Y, (byte)(air ? 64 : 0), 0, 0, 0,
                input.Held, input.Pressed, 0, 0), out var entry);
            byte weapons = (byte)before.Actors.Keys.Count(p => p is >= 0x10D8 and < 0x1318);
            var guard = new X3PlayerShoulderClock(entering ? action : (byte)0x18, after.Selection, weapons,
                (byte)(input.Held >> 8), (byte)input.Pressed, before.Charge.Phase, before.Charge.PaletteLevel,
                1, 64, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
            shoulders = guard.Selection(out _) + guard.Cursor() + guard.Fang();
            var finish = new X3PlayerTailClock(0x18, 1, entry.Index65, facing, 64, 0x20,
                (byte)(facing & 64), (byte)now.Image, 0x45);
            tail = finish.BeforePose() + finish.Return(out _);
            // $8215 consumes +$A3 once. $9364 is just an RTS.
            var tap = new X3PlayerTapClock(before.Command.Remaining, (byte)(Joy(before.Command.Direction) >> 8),
                (byte)(before.Command.Remaining == 0 ? 0 : 2), before.Charge.Counter, before.Charge.Phase, 0);
            tap.Advance((input.Held & 0x4000) != 0, (byte)(input.Pressed >> 8), true, null,
                out _, out int setup, carried: before.Actors.Values.Any(a => a.Carried));
            movement = setup + (entering ? 542 : 0) + 42 + X3PlayerActionClock.Cleanup(0, out _);
            return DisplayPlayer(old, now);
        }
    }
}
