using System;
using System.Buffers.Binary;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Menus;

namespace XSharp.Engine.Demos;

public sealed partial class DemoController
{
    private NativePauseMenuClock x3PauseReturn;
    internal int? X3PauseReturnBrightness => x3PauseReturn?.Brightness;
    internal int? PresentedX3PauseReturnBrightness { get; private set; }

    // An initialized player can still be suspended inside the normal menu
    // close. Read only the saved task and its live callers, never future input.
    private static NativePauseMenuClock ReadX3PauseReturn(BizHawkStart start)
    {
        // $00:9CCA..9CD8 routes stage two to a different fade ($A5A6).
        if (start is not { Game: OriginalGame.X3, PlayerInitialized: true } ||
            start.Stage is 2 or >= 15)
            return null;

        var ram = start.LowRam.Span;
        static ushort Word(ReadOnlySpan<byte> bytes, int address) =>
            BinaryPrimitives.ReadUInt16LittleEndian(bytes[address..]);

        // $00:8162/$816E suspend the stage task in descriptor $30. Its
        // saved SP determines which return addresses are still live.
        if (ram[0xD0] != 2 || ram[0xD1] != 4 || ram[0xD2] != 4 || ram[0xD3] != 0 ||
            ram[0x1EFF] != 0 || ram[0x30] != 2 || Word(ram, 0x32) != 0x81DA ||
            Word(ram, 0x36) != 0x013F || Word(ram, 0x13E) != 0x8868)
            return null;

        var timing = NativePauseMenuTiming.X3;
        int wait = ram[0x31];
        int light = ram[0xB4];
        int caller = Word(ram, 0x13C);
        int frame = Word(ram, 0x34) switch
        {
            // $00:CCDA..CCDE yields for sixteen scans. $CB35 publishes the
            // ordinary close on the last one if no restore lists remain.
            0x012B when wait is >= 1 and <= 16 && light == 0 &&
                ram[0x1ED9] == 4 && ram[0x1F37] == 1 && ram[0x1F71] == 0 &&
                Word(ram, 0x12F) == 0xCCDE && Word(ram, 0x132) == 0x1ED8 &&
                Word(ram, 0x135) == 0xCB2A && Word(ram, 0x137) == 0xC5DA &&
                caller == 0x998B && NoPendingRestoreLists(start.Stage, ram) =>
                    timing.ClosingFadeInFirst - 1 - wait,

            // $00:998C yields after $CB35, before $9CAF consumes $1F37.
            0x0138 when wait == 1 && caller == 0x998E && light == 0 &&
                ram[0x1ED9] == 0 && ram[0x1F37] == 0x80 && ram[0x1F71] == 0 =>
                    timing.ClosingFadeInFirst - 1,

            // $00:9CD1..9CD5 selects X=1, Y=2. $863B suspends after each
            // brightness write, including the one clamped to fifteen.
            0x0136 when wait == 1 && caller == 0x998B && Word(ram, 0x13A) == 0x863D &&
                ram[0x138] == 2 && ram[0x139] == 1 && ram[0x1ED9] == 0 &&
                ram[0x1F37] == 0 && ram[0x1F71] == 1 &&
                (light == 15 || light is >= 2 and <= 14 && (light & 1) == 0) =>
                    timing.ClosingFadeInFirst + (light - 1) / 2,

            // One final $998C yield. $9C5D clears $1F71 on ordinary gameplay.
            0x0138 when wait == 1 && caller == 0x998E && light == 15 &&
                ram[0x1ED9] == 0 && ram[0x1F37] == 0 && ram[0x1F71] == 1 =>
                    timing.GameplayAt - 1,
            _ => -1
        };
        if (frame < 0)
            return null;
        var clock = new NativePauseMenuClock(timing);
        clock.Restore(new(NativePauseMenuPhase.Closing, frame));
        return clock;
    }

    // $00:CCDF..CD1B checks two optional lists and the stage table at
    // $06:8943. Nonempty lists can yield inside the decoder and again on
    // return. The intro skips its stage list only at checkpoint two.
    private static bool NoPendingRestoreLists(int stage, ReadOnlySpan<byte> ram) =>
        ram[0x1F60] == 0 && ram[0x1F61] == 0 &&
        (stage == 0 ? ram[0x1FB5] == 2 : stage is not (2 or 3 or 4 or 10 or 11));

    // Called after video-only holds and before READY or world dispatch.
    // The player stays visible while suspended. No teleport is involved.
    internal bool AdvanceX3PauseReturn(Player player, Keys input)
    {
        if (x3PauseReturn == null)
            return false;
        PresentedX3PauseReturnBrightness = x3PauseReturn.Brightness;
        x3PauseReturn.Advance();
        // $00:CB35..CB45 restores the saved draw gates before the fade.
        if (x3PauseReturn.Snapshot.Frame == x3PauseReturn.Timing.ClosingFadeInFirst - 1)
        {
            player.X3Followers?.RestoreGates();
            // $00:CB54 restores the saved gameplay effects after the gates.
            // Starts already in the fade have passed this copy.
            if (host is BaseEngine engine && ImportedStart is { InitialX3PauseEffects.IsEmpty: false } start)
                engine.RestoreX3PauseEffects(start);
        }
        if (x3PauseReturn.Phase == NativePauseMenuPhase.Gameplay)
        {
            x3PauseReturn = null;
            PresentedX3PauseReturnBrightness = null;
            player.ResumeHyperChargeMenu();
            return false;
        }

        player.AdvanceImportedX3Task(teleport: false);
        if (x3PauseReturn.SamplesMappedInput)
            player.PushKeys(input);
        return true;
    }
}
