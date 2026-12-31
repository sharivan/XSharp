using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        // Both counts are read before launches, retirements and collision.
        public byte ActiveWeapons { get; private set; }
        public byte IcePieces { get; private set; }
    }

    private sealed partial class FrostDisplayState
    {
        private const int X = 0x09D8;
        private X3PlayerPrepassEntry prepass = new(
            (short)Word(initial, X + 0x1A), initial[X + 0x11], initial[X + 0x2E],
            initial[X + 0x2B], initial[X + 0x2C], initial[0x1F1D], initial[X + 0x30], initial[X + 0x88],
            Word(initial, 0x1F40), Word(initial, X + 8), initial[X + 0x1E],
            initial[X + 0x72], initial[X + 0xAE], initial[X + 0xAF],
            0, 0, Word(initial, X + 0x9C), Word(initial, X + 0x9E));
        private byte lastAction = initial[X + 2];
        private byte lockInput = initial[X + 0x6E];
        private byte flags7E = initial[X + 0x7E];
        private byte delay = initial[X + 0xAB];
        private bool returning = true;
        public int PrepassClocks { get; private set; }
        public int ShoulderClocks { get; private set; }
        public int TailClocks { get; private set; }

        private static byte Movement(PlayerState state) => state switch
        {
            PlayerState.STAND => 0,
            PlayerState.PRE_WALK => 2,
            PlayerState.WALK => 4,
            PlayerState.JUMP or PlayerState.GOING_UP => 6,
            PlayerState.FALL => 8,
            PlayerState.PRE_DASH or PlayerState.DASH => 0x14,
            PlayerState.POST_DASH => 0x20,
            _ => throw new InvalidDataException($"Unexpected action {state} on the dry route.")
        };

        public SweepInput ProjectPlayerDispatch(SweepInput sweep, BaseEngine game, FrostActorWalk actors)
        {
            var player = game.Player;
            Assert.NotNull(sweep.Input);
            var entry = prepass with { Held36 = sweep.Input.After.Held, Pressed3A = sweep.Input.After.Pressed };
            PrepassClocks += X3PlayerPrepassClock.Ordinary(entry, out var begin);
            Assert.NotNull(sweep.Prepass);
            var first = new PrepassInput(sweep.Prepass.Other, entry, begin);
            Assert.Equal(sweep.Prepass, first);

            // $04:804B takes the outgoing charge state. $804E sees the
            // new selection. The two list loads remain separately priced.
            byte weapon = game.X3ChargeSelection;
            bool switched = selection != weapon;
            var guard = new X3PlayerShoulderClock(lastAction, weapon, actors.ActiveWeapons,
                (byte)(begin.Held36 >> 8), (byte)begin.Pressed3A, previousCharge.Phase,
                previousCharge.PaletteLevel, lockInput, flags7E, actors.IcePieces, delay,
                initial[X + 0xB6], initial[0x1F36], initial[0x1F45], returning ? (byte)1 : (byte)0,
                initial[X + 0x89], initial[X + 0xC4], initial[0x1FBE], initial[0x1FCA]);
            if (!switched) ShoulderClocks += guard.Selection(out delay);
            ShoulderClocks += guard.Cursor() + guard.Fang();
            Assert.NotNull(sweep.Shoulders);
            var shoulders = new ShoulderInput(sweep.Shoulders.Other, guard, delay, !switched);
            Assert.Equal(sweep.Shoulders, shoulders);
            returning = false;

            // The pickup is later than this pass. The next visit runs
            // action $18, including the visit that completes recovery.
            byte action = lockInput != 0 ? (byte)0x18 : Movement(player.State);
            var armor = player.X3Followers;
            byte pose = (byte)(armor.TransferImage!.Value | (armor.PlayerPending!.Value ? 128 : 0));
            // The list loader clears the high nibble. A direction
            // change only reaches +11 on the return from $04:80A2.
            byte attributes = switched ? (byte)(entry.Flags11 & 15) : entry.Flags11;
            var tail = new X3PlayerTailClock(action, lockInput, begin.Index65, attributes, flags7E,
                initial[X + 0xA2], player.Direction == Direction.RIGHT ? (byte)64 : (byte)0, pose, (byte)table);
            TailClocks += tail.BeforePose() + tail.Return(out var end);
            Assert.NotNull(sweep.Tail);
            var finish = new TailInput(sweep.Tail.Other, tail, end);
            Assert.Equal(sweep.Tail, finish);

            // The only nonempty material admitted by the terrain clock
            // on this dry corridor is $3B. A skipped contact retains
            // both its previous kind and flags.
            var contact = sweep.Terrain?.Contacts?.SingleOrDefault(c => c.Page == X);
            byte flags = contact?.Flags ?? entry.Contact2B;
            prepass = entry with
            {
                VelocityX = (short)(player.Velocity.X.RawValue >> 8), Flags11 = end.Flags11,
                Kind2E = flags == 0 ? (byte)0 : (byte)0x3B, Contact2B = flags, Contact2C = end.Contact2C,
                Y = (ushort)player.Origin.Y.Floor(), Gravity1E = action is 6 or 8 ? (byte)64 : (byte)0,
                History72 = begin.History72, HistoryAE = begin.HistoryAE, HistoryAF = begin.HistoryAF,
                Held9C = end.Held9C, Pressed9E = end.Pressed9E
            };
            lastAction = action;
            lockInput = game.Freezing ? (byte)1 : (byte)0;
            flags7E = end.Flags7E;
            return sweep with { Prepass = first, Shoulders = shoulders, Tail = finish };
        }
    }
}
