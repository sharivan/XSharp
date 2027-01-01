using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ReadyAdmissionTests
{
    [Theory]
    [InlineData(16, 0x8103, 16)]
    [InlineData(18, 0x8103, 14)]
    [InlineData(20, 0x8100, 34)]
    [InlineData(42, 0x8100, 12)]
    [InlineData(44, 0x8103, 42)]
    public void IdlePollSamplesTheEdgeBeforeItsLastBusAccess(int beforeBlank, int expected, int offset)
    {
        const int blank = 225 * 1364;
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(blank - beforeBlank);
        var timing = new X2GraphicsInterruptTiming(clock);
        Assert.Equal(expected, X2PortAdmission.WaitForPost(timing));
        Assert.Equal(blank + offset, clock.MasterCycles);
    }

    private sealed class WithSourceAttribute : TheoryAttribute
    {
        public WithSourceAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")) ||
                !Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")))
                Skip = "Set XSHARP_TEST_MOVIES and XSHARP_TEST_ROM_X2 for the two private entrances.";
        }
    }

    [WithSource]
    [InlineData(0)]
    [InlineData(0x7F8F)]
    [InlineData(0x7F90)]
    [InlineData(0x8000)]
    [InlineData(0xFFFF)]
    public void CenteredReadyUsesExactComponentCountsAcrossSignedCameraWrap(ushort cameraY)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        for (byte frame = 0; frame < 14; frame++)
        {
            var record = new X2Cx4SpriteRecord(0x19, (byte)(0x80 | frame), 0x32, unchecked((ushort)(cameraY + 112)))
            {
                OwnerAddress = 0x1CF8
            };
            var expected = X2Cx4SpriteWork.Measure(image, cameraY, 16, [record]);
            Assert.Equal(expected, X2Cx4SpriteWork.Ready(cameraY, record));
            Assert.Throws<NotSupportedException>(() => X2Cx4SpriteWork.Ready(cameraY, record with { Flags = 0x72 }));
        }
    }

    [WithSource]
    [InlineData(0x0200)]
    [InlineData(0x7FF0)]
    public void TeleportCountsTheSameStoresAndClipsAsTheComponentReader(ushort cameraY)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        void Check(X2Cx4SpriteRecord record)
        {
            var expected = X2Cx4SpriteWork.Measure(image, cameraY, 16, [record]);
            Assert.Equal(expected, X2Cx4SpriteWork.StageEntry(cameraY, [record]));
        }

        foreach (byte flags in new byte[] { 0x22, 0x62 })
        {
            foreach (byte group in new byte[] { 0, 0x18, 0x5D, 0x5E, 0x5F })
                for (int dy = -48; dy <= 256; dy++)
                    Check(new(group, 0xBC, flags, unchecked((ushort)(cameraY + dy))));
            if (cameraY == 0x7FF0) continue;
            foreach (byte group in new byte[] { 0, 0x18, 0x5D, 0x5E, 0x5F })
            for (byte frame = 0x17; frame <= 0x1D; frame++)
                foreach (int dy in new[] { 12, 46, 203 })
                    Check(new(group, frame, flags, (ushort)(cameraY + dy)));
            foreach (byte group in new byte[] { 0, 0x18, 0x5D, 0x5E, 0x5F })
            for (byte frame = 0x3D; frame <= 0x42; frame++)
                foreach (int dy in new[] { 11, 183, 214 })
                    Check(new(group, frame, flags, (ushort)(cameraY + dy)));
            for (byte group = 0x6F; group <= 0x71; group++)
            for (byte frame = 0; frame < 22; frame++)
                foreach (int dy in new[] { 14, 128, 206 })
                    Check(new(group, frame, flags, (ushort)(cameraY + dy)));
        }
        Assert.Throws<NotSupportedException>(() => X2Cx4SpriteWork.StageEntry(cameraY, [new(0, 0xBC, 0xE2, cameraY)]));
        Assert.Throws<NotSupportedException>(() => X2Cx4SpriteWork.StageEntry(cameraY, [new(0x6F, 0, 0x60, cameraY)]));
        Assert.Throws<NotSupportedException>(() => X2Cx4SpriteWork.StageEntry(cameraY, [new(0, 0x42, 0x62, cameraY)]));
    }

    [WithSource]
    [InlineData(0, 112, 21, 201)]
    [InlineData(8, 14, 17, 227)]
    [InlineData(0x0D, 29, 13, 205)]
    [InlineData(0x17, 32, 13, 203)]
    [InlineData(0x18, 112, 29, 201)]
    [InlineData(0x54, 13, 1, 215)]
    [InlineData(0x5D, 112, 18, 215)]
    [InlineData(0x5E, 112, 17, 215)]
    [InlineData(0x5F, 112, 49, 200)]
    [InlineData(0x60, 13, 3, 210)]
    [InlineData(0x7D, 30, 24, 213)]
    [InlineData(0x9E, 12, 1, 215)]
    public void EveryEntrySheetCountsTheSameExaminedAndAcceptedPiecesAsTheSource(
        byte group, int frames, ushort top, ushort bottom)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        for (byte frame = 0; frame < frames; ++frame)
        foreach (byte flags in new byte[] { 0x22, 0x62 })
        foreach (ushort y in new[] { top, bottom })
        {
            var sprite = new X2Cx4SpriteRecord(group, (byte)(frame | 128), flags, y);
            Assert.Equal(X2Cx4SpriteWork.Measure(image, 0, 16, [sprite]), X2Cx4SpriteWork.StageEntry(0, [sprite]));
        }
        Assert.Throws<NotSupportedException>(() => X2EntrySpriteCounts.Visible(group, frames, 112));
        Assert.Throws<NotSupportedException>(() => X2EntrySpriteCounts.Visible(group, 0, top - 1));
        Assert.Throws<NotSupportedException>(() => X2EntrySpriteCounts.Visible(group, 0, bottom + 1));
    }

    [WithSource]
    [InlineData(8, 5)]
    [InlineData(0x0D, 1)]
    [InlineData(0x0D, 2)]
    [InlineData(0x0D, 3)]
    [InlineData(0x0D, 4)]
    [InlineData(0x0D, 5)]
    [InlineData(0x0D, 6)]
    [InlineData(0x0D, 12)]
    [InlineData(0x0D, 13)]
    [InlineData(0x0D, 14)]
    [InlineData(0x0D, 16)]
    [InlineData(0x0D, 17)]
    [InlineData(0x0D, 0x12)]
    [InlineData(0x11, 0)]
    [InlineData(0x38, 0)]
    [InlineData(0x7D, 0)]
    [InlineData(0x7D, 2)]
    [InlineData(0x7D, 3)]
    [InlineData(0x7D, 4)]
    [InlineData(0x7D, 5)]
    [InlineData(0x7D, 6)]
    [InlineData(0x7D, 8)]
    [InlineData(0x7D, 9)]
    [InlineData(0xB5, 0)]
    public void EveryEntryEnemyScriptMatchesTheSourceAcrossCountdownAndLoop(byte sheet, byte id)
    {
        var bank = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!).AsSpan(0x2F * 32768, 32768);
        int sourceCost = 0, entryCost = 0;
        var source = X2ActorAnimationWork.Set(bank, sheet, id, ref sourceCost);
        var actor = X2ActorAnimationWork.Set([], sheet, id, ref entryCost);
        for (int step = 0; step < 200; ++step)
        {
            Assert.Equal(source, actor);
            Assert.Equal(sourceCost, entryCost);
            source = X2ActorAnimationWork.Advance(source, bank, ref sourceCost);
            actor = X2ActorAnimationWork.Advance(actor, [], ref entryCost);
        }
    }

    [WithSource]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void OnlyTheReviewedStageSuppliesTheHeartPaletteModifier(int stage)
    {
        var loader = new X2ObjectGraphicsLoader();
        loader.Request(stage, 0);
        if (stage != 1)
        {
            Assert.Throws<NotSupportedException>(() => X2PlacedHeartWork.EntryGraphics(loader));
            return;
        }
        var bank = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!).AsSpan(6 * 32768, 32768);
        Assert.Equal(X2PlacedHeartWork.Graphics(loader, bank), X2PlacedHeartWork.EntryGraphics(loader));
    }

    [WithSource]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void EverySpeedBurnerFlamePostsTheSourceTransfers(int image)
    {
        var bank = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!).AsSpan(5 * 32768, 32768);
        var graphics = new X2SpriteGraphicsControl();
        graphics.Reset(0xFF);
        var source = graphics.Step((byte)(image | 128), false, 2, 0xA1AA, 0, bank);
        Assert.Equal(source.Transfers.ToArray(), X2AirborneBurnerTask.EntryTransfers((byte)image).ToArray());
    }

    [WithSource]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(7)]
    public void CrystalHunterMatchesTheEquipmentCostAndFlightTransfers(int equipment)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var bank = image.AsSpan(6 * 32768, 32768);
        foreach (ushort slots in new ushort[] { 0, 1, 0xFF, 0x1FF })
        foreach (ushort energy in new ushort[] { 0x4000, 0x4100, 0x5C00 })
        {
            var source = X2CrystalEmission.TryEmit(bank, energy, (byte)equipment, slots);
            Assert.Equal(source, X2CrystalEmission.TryEmitEntry(energy, (byte)equipment, slots, 0));
        }
        var graphics = new X2SpriteGraphicsControl();
        var flight = graphics.Step(0x83, true, 0, 0x9D28, 0, image.AsSpan(5 * 32768, 32768));
        Assert.Equal(flight.Transfers.ToArray(), X2CrystalHunterTask.EntryTransfers(3).ToArray());
    }

    [WithSource]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    public void CrystalHunterMatchesFormationAndResidentTransfers(int pose)
    {
        var bank = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!).AsSpan(5 * 32768, 32768);
        var graphics = new X2SpriteGraphicsControl();
        var source = graphics.Step((byte)(pose | 0x80), true, 0, 0x9D28, 0, bank);
        Assert.Equal(source.Transfers.ToArray(), X2CrystalHunterTask.EntryTransfers((byte)pose).ToArray());
    }

    [WithSource]
    [InlineData(0)]
    [InlineData(1)]
    public void MagneticTransferUsesTheFieldPageAndSourceDescriptor(int page)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var metadata = image.AsSpan(6 * 32768, 32768);
        int slot = 7;
        Assert.Equal(0xB5, metadata[0x3B05 + slot]);
        Assert.Equal(0, metadata[0x3B0D + slot]);
        var bounds = metadata[(0x3B15 + 4 * slot)..];
        Assert.Equal(0, BinaryPrimitives.ReadUInt16LittleEndian(bounds));
        Assert.Equal(8191, BinaryPrimitives.ReadUInt16LittleEndian(bounds[2..]));
        ushort table = BinaryPrimitives.ReadUInt16LittleEndian(metadata[(0x3B35 + 2 * slot)..]);
        var update = new X2SpriteGraphicsControl().Step((byte)(page | 0x80), true, metadata[0x3AFD + slot],
            table, 0, image.AsSpan(5 * 32768, 32768));
        Assert.Equal(Assert.Single(update.Transfers), X2ObjectGraphicsLoader.MagneticPage(page));
    }

    [WithSource]
    [InlineData(0x11, 0)]
    [InlineData(0x11, 1)]
    [InlineData(0x10, 3)]
    [InlineData(0x10, 6)]
    [InlineData(0x10, 7)]
    [InlineData(0x10, 8)]
    [InlineData(0x10, 9)]
    [InlineData(0x10, 10)]
    [InlineData(0x10, 11)]
    [InlineData(0x10, 12)]
    [InlineData(0x10, 13)]
    [InlineData(0x11, 2)]
    [InlineData(0x26, 0)]
    [InlineData(0x26, 1)]
    [InlineData(0x26, 2)]
    [InlineData(0x38, 0)]
    [InlineData(0x38, 1)]
    [InlineData(0x38, 2)]
    [InlineData(0x38, 3)]
    [InlineData(0x3B, 1)]
    [InlineData(0x3B, 2)]
    [InlineData(0x7D, 12)]
    [InlineData(0x7D, 13)]
    [InlineData(0x0D, 24)]
    [InlineData(0x0D, 25)]
    [InlineData(0x0D, 26)]
    [InlineData(0x0D, 27)]
    [InlineData(0x7D, 4)]
    [InlineData(0x7D, 14)]
    [InlineData(0x7D, 21)]
    public void EntrySpritesAccountForRowsCrossingEitherEdge(byte group, byte frame)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        for (int y = -48; y <= 256; ++y)
        {
            var sprite = new X2Cx4SpriteRecord(group, frame, 0x22, (ushort)(512 + y));
            Assert.Equal(X2Cx4SpriteWork.Measure(image, 512, 16, [sprite]), X2Cx4SpriteWork.StageEntry(512, [sprite]));
        }
    }

    [WithSource]
    [InlineData(0x2B)]
    [InlineData(0x6B)]
    public void ReploidAndFragmentsAccountForEveryClipAlongTheFall(byte flags)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        foreach (byte frame in new byte[] { 0, 1, 2, 3, 4, 5, 6, 18, 19, 20, 22, 23 })
        for (int y = -48; y <= 256; ++y)
        {
            var sprite = new X2Cx4SpriteRecord(0x0D, frame, flags, (ushort)(512 + y));
            Assert.Equal(X2Cx4SpriteWork.Measure(image, 512, 16, [sprite]), X2Cx4SpriteWork.StageEntry(512, [sprite]));
        }
    }

    [WithSource]
    [InlineData("Moth Stage (begin with neons)", 0, 2295702470L)]
    [InlineData("Moth Stage (begin with burner)", 20, 2295723112L)]
    public void SavedTransferDeterminesEveryReadyDisplayAndFirstPlayerCall(string name, int weapon, long playerReturn)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        using var movie = ZipFile.OpenRead(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!, name + ".bk2"));
        var start = BizHawkStart.TryRead("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C",
            movie.GetEntry("Core.bin.zst")!);
        Assert.NotNull(start);
        var incoming = X2PortAdmission.Resume(start);
        Assert.NotNull(incoming);
        byte life = start.LowRam.Span[0x9FF];
        Assert.Throws<InvalidOperationException>(() => new X2ReadyAdmission(incoming, 0, life, 26));
        for (int i = 0; i < 24; ++i) incoming.Advance();
        Assert.True(incoming.Admitted);
        var ready = new X2ReadyAdmission(incoming, (ushort) start.CameraY, life, (byte) start.HealthCapacity);
        Assert.Throws<InvalidOperationException>(() => ready.DispatchPlayer(default, 0, [], 0));
        int stale = 0, submitted = 0;
        var predictions = new List<(int Display, int Address, long Ticks, int Return)>();
        for (int display = 24; display <= 189; display++)
        {
            ready.Advance(image);
            predictions.Add((display, 0x7E2000, ready.Vector, ready.ReturnAddress));
            predictions.Add((display, 0x8105, ready.Admission, 0));
            if (ready.ReturnAddress == 0x8103) ++stale;
            Assert.Equal(display == 189, ready.PlayerRequested);
            if (ready.PlayerRequested)
            {
                predictions.Add((display, 0xCEA4, ready.Clock.MasterCycles, 0));
                break;
            }
            Assert.Equal(188 - display, ready.Ready.Remaining);
            if (ready.Ready.Enabled) ++submitted;
            predictions.Add((display, 0xD36D, ready.Lists, 0));
            predictions.Add((display, 0x7E2680, ready.Command, 0));
            predictions.Add((display, 0xD2AA, ready.Restored, 0));
            predictions.Add((display, 0x812B, ready.ClearPost, 0));
        }

        Assert.Equal(2236732142L, predictions[4].Ticks);
        Assert.Equal(2237060810L, predictions[6].Ticks);
        Assert.Equal(70, stale);
        Assert.Equal(130, submitted);
        Assert.Equal(501306L, ready.RetryCycles);
        Assert.Equal(2295668852L, ready.Vector);
        Assert.Equal(2295681110L, ready.Admission);
        Assert.Equal(2295685302L, ready.Clock.MasterCycles);
        Assert.Throws<InvalidOperationException>(() => ready.Advance(image));

        var inputs = Bk2MovieFile.Read(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!, name + ".bk2"));
        ushort raw = X2NormalPlayerAdmission.Pad(inputs[188]);
        Assert.Equal(raw, X2NormalPlayerAdmission.Pad(inputs[187]));
        var ram = start.LowRam.Span;
        var controller = X2NormalPlayerAdmission.Decode(raw, BinaryPrimitives.ReadUInt16LittleEndian(ram[0xA0E..]),
            BinaryPrimitives.ReadUInt16LittleEndian(ram[0x9D6..]), [64, 128, 32, 8, 4, 1]);
        ushort available = 0;
        for (int slot = 1; slot <= 10; slot++)
            if ((ram[0x1FB9 + slot * 2] & 64) != 0)
                available |= (ushort)(1 << slot);
        var player = ready.DispatchPlayer(controller, available, image.AsSpan(6 * 0x8000, 0x8000), ram[0x1FD0]);
        Assert.Equal(weapon, player.Weapon);
        Assert.Equal(playerReturn, ready.Clock.MasterCycles);
        Assert.Throws<InvalidOperationException>(() => ready.DispatchPlayer(controller, available, [], 0));
        predictions.Add((189, 0xCEA8, ready.Clock.MasterCycles, 0));

        CheckCallbacks(name, predictions, includeReturn: true);
    }

    internal static void CheckCallbacks(string name, List<(int Display, int Address, long Ticks, int Return)> predictions,
        bool includeReturn)
    {
        if (Environment.GetEnvironmentVariable("XSHARP_TEST_X2_TASKS") is not { Length: > 0 } root) return;
        var observed = File.ReadLines(Path.Combine(root, name, "tasks.csv")).Skip(1)
            .Select(line => line.Split(','))
            .Select(f => (Display: int.Parse(f[0]), Address: int.Parse(f[1]), Ticks: long.Parse(f[2]), Return: int.Parse(f[13])))
            .Where(r => r.Display is >= 24 and <= 189 && r.Address is 0x7E2000 or 0x8105 or 0xD36D or 0x7E2680 or 0xD2AA or 0x812B or 0xCEA4 or 0xCEA8)
            .TakeWhile(r => r.Display < 189 || r.Address is 0x7E2000 or 0x8105 or 0xCEA4 || includeReturn && r.Address == 0xCEA8)
            .Select(r => (r.Display, r.Address, r.Ticks, r.Address == 0x7E2000 ? r.Return : 0)).ToList();
        Assert.Equal(predictions, observed);
    }
}
