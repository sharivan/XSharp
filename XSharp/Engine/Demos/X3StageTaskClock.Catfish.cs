using System;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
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

    private bool EligibleAir()
    {
        if (before.Frozen || before.Effective == null || before.Requested == null ||
            before.Movement != after.Movement || after.Movement is not (PlayerState.FALL or PlayerState.GOING_UP) ||
            before.Selection != after.Selection || game.Player.X3Followers == null ||
            !before.Actors.TryGetValue(PlayerPage, out var old) || !after.Actors.TryGetValue(PlayerPage, out var now) ||
            !old.Visible || !now.Visible || now.Image >= 128 || old.Image >= 128 || old.Health != now.Health ||
            before.Charge.Phase != 0 || after.Charge.Phase != 0)
            return false;
        foreach (var (slot, actor) in after.Actors)
        {
            if (slot is >= 0x10D8 and < 0x1318 ||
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
            byte action = (byte)(jump ? 6 : 8);
            if (x.PlayingX3Zero || x.MountedVehicle != null || x.Underwater || x.InputLocked ||
                (input.Held & 0x4800) != 0 || (input.Pressed & 0xC0B0) != 0 || jump && (input.Held & 0x8000) == 0 ||
                old.Motion.Vx != now.Motion.Vx || old.Motion.Vy == 0 || old.Right != now.Right)
                return false;
            byte facing = (byte)(now.Right ? 0x62 : 0x22);
            const ushort descriptor = 0xB404;
            target = Box(now, facing, descriptor);
            var entry = new X3AirActionClock(action, (byte)(input.Held >> 8 & 3), 0, (ushort)System.Math.Abs((int)old.Motion.Vx),
                old.Motion.Vx, old.Motion.Vy, -1408, 0);
            var (vx, vy, _) = entry.Advance(out int body);
            var step = Move(PlayerPage, old.Motion with { Vx = vx, Vy = vy }, X3MotionKind.SubtractBoth, ay: 64);
            if (step != now.Motion || Terrain(PlayerPage, old, now, descriptor) != 0) return false;
            Direct(0, 8);
            Direct(0, 8);
            Direct(0, -8);
            prepass = X3PlayerPrepassClock.Ordinary(new(old.Motion.Vx, facing, 0, 0, 0, 0, 0, 0, 0, old.Y, 64,
                0, 0, 0, input.Held, input.Pressed, 0, 0), out var pre);
            var guard = new X3PlayerShoulderClock(action, after.Selection, 0, (byte)(input.Held >> 8),
                (byte)input.Pressed, 0, 0, 0, 64, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
            shoulders = guard.Selection(out _) + guard.Cursor() + guard.Fang();
            var finish = new X3PlayerTailClock(action, 0, pre.Index65, facing, 64, 0x20, 64, (byte)now.Image, 0x45);
            tail = finish.BeforePose() + finish.Return(out _);
            X3SweepServiceClock.FinishPlayer(0, now.Y, Word(state, 0x1E6A), out post);
            movement = body + X3PlayerActionClock.Prepare(0, 0, out _, out _, false) +
                X3PlayerActionClock.Cleanup(0, out _);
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
            var entry = new X3CrablasterShotClock(page, old.Visible, (byte)old.Enemy.Volley);
            if (entry.Advance(out int cost) != now.Enemy.Volley ||
                Move(page, old.Motion, X3MotionKind.SubtractBoth) != now.Motion) return false;
            bodies += cost;
            Direct(0, 0);
            if (entry.Submitted && Pair(page, Box(now, Facing(now), 0xD1F9)).Hit) return false;
            Tick(page, old, now);
            if (Check(page, now, X3WindowKind.Ordinary) != now.Visible) return false;
            if (now.Visible) Submit(0x20, now.Image, now.Y, now.Right, now.Owner is Sprite { UpsideDown: true });
            return true;
        }

        private bool Volley(ushort page, Actor old, Actor now)
        {
            if (old.Enemy.Phase != 2 || old.Enemy.Volley <= 1 || now.Enemy.Volley != old.Enemy.Volley - 1 ||
                now.Motion != old.Motion || now.Health != 12 || now.Health != old.Health ||
                !old.Visible || !now.Visible || !Check(page, old, X3WindowKind.Ordinary)) return false;
            var box = Box(now, Facing(now), 0xBDC3);
            if (!Scan(page, old, box) || Pair(page, box).Hit) return false;
            Tick(page, old, now);
            bodies += 228 + 108 + 330 + 434 + 190;
            Submit(0x20, now.Image, now.Y, now.Right, now.Owner is Sprite { UpsideDown: true });
            return true;
        }

        private bool Gunner(ushort page, Actor old, Actor now)
        {
            var entry = new X3HeadGunnerIdleClock(page, old.X, target.X, old.Right, true,
                old.Enemy.Phase, (byte)old.Enemy.Volley);
            if (entry.Advance(out int cost) != now.Enemy.Volley || old.Motion != now.Motion ||
                !old.Visible || !now.Visible || !Check(page, now, X3WindowKind.Ordinary) ||
                !Check(page, now, X3WindowKind.Lifetime)) return false;
            var box = Box(now, (byte)(now.Right ? 0x6B : 0x2B), 0xC0A9);
            if (!Scan(page, old, box with { Descriptor = 0xC095 }) || !Scan(page, old, box) ||
                Pair(page, box).Hit) return false;
            bodies += cost;
            Tick(page, old, now);
            Submit(0x2A, now.Image, now.Y, now.Right, false);
            return true;
        }
    }
}
