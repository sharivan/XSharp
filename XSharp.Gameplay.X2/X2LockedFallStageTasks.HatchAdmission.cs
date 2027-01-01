using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

public sealed partial class X2LockedFallStageTasks
{
    /// <summary>
    /// Acknowledge a hatch display at $00:812B, including pending map rows
    /// and palette requests. Stop before $00:CE75 saves X's
    /// integer position and advances the logic counter. Supply exactly one
    /// port readiness bit when the command ring is nonempty.
    /// </summary>
    internal static X2MainAdmission AdmitGateDisplay(SnesNtscCpuClock clock, Span<byte> ram, ushort pad,
        bool? commandReady = null) => AdmitHatch(clock, ram, pad, commandReady, true);

    internal static X2MainAdmission AdmitGateApproach(SnesNtscCpuClock clock, Span<byte> ram, ushort pad,
        bool? commandReady = null) => AdmitHatch(clock, ram, pad, commandReady, false);

    private static X2MainAdmission AdmitHatch(SnesNtscCpuClock clock, Span<byte> ram, ushort pad,
        bool? commandReady, bool held)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (ram.Length != 0x20000)
            throw new ArgumentException("Expected X2 work RAM with the controller bindings.", nameof(ram));
        int read = ram[0x9D4], written = ram[0x9D3];
        bool pending = read != written;
        if (pending != commandReady.HasValue || ((read | written) & ~0x1E) != 0)
            throw new NotSupportedException("Expected aligned command cursors and readiness only for a pending command.");
        if ((ram[0x1F28] != 0) != held || !ram[0xD0..].StartsWith<byte>([2, 4, 4]) ||
            ram[0x30] != 2 || ram[0x31] != 1 || ram[0x90] != 0 || ram[0x9CE] != 255 ||
            ram[0x9D0] != 0 || ram[0x1F24] != 0 ||
            ram[0x1F32] >= 128 || ram[0x1F37] != 0 || ram[0x1F38] != 0 || ram[0xF5] != 0 ||
            ram[0xA3..0xA6].ContainsAnyExcept((byte)0) || ram[0x1F63] != 0 || (pad & 15) != 0)
            throw new NotSupportedException("Expected an idle decoder and the ordinary X2 gate wait.");

        int tileBytes = Word(ram, 0xA6);
        if (tileBytes >= 0x800 || tileBytes != 0 && ram[0xF000] != 0x80)
            throw new NotSupportedException("Expected vertical map updates below the placement directory.");
        ReadOnlySpan<byte> sizes = tileBytes == 0 ? [] :
            X2CameraTileQueue.FromDescriptors(ram.Slice(0xF000, tileBytes)).Sizes;
        var loader = new X2ObjectGraphicsLoader();
        loader.PostDisplaySignal();
        if (ram[0xA2] != 0)
            loader.Queue.RequestChargePalette();
        if (ram[0xA1] != 0)
            loader.Queue.RequestPalette();
        if (clock.AdvanceCpuWork(loader.Decoder.Dispatch().IntrinsicMasterCycles).VBlankEdges != 0)
            throw new NotSupportedException("The interrupt arrived before the decoder returned.");

        ushort previous = Word(ram, 0xA0E);
        var audio = new X2NmiAudioState(pending, commandReady == true, ram[0x9A2 + read]);
        var next = X2NormalPlayerAdmission.Run(clock, loader, pad, previous, Word(ram, 0x9D6),
            ram.Slice(0xFFC0, 6), tileSizes: sizes, audio: audio);

        // At $7E:2236 the JSR leaves its low return byte in $02ED.
        // Each tile transfer later pushes its word length at $7E:243B.
        if (sizes.IsEmpty)
            ram[0x2ED] = 0x38;
        else
            PutHatchWord(ram, 0x2EC, sizes[^1]);
        ram[0xA6..0xA8].Clear();
        if (audio.Ready)
        {
            // $7E:23C3 accepts at most one pair and advances the acknowledgement.
            ram[0xFFFE]++;
            ram[0x9D4] = (byte) ((read + 2) & 0x1E);
        }

        // $7E:2596 samples physical controllers before $00:E52E maps
        // the first port. A held physical bit need not be a held action.
        ushort priorPad = Word(ram, 0xA8);
        ram[0xA1..0xA3].Clear();
        PutHatchWord(ram, 0xAA, priorPad);
        PutHatchWord(ram, 0xA8, pad);
        PutHatchWord(ram, 0xAC, pad & ~priorPad);
        PutHatchWord(ram, 0xB0, Word(ram, 0xAE));
        PutHatchWord(ram, 0xAE, 0);
        PutHatchWord(ram, 0xB2, 0);

        // RTI has popped the return address, leaving it in the top
        // scheduler stack slot. A sampled LDA resumes at the BEQ.
        PutHatchWord(ram, 0x2FD, next.InterruptedLoad ? 0x8103 : 0x8100);
        ram[0x9CF]++;
        ram[0x9CB]++;
        ram[0xA0] = 0;
        PutHatchWord(ram, 0x30, 3);
        PutHatchWord(ram, 0xA10, previous);
        PutHatchWord(ram, 0xA0E, next.Controller.Held);
        PutHatchWord(ram, 0xA12, next.Controller.Pressed);
        PutHatchWord(ram, 0x9D6, next.Controller.Seed);
        return next;
    }
}
