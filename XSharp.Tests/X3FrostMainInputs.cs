using XSharp.Engine;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostDisplayState
    {
        private X3MainInput mapped;
        public int InputClocks { get; private set; }
        public int InputEdges { get; private set; }
        public int ActorRandomChanges { get; private set; }

        public void FinishMenuInput(Func<int, ushort> joy, byte[] bindings)
        {
            // The saved $CCDE wait finishes at $CB35. The following
            // dispatcher samples controls at $9C45 before $9C4B skips
            // the RNG and the fade takes over. JOY indices start at 0.
            Assert.Equal((4, 0xCCDE, 0xCB2A), ((int)initial[0x1ED9], (int)Word(initial, 0x12F), (int)Word(initial, 0x135)));
            Assert.Equal(0, initial[0x1F24]);
            ushort held = Word(initial, 0xA0E);
            var menu = SnesControllerClock.Decode(joy(initial[0x31]), held, bindings);
            mapped = new(menu.Held, held, menu.Pressed, Word(initial, 0x9D6));
        }

        public SweepInput ProjectInput(SweepInput sweep, BaseEngine game, ushort pad, byte[] bindings, byte[] observed)
        {
            Assert.NotNull(sweep.Input);
            var entry = new X3MainInputClock(pad, initial[0x1F24]);
            var next = entry.Advance(mapped, bindings, out int clocks);
            Assert.Equal(sweep.Input.Bindings, bindings);
            Assert.Equal((sweep.Input.Entry, sweep.Input.Before, sweep.Input.After), (entry, mapped, next));
            Assert.Equal((Word(observed, 0xA0E), Word(observed, 0xA10), Word(observed, 0xA12)),
                (next.Held, next.Previous, next.Pressed));
            Assert.Equal(initial[0x1F24], observed[0x1F24]);
            InputClocks += clocks;
            if (next.Pressed != 0) InputEdges++;

            // $04:BE35 advanced once before actors. The later drop and
            // particle visits may advance the same RNG again.
            Assert.Equal(Word(observed, 0x9D6), game.RNG.Value);
            if (next.Seed != game.RNG.Value) ActorRandomChanges++;
            var actual = new ControllerInput(entry, bindings, mapped, next, sweep.Input.Other);
            mapped = next with { Seed = game.RNG.Value };
            return sweep with { Input = actual };
        }
    }
}
