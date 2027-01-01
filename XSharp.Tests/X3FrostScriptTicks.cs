using System.Buffers.Binary;
using XSharp.Enemies.X3;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        private readonly Dictionary<ushort, X3AnimationTick> scripts = new();
        private PlayerState movement = game.Player.State;
        private bool playerRebound;
        public int Ticks { get; private set; }
        public int PlayerTicks { get; private set; }

        // Preserve the script visible at the tick. The dispatcher's own
        // work includes any intermediate selections and their CPU cost.
        private void Select(ushort page, byte group, byte selector, bool rebind = true)
        {
            if (page == 0x09D8) playerRebound = rebind;
            int ignored = 0;
            scripts[page] = X3AnimationStart.Install(page, group, selector, image.AsSpan(0x3F * 0x8000, 0x8000), ref ignored);
        }

        // At resume only X and the stationary Gravity Well deck already
        // have live scripts. Read them once from the BK2 startup block.
        private void Resume(ushort page)
        {
            var state = initial.AsSpan(page, 32);
            scripts.Add(page, new(page, state[19], BinaryPrimitives.ReadUInt16LittleEndian(state[20..]), state[15], state[23]));
        }

        // The controller can replace a row and return before $04:B94A.
        // A fall from a ceiling hold selects the new row one update later.
        private bool SelectPlayer(byte current)
        {
            const ushort page = 0x09D8;
            var old = scripts[page];
            int previous = old.Pose & 127;
            PlayerState state = game.Player.State;
            var start = movement;
            movement = state;
            if (held) return false;
            if (start != state)
            {
                switch (state)
                {
                    case PlayerState.JUMP:
                        if (current == 54) Select(page, 0, 0x66);
                        return false;
                    case PlayerState.POST_DASH or PlayerState.STAND:
                        return false;
                    case PlayerState.WALK when start != PlayerState.FALL:
                        if (start == PlayerState.POST_DASH && previous == 56 && current == 54)
                            Select(page, 0, 0x6E);
                        return false;
                    case PlayerState.FALL when current != 25:
                        return false;
                }
            }
            if (current == 0 && previous > 2)
            {
                // The standing gun expires through $04:A61F. The
                // movement entry at $82F4 also resets the armor slots.
                Select(page, 0, 0x50, rebind: previous != 50);
                return false;
            }
            if (current == 49 && previous == 57)
            {
                Select(page, 0, 0);
                return false;
            }

            // These are the dry route's row starts, independent of the
            // tick call list. All later entries follow the bank-$3F data.
            byte? selector = current switch
            {
                54 or 57 when state == PlayerState.POST_DASH && previous == 56 =>
                    (byte)(current == 57 ? 0x1E : 0x6E),
                49 when previous != 49 => 0,
                25 when state == PlayerState.FALL && previous is 23 or 25 && old.Pointer != 0xCF24 => 0x55,
                23 when previous is not (23 or 24) => 0x51,
                81 when previous != 81 => 0x74,
                54 when previous != 54 => 0x66,
                3 when previous is < 3 or > 12 => 0x5C,
                _ => null
            };
            // $04:A4C2 replaces the firing row directly, unlike a
            // transition into stand with the gun already raised.
            if (selector is byte row) Select(page, 0, row, rebind: current != 49);
            return true;
        }

        private SweepInput ProjectTicks(SweepInput sweep, Dictionary<ushort, Slot> before, Dictionary<ushort, Slot> after)
        {
            var ticks = new List<FrameCall>();
            void Tick(ushort page)
            {
                var start = scripts[page];
                var end = start.Advance(image.AsSpan(0x3F * 0x8000, 0x8000), out _);
                ticks.Add(new(start, end));
                scripts[page] = end;
            }

            const ushort player = 0x09D8;
            if (scripts.Count == 0)
            {
                Resume(player);
                foreach (var (page, slot) in before)
                    if (slot.Owner is X3GravityWellPlatform) Resume(page);
            }
            var armor = game.Player.X3Followers;
            int saved = scripts[player].Pose & 127;
            byte cell = armor.TransferImage!.Value;
            playerRebound = false;
            if (SelectPlayer(cell))
            {
                Tick(player);
                ++PlayerTicks;
            }
            var frame = scripts[player];
            Assert.Equal(cell, frame.Pose & 127);
            // The pose gate runs after the script and before the next
            // visit. A cache hit can preserve a pending repeated cell.
            if (saved != cell) scripts[player] = frame with { Pose = cell };
            Assert.Equal(armor.PlayerPending!.Value, (scripts[player].Pose & 128) != 0);

            void Visit(ushort page)
            {
                bool had = before.TryGetValue(page, out var old);
                bool has = after.TryGetValue(page, out var now);
                // $08's final animation call precedes removal. Dust,
                // sparks and falling pieces test lifetime first.
                if (had && old.Owner is X3SmallExplosionEffect)
                {
                    Tick(page);
                    return;
                }
                if (!has) return;
                void Frost(byte selector) => Select(page, 0x10, selector);
                if (!had)
                {
                    switch (now.Owner)
                    {
                        case X3FrostShieldWeapon: Frost(0); break;
                        case X3FrostFragment: Frost(4); break;
                        case CrablasterShellPiece piece:
                            int index = piece.CurrentAnimation.CurrentFrame;
                            Assert.InRange(index, 17, 20);
                            Select(page, 0x20, (byte)(8 + index - 17));
                            break;
                        case X3DashDust: Select(page, 0x17, 0); break;
                        case X3UpwardDashSpark:
                            Select(page, 0x39, 0);
                            Tick(page);
                            break;
                        case X3GroundDashSpark: Select(page, 0x60, 1); break;
                        case X3SmallExplosionEffect: Select(page, 8, 5); break;
                        case ChargingEffect:
                            Select(page, 0x6F, 0);
                            Tick(page);
                            break;
                    }
                    return;
                }

                // Streamed enemies, their children and health drops
                // initialize on the first visit to their own pool.
                switch (now.Owner)
                {
                    case X3GravityWellPlatform:
                        if (!game.Freezing) Tick(page);
                        break;
                    case Crablaster:
                        if (now.Age == 1) Select(page, 0x20, 0);
                        else if (!game.Freezing) Tick(page);
                        break;
                    case EarthCommander:
                        if (now.Age == 1) Select(page, 9, 0);
                        else if (!game.Freezing)
                        {
                            if (!now.Visible) Select(page, 9, 2);
                            Tick(page);
                        }
                        break;
                    case EarthCommanderRotor:
                        if (now.Age == 2) Select(page, 9, 1);
                        else if (!held && now.Age >= 3) Tick(page);
                        break;
                    case EarthCommanderArc:
                        if (now.Age == 1) Select(page, 9, 3);
                        else if (!held && before.Values.Any(s => s.Owner is EarthCommander && s.Visible)) Tick(page);
                        break;
                    case CrablasterShot:
                        if (now.Age == 1) Select(page, 0x20, 3);
                        else if (!held && (Material.Value(now.Motion.X >> 8, now.Motion.Y >> 8) & 15) == 0) Tick(page);
                        break;
                    case BigHealthRecover:
                        if (now.Age == 1) Select(page, 0x12, 1);
                        break;
                    case SmallHealthRecover:
                        // The dropping row has no tick until support.
                        if (now.Age == 1) Select(page, 0x12, 3);
                        else if (!held && !game.Freezing && now.Age > 2 && old.Motion.Y == now.Motion.Y)
                        {
                            if (scripts[page].Pointer == 0x9ABF) Select(page, 0x12, 4);
                            Tick(page);
                        }
                        break;
                    case X3FrostShieldWeapon:
                        // The hit breaks the shot before its normal call.
                        // Windup and landing instead reselect after a tick.
                        if (held) break;
                        if (old.Phase is 0 or 2 or 6 or 8 && now.Phase != 4)
                            Tick(page);
                        if (old.Phase != now.Phase)
                        {
                            switch (now.Phase)
                            {
                                case 2: Frost(1); break;
                                case 4: Frost(5); break;
                                case 8: Frost(6); break;
                            }
                        }
                        break;
                    case ChargingEffect or X3GroundDashSpark or X3FrostFragment:
                        Tick(page);
                        break;
                    case CrablasterShellPiece or X3DashDust:
                        if (!game.Freezing) Tick(page);
                        break;
                }
            }

            foreach (var (first, stride, count) in Pools)
                for (int i = 0; i < count; ++i)
                    Visit((ushort)(first + i * stride));
            Assert.NotNull(sweep.Display);
            Assert.Equal(sweep.Display.Ticks, ticks);
            Ticks += ticks.Count;
            return sweep with { Display = sweep.Display with { Ticks = ticks.ToArray() } };
        }
    }
}
