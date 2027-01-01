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
            bool dash = x.Dashing;
            bool start = dash && before.Movement == PlayerState.WALK;
            byte action = (byte)(dash ? 0x14 : 4);
            byte facing = (byte)(now.Right ? 0x62 : 0x22);
            ushort box = (ushort)(dash ? 0xB418 : 0xB404);
            if (x.PlayingX3Zero || x.MountedVehicle != null || x.Underwater || x.InputLocked ||
                Material(old.X, old.Y + 17) != 0x3B || !now.Right ||
                (input.Held & 0x300) != 0x100 || (input.Pressed & 0xC030) != 0)
                return false;
            target = Box(now, facing, box);
            var step = Move(PlayerPage, old.Motion with { Vx = now.Motion.Vx }, X3MotionKind.HorizontalOnly);
            if (step.X != now.Motion.X || Terrain(PlayerPage, old, now, box) != 4) return false;
            Direct(0, 8);
            Direct(0, 8);
            Direct(0, -8);
            if (start)
            {
                sbyte corner = (sbyte)(old.Right ? 7 : -7);
                Direct(corner, 8, true);
                Direct(corner, -10, true);
            }

            prepass = X3PlayerPrepassClock.Ordinary(new(old.Motion.Vx, (byte)(old.Right ? 0x62 : 0x22),
                0x3B, 4, 0, 0, 0, 0, 0, old.Y, 0, 0, 0, 0, input.Held, input.Pressed, 0, 0), out var entry);
            byte active = (byte)before.Actors.Keys.Count(p => p is >= 0x10D8 and < 0x1318);
            byte shards = (byte)before.Actors.Values.Count(a => a.Owner is X3FrostFragment);
            var guard = new X3PlayerShoulderClock(action, after.Selection, active, (byte)(input.Held >> 8),
                (byte)input.Pressed, charge.Phase, charge.PaletteLevel, 0, 0, shards, 0, 0, 0, 0, 0, 0, 0, 0, 0);
            shoulders = guard.Selection(out _) + guard.Cursor() + guard.Fang();
            var finish = new X3PlayerTailClock(action, 0, entry.Index65, facing, 0, 0x20, 64, (byte)now.Image, 0x45);
            tail = finish.BeforePose() + finish.Return(out _);
            X3SweepServiceClock.FinishPlayer(0, now.Y, Word(state, 0x1E6A), out post);

            movement = X3PlayerActionClock.Cleanup(0, out _);
            bool fire = (input.Held & 0x4000) != 0;
            if ((input.Pressed & 0x4B00) == 0 && (fire ? charge.Phase is 4 or 6 : charge.Phase == 0) &&
                ((input.Pressed & 0x80) == 0 || start))
            {
                int setup = X3PlayerActionClock.Prepare(charge.Phase, charge.Counter, out byte phase, out byte counter, start);
                if (phase == after.Charge.Phase && counter == after.Charge.Counter)
                    movement += setup;
            }
            if (!dash && before.Movement == PlayerState.WALK && old.Image is >= 3 and <= 12)
                movement += X3PlayerActionClock.Walking(false, 0x3B, old.Motion.Vx, out _);
            if (dash && (input.Held & 0x80) != 0)
            {
                int? dust = NewEffect<X3DashDust>();
                byte logic = game.Player.X3LogicCounter;
                byte budget = start ? (byte)0 : before.DashDust;
                if (((logic & 3) == 0 && budget < 6) == dust.HasValue)
                    movement += X3PlayerActionClock.Dash(start, budget, logic, false, false, dust, out _);
                if (dust.HasValue)
                {
                    Direct(0, 34);
                    Direct(0, 16);
                }
                if (old.Image == 55 && now.Image == 56 && NewEffect<X3GroundDashSpark>() is int spark && spark > (dust ?? -1))
                    movement += X3MovementSparkClock.GroundRequest(spark, dust);
            }

            Tick(PlayerPage, old, now, start || now.Image == 3 && old.Image is < 3 or > 12);
            return DisplayPlayer(old, now);
        }

        private bool DisplayPlayer(Actor old, Actor now)
        {
            var charge = before.Charge;
            var x = game.Player;
            var palette = new X3ChargePaletteClock(charge.PaletteLevel, charge.PaletteTimer, charge.PaletteIndex,
                after.Selection, false, 0, charge.FirstStored, charge.SecondStored, charge.SaberStored, now.Health, x.X3LogicCounter);
            display += palette.Advance().CpuMasterCycles;
            var pose = new X3PlayerPoseGate(0x45, 0x45, (byte)now.Image, (byte)old.Image);
            display += pose.CpuMasterCycles;
            if (pose.Requested)
            {
                int packets = PoseUploads(now.Image).Length;
                if (packets == 0) return false;
                // $04:BC95 producer only. DMA belongs to the next post.
                display += 232 + 712 + 1100 * packets - 18;
            }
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
        26 => [16, 16, 3],
        4 => [15, 13],
        5 or 6 or 12 => [16, 15],
        7 => [15, 14],
        8 => [15, 10],
        9 => [15, 12],
        10 => [16, 16],
        11 => [16, 16, 1],
        54 or 55 or 56 => [16, 16, 7],
        _ => []
    };
}
