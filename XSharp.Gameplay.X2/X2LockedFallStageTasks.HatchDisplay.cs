using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

public sealed partial class X2LockedFallStageTasks
{
    internal readonly record struct HatchDisplay(long AfterCamera, long AfterTriggers, X2PostedSpriteTaskResult Task);

    /// <summary>
    /// $CF26 through the next $812B for the stationary, unarmored hatch
    /// wait. Both CX4 program pages are resident from the previous pass.
    /// No actor, palette, trigger or clock is read from a later sample.
    /// </summary>
    internal static HatchDisplay FinishGateWait(SnesNtscCpuClock clock, byte[] ram, byte[] image) =>
        FinishGateDisplay(clock, ram, image, closing: false);

    // The closing script has installed its first pose, but the moving
    // item handler returns before publishing the new graphics.
    internal static HatchDisplay FinishGateArrival(SnesNtscCpuClock clock, byte[] ram, byte[] image) =>
        FinishGateDisplay(clock, ram, image, closing: true);

    private static HatchDisplay FinishGateDisplay(SnesNtscCpuClock clock, byte[] ram, byte[] image, bool closing)
    {
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(ram);
        ArgumentNullException.ThrowIfNull(image);
        if (ram.Length != 0x20000)
            throw new ArgumentException("Expected complete X2 work RAM.", nameof(ram));

        const int player = X2SceneMemory.PlayerAddress;
        byte health = ram[player + 0x27], maximum = ram[0x1FD1];
        if (ram[0x1F29] == 0 || ram[0x1F2A] == 0 || ram[0x1F42] != 0 ||
            Word(ram, 0x1E58) != 0x0201 || Word(ram, 0x1E98) != 0x0201 ||
            ram[0x1F23] != 4 || health == 0 || health > maximum || maximum > 32 ||
            ram[0x1F71] != 0 || ram[0xEB] != (closing ? 0 : 1) || ram[0xEC] != 0 || ram[0xED] != 0 ||
            ram[0x90] != 0 || Word(ram, 0xA6) != 0)
            throw new NotSupportedException("Expected the held camera, life bar and final hatch submission.");
        for (int address = 0x40; address <= 0x80; address += 16)
            if (ram[address] != 0)
                throw new NotSupportedException("An active scheduler slot needs a separate display visit.");
        for (int address = 0xAE8; address < 0xB48; address += 32)
            if (ram[address] != 0)
                throw new NotSupportedException("Expected empty auxiliary armor slots.");
        for (int address = 0x1D18; address < 0x1E18; address += 16)
            if (ram[address] >= 128)
                throw new NotSupportedException("A running trigger needs its own visit during the hold.");

        int owner = closing ? player : Word(ram, 0x7C0);
        if (closing)
        {
            if (ram[0x9D3] == ram[0x9D4] || Word(ram, 0x1E60) != Word(ram, 0x1E78) ||
                ram[player + 22] != 0 || (ram[player + 23] & 128) == 0)
                throw new NotSupportedException("Expected the closing post and X as the last visible object.");
        }
        else if (owner is < 0x1518 or >= 0x1818 || (owner - 0x1518) % 48 != 0 ||
            Word(ram, owner) != 0x08FF || Word(ram, owner + 10) != 0x8006)
            throw new NotSupportedException("The last priority slot must still name the hatch.");

        ushort x = Word(ram, player + 5), y = Word(ram, player + 8);
        ushort cx = Word(ram, 0x1E5D), cy = Word(ram, 0x1E60);
        ushort bx = Word(ram, 0x1E9D), by = Word(ram, 0x1EA0);
        var bounds = new X2CameraBoundsControl();
        bounds.ImportInitialState(ram.AsSpan(0, X2SceneMemory.BytesPerFrame));
        var tiles = new X2CameraTileQueue();
        var fg = X2TrackingCameraWorkPlanner.AppendForeground(tiles, bounds, cx, cy, x, y,
            Word(ram, player + 0x22), Word(ram, player + 0x24));
        var bg = tiles.AppendHalfSpeedBackground(bx, by, fg.X, fg.Y,
            (short) Word(ram, 0x1EA2), (short) Word(ram, 0x1EA4));
        if (bounds.Effective != bounds.Requested || fg.X != cx || fg.Y != cy || fg.PlayerX != x ||
            bg.X != bx || bg.Y != by ||
            Word(ram, 0x1E7A) != cx || (!closing && Word(ram, 0x1E7C) != cy) || tiles.QueueBytes != 0)
            throw new NotSupportedException("The hatch camera must be stationary.");

        void Spend(int work)
        {
            if (clock.AdvanceCpuWork(work).VBlankEdges != 0)
                throw new NotSupportedException("Interrupted hatch display.");
        }
        Spend(fg.IntrinsicMasterCycles + X2TrackingCameraWorkPlanner.NoBackgroundAdjustmentMasterCycles +
            bg.IntrinsicMasterCycles);
        if (closing)
        {
            // On the last moving visit both positions have reached their
            // bounds, while the saved vertical positions can still lag.
            PutHatchWord(ram, 0x1E7C, cy);
            PutHatchWord(ram, 0x1EBC, by);
            PutHatchWord(ram, 0x1FE6, by);
        }
        long afterCamera = clock.MasterCycles;
        Spend(VisitHeldPalettes(ram, image, x, y, health));
        long afterTriggers = clock.MasterCycles;

        var task = X2SpriteCommandClock.FinishTriggerReturn(clock, ram.AsSpan(0, X2SceneMemory.BytesPerFrame),
            image, previousResident: true, commandResident: true, placements: null, held: true);
        if (task.BlockedNmi.HasValue)
            throw new NotSupportedException("The held sprite command crossed a display interrupt.");
        var loader = new X2ObjectGraphicsLoader();
        loader.PostDisplaySignal();
        Spend(loader.Visit(image).IntrinsicMasterCycles + X2ObjectGraphicsLoader.ScanInactiveSlotsToDecoderMasterCycles);

        // $D572..D59D leaves the last (always present) empty bar segment
        // in scratch, even for a full life bar. $D42A leaves the directory
        // and component pointers of the final queued object.
        ram[0] = unchecked((byte)(2 * (((maximum - health) & 7) - 8)));
        ram[1] = (byte)(64 - 2 * maximum);
        ram[14] = 0;
        int frame = ram[owner + 23] & 127;
        PutHatchWord(ram, 0x14, frame);
        var directory = HatchRom(image, 0x0D, 0x8000 + 3 * ram[owner + 22], 4);
        directory.CopyTo(ram.AsSpan(0x1C));
        HatchRom(image, directory[2], Word(directory, 0) + 3 * frame, 3).CopyTo(ram.AsSpan(0x18));

        ram.AsSpan(0xE8, 6).Clear();
        PutHatchWord(ram, 0x30, 0x0102);
        return new(afterCamera, afterTriggers, task);
    }

    private static int VisitHeldPalettes(Span<byte> ram, ReadOnlySpan<byte> image, ushort x, ushort y, byte health)
    {
        Span<int> handlers = stackalloc int[40];
        int count = 0, hidden = 0;
        var queue = new X2GraphicsTransferQueue();
        var colors = HatchRom(image, 5, 0x8000, 0x8000);
        var limits = HatchRom(image, 6, 0x8000, 0x8000);
        for (int a = 0x1818; a < 0x1D18; a += 32)
        {
            if (ram[a] == 0)
                continue;
            if (ram[a] < 128 && ram[a + 14] < 128)
            {
                hidden++;
                continue;
            }
            if (ram[a] < 128 || ram[a + 10] != 0x33 || ram[a + 1] is not (2 or 4))
                throw new NotSupportedException("Expected only animated palettes in the held small pool.");
            bool initial = ram[a + 1] == 2;
            var task = initial ? new X2PaletteUploadTask(ram[a + 11]) :
                new X2PaletteUploadTask(ram[a + 11], Word(ram, a + 20), ram[a + 19]);
            var visit = task.Visit(queue, colors, limits, ram[0x1FAD], x, y, health, ram[0x1F2C] != 0);
            handlers[count++] = visit.IntrinsicMasterCycles;
            if (initial && !visit.Posted)
                continue;
            ram[a + 19] = task.Remaining;
            if (!visit.Posted)
                continue;
            ram[a + 1] = 4;
            PutHatchWord(ram, a + 20, task.Instruction);
            int source = Word(colors, task.Instruction + 1 - 0x8000);
            colors.Slice(source - 0x8000, 2 * task.ColorCount)
                .CopyTo(ram.Slice(0x300, 512)[task.DestinationOffset..]);
            ram[2] = 0; // $08:C9AA consumes the color count only on an upload.
            ram[0xA1]++;
        }
        return X2MainActorWorkPlanner.HeartPauseSmallPools(handlers[..count], hidden);
    }
}
