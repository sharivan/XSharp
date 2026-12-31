using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2MothSlopeStartTests
{
    private sealed class WithStageAttribute : TheoryAttribute
    {
        public WithStageAttribute()
        {
            if (!BootstrapGraphicsSource.Available)
                Skip = "Set XSHARP_TEST_ROM_X2 to the X2 image.";
        }
    }

    [WithStage]
    [InlineData(-9, 21800, false, 0xF8)]
    [InlineData(-8, 17244, true, 8)]
    [InlineData(-1, 17244, true, 8)]
    [InlineData(0, 14596, true, 0)]
    [InlineData(15, 14596, true, 0)]
    [InlineData(16, 19902, true, 0xF8)]
    [InlineData(23, 19902, true, 0xF8)]
    [InlineData(24, 21800, false, 0xF8)]
    public void AJumpTestsTheLadderBeforeMoving(int dx, int clocks, bool mounted, byte offset)
    {
        int x = (5536 + dx) * 256 + 11, y = 355 * 256 + 2;
        var before = new X2PlayerDispatchState(new(x, y, 0, 979, 885, -1536, 64),
            default, new(4, 0, 0xA2, 0xA5D3), 0x22, 6, 2, 0xA153, 0x62, 0, 0);
        var work = X2PlayerDispatchWorkPlanner.MeasureNormal(before, new(0x8900, 0x900, 0, 0),
            X2LatePlayerWorkPlannerTests.StageForeground(2));
        Assert.Equal(clocks, work.IntrinsicMasterCycles);
        var player = work.Player;
        Assert.Equal(mounted ? 0x24 : 6, player.Mode);
        Assert.Equal(mounted ? 0 : 2, player.Substate);
        Assert.Equal(mounted ? 42 : 0, player.Timers.StepTime);
        Assert.Equal(offset, player.Ladder.Offset86);
        Assert.Equal(x + (mounted ? 0 : 885), player.Motion.XRaw);
        Assert.Equal(y - (mounted ? 0 : 915), player.Motion.YRaw);
        Assert.Equal(885, player.Motion.VelocityX);
        Assert.Equal(mounted ? 979 : 915, player.Motion.VelocityY);
        Assert.Equal(mounted ? 4 : 3, player.Animation.Remaining);
    }

    [WithStage]
    [InlineData(0, 0, 0x5C00, 7, 10, 0, 0, 0, 0, 5416, 0xDBC0, 13, 0)]
    [InlineData(0, 0, 0x5C00, 7, 10, 0, 0, 0, 1, 5510, 0xDBC0, 13, 0)]
    [InlineData(1, 1, 0x5BC0, 7, 10, 1, 0, 0, 1, 5740, 0xDB80, 13, 1)]
    [InlineData(5, 1, 0x5C00, 3, 10, 1, 0, 0, 0, 5590, 0xDB80, 13, 1)]
    [InlineData(7, 0, 0x4100, 5, 10, 0, 0, 0, 0, 5938, 0xC0C0, 13, 3)]
    [InlineData(511, 0, 0x5C00, 7, 0, 0, 0, 0, 1, 2308, 0x5C00, 0, -1)]
    [InlineData(0, 2, 0x5C00, 7, 0, 0, 0, 0, 0, 254, 0x5C00, 0, -1)]
    [InlineData(1, 1, 0x5C00, 7, 0, 1, 0, 5, 0, 302, 0x5C00, 5, -1)]
    [InlineData(0, 0, 0x5C00, 7, 4, 0, 0, 0, 0, 410, 0x5C00, 0, -1)]
    [InlineData(0, 0, 0x5C00, 3, 0, 0, 1, 0, 0, 3010, 0xDB80, 13, -1)]
    [InlineData(0, 0, 0x40FF, 7, 0, 0, 0, 0, 1, 1888, 0x40FF, 0, -1)]
    public void StrikeRequest(ushort slots, byte active, ushort energy, byte armor, byte trigger,
        int held, byte gate, byte pending, int boost, int clocks, ushort stock, byte post, int slot)
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(6 * 32768, 32768);
        var result = X2StrikeEmission.TryEmit(bank, energy, armor, slots, active, trigger,
            boost != 0, held != 0, pending, gate);
        Assert.Equal(clocks, result.MasterCycles);
        Assert.Equal(stock, result.Energy);
        Assert.Equal(post, result.Posted);
        Assert.Equal(slot, result.Slot ?? -1);
    }

    [WithStage]
    [InlineData(0, 0, 0x5C00, 7, 0, 0, 0, 0, 6698, 0xDBC0, 22, 0)]
    [InlineData(0, 0, 0x5C00, 7, 0, 0, 0, 1, 6698, 0xDBC0, 22, 0)]
    [InlineData(0, 0, 0x5C00, 3, 0, 0, 0, 1, 6642, 0xDB80, 22, 0)]
    [InlineData(0, 0, 0x5C00, 2, 0, 0, 0, 0, 6586, 0xDB80, 22, 0)]
    [InlineData(0, 0, 0x40FF, 7, 0, 0, 0, 0, 1982, 0x40FF, 0, -1)]
    [InlineData(0, 0, 0x5C00, 3, 0, 0, 1, 0, 4230, 0xDB80, 22, -1)]
    [InlineData(0, 0, 0x5C00, 7, 1, 0, 0, 0, 1200, 0x5C00, 0, -1)]
    [InlineData(1, 1, 0x5C00, 7, 0, 0, 0, 0, 1334, 0x5C00, 0, -1)]
    [InlineData(5, 0, 0x5C00, 7, 0, 1, 0, 0, 6928, 0xDBC0, 22, 1)]
    [InlineData(7, 0, 0x5C00, 7, 0, 0, 0, 0, 7220, 0xDBC0, 22, 3)]
    [InlineData(511, 0, 0x5C00, 7, 0, 0, 0, 0, 2308, 0x5C00, 0, -1)]
    public void ChargedStrikeRequest(ushort slots, byte active, ushort energy, byte armor, byte live,
        int held, byte gate, int boost, int clocks, ushort stock, byte post, int slot)
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(6 * 32768, 32768);
        var result = X2StrikeEmission.TryEmit(bank, energy, armor, slots, active, 11,
            boost != 0, held != 0, gate: gate, charged: true, liveCharge: live);
        Assert.Equal(clocks, result.MasterCycles);
        Assert.Equal(stock, result.Energy);
        Assert.Equal(post, result.Posted);
        Assert.Equal(slot, result.Slot ?? -1);
    }

    [Theory]
    [InlineData(1, 0, 0, 1, 0, 0, 2570, 300, 1110, -1, 1)]
    [InlineData(1, 0, 0, 1, 1, 0, 2570, 300, 1128, 1, 0)]
    [InlineData(1, 0, 0, 1, -1, 0, 2570, 300, 1110, -1, 1)]
    [InlineData(1, 1, 0, 1, 1, 0, 2570, 300, 676, -1, 0)]
    [InlineData(1, 2, 0, 1, 1, 0, 2570, 300, 686, -1, 0)]
    [InlineData(1, 0, 1, 1, 0, 0, 2570, 300, 880, -1, 1)]
    [InlineData(1, 0, 1, 1, 1, 0, 2570, 300, 898, 1, 0)]
    [InlineData(1, 0, 0, 0, 1, 0, 2570, 300, 980, 1, 0)]
    [InlineData(65, 0, 0, 1, 0, 0, 2570, 300, 1094, -1, 1)]
    [InlineData(65, 0, 0, 1, 0, 1, 2570, 300, 1112, 1, 0)]
    [InlineData(129, 0, 0, 1, 0, 0, 2570, 300, 1128, 1, 0)]
    [InlineData(129, 0, 0, 1, 1, 0, 2570, 300, 1110, -1, 1)]
    [InlineData(193, 0, 0, 1, 0, 1, 2570, 300, 1094, -1, 1)]
    [InlineData(1, 0, 0, 1, 0, 0, 2340, 300, 1398, -1, 0)]
    [InlineData(1, 0, 0, 1, 0, 0, 2570, 0, 1546, -1, 0)]
    [InlineData(67, 1, 1, 1, 0, 1, 2570, 300, 882, 3, 0)]
    [InlineData(67, 1, 1, 1, 0, 0, 2570, 300, 864, -1, 1)]
    [InlineData(67, 4, 1, 1, 0, 1, 2570, 300, 882, 3, 0)]
    public void CheckpointUsesItsCachedAxisAndUnsignedCarry(byte packed, byte current, byte routine,
        int linked, int dx, int dy, ushort x, ushort y, int clocks, int write, int live)
    {
        var actor = new X2GraphicsTrigger(11, packed, routine, (byte)(routine == 0 ? 0 : packed & 64),
            2688, 384, linked != 0);
        var view = new X2TriggerView(1, (ushort)(2688 + dx), (ushort)(384 + dy), x, y) { Checkpoint = current };
        var work = X2GraphicsTriggerWorkPlanner.Visit(actor, view, [], []);
        Assert.Equal(clocks, work.IntrinsicMasterCycles);
        Assert.Equal(live == 0, work.Retired);
        Assert.Equal(write, (int?)work.CheckpointWrite ?? -1);
        if (live != 0)
            Assert.Equal(actor with { Routine = 1, Side = (byte)(packed & 64) }, work.Retain(actor));
    }

    [Theory]
    [InlineData(0x10D8)]
    [InlineData(0x12D8)]
    [InlineData(0x0B48)]
    [InlineData(0x0CA8)]
    [InlineData(0x1518)]
    [InlineData(0x17E8)]
    [InlineData(0x1F35)]
    public void StrikeChainRejectsOccupiedPools(int offset)
    {
        var memory = new byte[8192];
        memory[offset] = 1;
        Assert.Throws<NotSupportedException>(() => new X2StrikeChainTask(memory, (_, _) => 0));
    }

    [Fact]
    public void TheContactScanSeesTheTipAndSkipsTheRefundSlot()
    {
        var target = new X2ContactBox(100, 200, 0, 0, 4, 6, false);
        var shot = new X2ArmFlightActor(0x10D8, 0, 0, 110 << 8, 200 << 8, 1024, 0, 0, 1, 1, 0x66, 0, true)
            { Group = 0x47 };
        var refund = shot with { Address = 0x1118, XRaw = 100 << 8, InhibitContact = true };
        var scan = target.WeaponScan(true, [shot], out _);
        Assert.Equal(scan + 54, target.WeaponScan(true, [shot, refund], out _));
        Assert.Throws<NotSupportedException>(() =>
            target.WeaponScan(true, [shot with { XRaw = 109 << 8 }], out _));
    }

    [Theory]
    [InlineData(true, 0, 5468)]
    [InlineData(true, 8, 5474)]
    [InlineData(true, 9, 2854)]
    [InlineData(false, 0, 5556)]
    [InlineData(false, 8, 5562)]
    [InlineData(false, 9, 2910)]
    public void StandingEdgeUsesTheCurrentFacingAndChecksTheLowerCornerFirst(bool right, int row, int clocks)
    {
        int cost = X2PlayerDispatchWorkPlanner.StandingEdge(new(136 << 8, 144 << 8, 0, 0, 376, -1536, 64),
            right, (x, y) => x >> 4 == 8 && y >> 4 == row ? (byte)0x3B : (byte)0, out bool blocked);
        Assert.Equal(clocks, cost);
        Assert.Equal(row != 0, blocked);
    }

    [Theory]
    [InlineData(128, 7, true, 13436)]
    [InlineData(128, 7, false, 13388)]
    [InlineData(143, 9, true, 17338)]
    [InlineData(143, 9, false, 17266)]
    public void SideSupportReadsTheSlopeAndStopsAtTheLowerCellEdge(ushort x, int column, bool right, int clocks)
    {
        foreach (byte support in new byte[] { 0x39, 0x3A })
        {
            (int, int) last = default;
            byte Read(ushort col, ushort y)
            {
                last = (col >> 4, y >> 4);
                if (last.Item1 != column) return 0;
                return last.Item2 switch { 10 => support, 9 => 1, _ => 0 };
            }

            var result = X2LatePlayerWorkPlanner.Measure(x, 144, x, 144, -1,
                (byte)(right ? 0x62 : 0x22), 8, 0, 0xA153, Read);
            Assert.Equal(new X2LatePlayerWork(clocks, x, 143, 4), result);
            Assert.Equal((column, 9), last);
        }
    }

    private sealed class SlopeStartAttribute : FactAttribute
    {
        public SlopeStartAttribute()
        {
            if (!BootstrapGraphicsSource.Available ||
                !Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")))
                Skip = "Set XSHARP_TEST_MOVIES and XSHARP_TEST_ROM_X2 for the saved X2 slope start.";
        }
    }

    [SlopeStart]
    public void TheSavedPlayerSelectsThreeWeaponsDashesAndJumpsUpTheSlope()
    {
        var (start, inputs) = X2SchedulerStartTests.Read("slope jumps", includeVideo: true);
        var ram = start.LowRam.Span;
        var image = BootstrapGraphicsSource.ReadImage();
        var terrain = X2LatePlayerWorkPlannerTests.StageForeground(1);
        var game = X2NormalGameplayClock.ResumePlayer(start, X2NormalPlayerAdmission.Pad(inputs[0]),
            [64, 128, 32, 8, 4, 1], out var entry);
        // A suspended $8100 wait starts with a visible screen and empty
        // transfer queues. The first interrupt reuses the resident OBJ table.
        using var projection = new X2AirborneSearchTests.Presentation(start, image, 1,
            X2AirborneSearchTests.Presentation.Slope);
        game.Loader.Queue.Video = projection.Memory;
        using var lists = new X2AirborneSearchTests.SpriteLists(projection);
        var pages = new X2AirborneSearchTests.ActorPages(ram[0x1FAD],
            ram[0x40] == 0 ? ram[0x1F18] : null, ram[0x98]);
        using var flightLog = new MemoryStream();
        using var flight = new BinaryWriter(flightLog);
        using var robotLog = new MemoryStream();
        using var robot = new BinaryWriter(robotLog);
        using var entrants = new X2TeleportPlayerTests.Entrants(terrain, pages)
        {
            FlightLog = flight, GarakutaLog = robot
        };
        entrants.RetainFractions(ram);
        var chain = new X2StrikeChainTask(ram, terrain);
        using var chainLog = new MemoryStream();
        using var links = new BinaryWriter(chainLog);
        var particle = X2ChargeParticleTask.FromInitialState(ram);
        var bounds = new X2CameraBoundsControl();
        bounds.ImportInitialState(ram);

        static ushort Word(ReadOnlySpan<byte> data, int i) => BinaryPrimitives.ReadUInt16LittleEndian(data[i..]);
        var triggers = new List<X2GraphicsTrigger>();
        ushort occupiedTriggers = 0;
        for (int slot = 0; slot < 16; slot++)
        {
            int a = 0x1D18 + 16 * slot;
            if (ram[a] == 0) continue;
            ushort link = Word(ram, a + 12);
            triggers.Add(new(ram[a + 10], ram[a + 11], ram[a + 1], ram[a + 2], Word(ram, a + 5),
                Word(ram, a + 8), link != 0, link, (byte)slot));
            occupiedTriggers |= (ushort)(1 << slot);
        }

        Assert.Equal(0x33, ram[0x1822]);
        var palette = new X2PaletteUploadTask(ram[0x1823], Word(ram, 0x182C), ram[0x182B]);
        var palettes = new X2PaletteUploadPool();
        palettes.Resume(0, Word(ram, 0x1824), palette);
        var paletteWork = new int[40];
        var effects = new X2NormalStageTasks.DashEffect?[40];
        var fractions = new byte[40];
        ulong occupied = 0;
        for (int i = 0; i < 40; i++)
        {
            if (Word(ram, 0x1818 + 32 * i) != 0) occupied |= 1UL << i;
            fractions[i] = ram[0x181F + 32 * i];
        }
        Assert.Equal(1UL, occupied);
        var handlers = new int[40];
        var sprites = new X2Cx4SpriteRecord[40];
        var commands = new Queue<byte>();
        X2NmiAudioState Pending() => commands.TryPeek(out byte cue) ? new(true, true, cue) : default;
        byte floor = ram[0xA07];
        using var projected = new MemoryStream();
        using var fields = new BinaryWriter(projected);
        using var arrivals = new MemoryStream();
        using var clocks = new BinaryWriter(arrivals);
        using var checkpoints = new MemoryStream();
        long? retained = null;
        Assert.Equal(568, inputs.FrameCount);
        for (int t = 1; t <= inputs.FrameCount; t++)
        {
            if (t > 1)
            {
                var next = game.BeginDisplay(X2NormalPlayerAdmission.Pad(inputs[t - 1]), Pending());
                Assert.NotNull(next);
                entry = next.Value;
                if (entry.NmiEntry.HasValue && commands.Count != 0) commands.Dequeue();
            }
            // A decoder NMI can service this display before the
            // following pad sample. Count its entry exactly once.
            Assert.True(entry.NmiEntry.HasValue != retained.HasValue);
            clocks.Write((entry.NmiEntry ?? retained)!.Value);
            clocks.Write(game.Clock.MasterCycles);

            var prior = game.Player;
            bool firing = chain.Active || prior.Arm.Weapon33 == 12 &&
                ((game.Pressed & 0x4000) != 0 || prior.Shot.ChargeMode58 is 8 or 10 && (game.Held & 0x4000) == 0);
            var work = firing
                ? game.DispatchStrikeChain(chain, occupied, terrain, ram[0x1FD0], image)
                : game.DispatchSelectedWeapon(occupied, terrain, (ram[0x1FD0] & 2) != 0,
                    image.AsSpan(6 * 32768, 32768), 0, particle);
            clocks.Write(game.Clock.MasterCycles);
            X2NormalStageTasks.AllocateEffects(prior, work, effects, fractions);
            occupied = work.SmallSlots;
            if (work.SelectionSound is byte command) commands.Enqueue(command);
            if (work.RefreshArmor && work.Player.Mode == 0x14) commands.Enqueue(10);
            if (prior is { Mode: 6 or 0x10, Substate: 0 } || work.Player.Mode == 6 && prior.Mode == 4) commands.Enqueue(8);
            if (prior.Mode is 6 or 8 && game.Player.Mode == 4) commands.Enqueue(9);
            if (work.ChargeParticleRequested) commands.Enqueue(2);
            if (prior is { Mode: 0x12, Substate: 0 }) commands.Enqueue(0x12);
            if (work.Player.Mode == 0x12) floor = 0;
            if (work.Player.Mode == 6 && prior.Mode is not (6 or 0x10) || work.Player.Mode == 8 && prior.Mode != 8)
                floor = 8;
            if (firing && chain.Cue is byte cue) commands.Enqueue(cue);
            entrants.Small = occupied;
            entrants.Visit(game, floor, image, weapons: firing ? chain.Targets : []);
            occupied = entrants.Small;
            if (entrants.EnemyCue is { } fired) commands.Enqueue(fired);
            if (game.Player.Mode == 4) floor = 0;
            if (firing)
            {
                Assert.Equal(0, entrants.DiskFlightClocks);
                game.ResolveStrikeChain(chain, floor, terrain, [.. entrants.EnemyWork], particle, ram[0x9FF]);
            }
            else
                game.ResolveChargingPlayer(floor, work.Player.Ladder.Skip64, terrain, particle,
                    game.Player.ArmCharge, ram[0x9FF], true, [.. entrants.EnemyWork], [], [],
                    entrants.DiskFlightClocks == 0 ? [] : [entrants.DiskFlightClocks]);
            game.TrackCamera(bounds);
            ulong beforeSmall = occupied;
            int bodies = entrants.Behind.Count;
            var supports = entrants.VisitSupports(game, image.AsSpan(0x2F * 32768, 32768));

            // $D8BC writes the shield before the ordinary late weapon pass.
            // The charged tip goes to $EA ($D8D1), behind all $E9 dust.
            int count = 0;
            if (entrants.ShieldSprite is { } shield) sprites[count++] = shield;
            if (firing && !chain.State.Charged)
                foreach (var tip in chain.Weapons) sprites[count++] = tip;
            int active = X2NormalStageTasks.VisitEffects(game, effects, fractions, ref occupied, handlers,
                sprites, ref count, out int sparks);
            int front = count - sparks;
            int charged = firing && chain.State.Charged ? chain.Weapons.Length : 0;
            int extra = charged + (particle.Submitted ? 1 : 0) + (entrants.DiskSprite.HasValue ? 1 : 0);
            sprites.AsSpan(front, sparks).CopyTo(sprites.AsSpan(front + extra));
            count = front;
            if (particle.Submitted) sprites[count++] = particle.Sprite;
            if (entrants.DiskSprite is { } body) sprites[count++] = body;
            if (charged != 0)
                foreach (var tip in chain.Weapons) sprites[count++] = tip;
            count += sparks;
            int updates = palettes.Visit(game.Loader.Queue, image.AsSpan(5 * 32768, 32768),
                image.AsSpan(6 * 32768, 32768), 1, (ushort)(game.Player.Motion.XRaw >> 8),
                (ushort)(game.Player.Motion.YRaw >> 8), ram[0x9FF], beforeSmall, ref occupied, paletteWork);
            var placements = new X2TriggerPlacementBuffer(occupiedTriggers, entrants.Occupied, true,
                occupied, palettes.Links);
            // $D8E6 appends the links between enemy and small-object visits.
            ReadOnlySpan<X2Cx4SpriteRecord> behind =
                [.. entrants.Behind.Take(bodies), .. chain.Links, .. entrants.Behind.Skip(bodies)];
            ReadOnlySpan<byte> counts = [0, (byte)front, (byte)(count - front), (byte)behind.Length, 0, 0];
            lists.Append(game, sprites.AsSpan(0, count), behind, counts, ram[0x9FF], ram[0x1FD1]);
            var end = game.CompleteDisplay(image, 1,
                [.. paletteWork.AsSpan(0, updates), .. supports, .. handlers.AsSpan(0, active)], triggers.ToArray(),
                ram[0x9FF], ram[0x1FD1], true, sprites.AsSpan(0, count), behind, true, true,
                placements: placements, enemyLinks: entrants.Links,
                priorityCounts: counts,
                itemSlots: ram.Slice(0x1518, 768), audio: Pending());
            Assert.False(end.Discarded);
            retained = end.NmiEntry;
            if (retained.HasValue && commands.Count != 0) commands.Dequeue();
            foreach (var pending in placements.PendingEnemies) entrants.Place(pending);
            foreach (var item in placements.Palettes) palettes.Admit(item, ref occupied);
            occupiedTriggers = placements.OccupiedSlots;
            for (int i = 0; i < triggers.Count; i++)
            {
                if (end.Triggers[i].BoundWrites != 0)
                    bounds.Request(X2GraphicsTriggerWorkPlanner.ReadCameraRequest(triggers[i], 1,
                        image.AsSpan(2 * 32768, 32768), bounds.Requested));
                if (!end.Triggers[i].Retired)
                    triggers[i] = end.Triggers[i].Retain(triggers[i]);
            }
            for (int i = triggers.Count - 1; i >= 0; i--)
                if (end.Triggers[i].Retired) triggers.RemoveAt(i);
            triggers.AddRange(placements.Added);
            clocks.Write(end.ArmorEntry);
            clocks.Write(end.HudEntry);
            clocks.Write(end.Sprites.Restored + 44); // $D2AA after RTL, with no intervening refresh.
            clocks.Write(end.SlotAcknowledgement);
            Snapshot(fields, game, end);
            checkpoints.WriteByte(game.Checkpoint);
            if (firing) SnapshotChain(links, game, chain);
            if (t == 38)
            {
                Assert.Equal("82B6D7023AFE702E226C12AB03C5071DDEE44762E3EBD4C935EF9E27C2AD1C2B", Hash(projected));
                Assert.Equal("15384832713DB375C0DF36CE78F5A13C82A52E5B7FCABA3BAB9FA10E1280809D", Hash(arrivals));
            }
            if (t == 56)
            {
                Assert.Equal(56 * 76, projected.Length);
                Assert.Equal(56 * 7 * 8, arrivals.Length);
                Assert.Equal(2101, chainLog.Length);
                Assert.Equal("3F185ECFFE530519CEC70EB3A58C5E3AEE6311DB86FC5BB051825974DBD932E9", Hash(projected));
                Assert.Equal("D40C1AF0B327BAC189E781DD3D28E217048A5C60F41FCFA1990D7EFD6FC1E236", Hash(arrivals));
            }
            if (t == 109)
            {
                Assert.Equal(109 * 76, projected.Length);
                Assert.Equal(109 * 7 * 8, arrivals.Length);
                Assert.Equal("DE7C8FFD63BAFDD3B12E966CD4ACB9B3A5CB3A8CDEC639820E42D69B7BC597F7", Hash(projected));
                Assert.Equal("685965474757A8A42862D1BC3DF9DEDA58283B8AD9ADB6259488ECEC26AC35E2", Hash(arrivals));
            }
            if (t == 315)
            {
                Assert.Equal(315 * 76, projected.Length);
                Assert.Equal(315 * 7 * 8, arrivals.Length);
                Assert.Equal(101 * 22, flightLog.Length);
                Assert.Equal("EDC2CC26C81F53C108DD320730FD12410E991EC732B85516276DDAF28AFFEF5C", Hash(projected));
                Assert.Equal("FB816C249C831DDC4A3AAB14170DA7E7F982652B91E6772DC19613B9FD8E34AB", Hash(arrivals));
            }
            if (t == 388)
            {
                Assert.Equal(388 * 76, projected.Length);
                Assert.Equal(388 * 7 * 8, arrivals.Length);
                Assert.Equal(62 * 18, robotLog.Length);
                Assert.Equal("3BBA82AD6A07366298924022A53FCA6438DF3334D43C13C06F445499D0E7E976", Hash(projected));
                Assert.Equal("8DB7494D128F9A86F0BB47416274ACA3F8B1AD798484334847194209AD7A3F5F", Hash(arrivals));
                Assert.Equal("DE447ECCACAE2006DB1A862287C2723D564610B1F9C16F08FCB9D617F7748F43", Hash(robotLog));
                Assert.Equal("2A2999060457888364432DE14AD236782AC5E72B37D63E7D80C229E759A9C630", Hash(flightLog));
                Assert.Equal("C4DAD1E93C9ABA70291C6AFD6482FEFE10EFA486FEC6A4F58A87C746B23E2BF9", Hash(chainLog));
            }
            if (t == 428)
            {
                Assert.Equal(428 * 76, projected.Length);
                Assert.Equal(428 * 7 * 8, arrivals.Length);
                Assert.Equal(92 * 18, robotLog.Length);
                Assert.Equal(6391, chainLog.Length);
                Assert.Equal("E1546667302A2F55ACDCBED94269769D269CA35351F8D8F22EA67FF4E453CBD5", Hash(projected));
                Assert.Equal("459282845EB0852D546094EF10EC205654D326F34C9EAB9CB54A19B7F41134C7", Hash(arrivals));
                Assert.Equal("97327B176D1D5E9B1559984B3CF3A9BCFF8B057E5141B9EE5A5AC315AE60DEED", Hash(robotLog));
                Assert.Equal("632807C447F0740ACE192F7D5BC7F9B9BE371EB019E75CCC13A0B224F68C6CE6", Hash(chainLog));
            }
        }

        lists.Check(568, 4186, "48AEF94AA5C9B22DAF8557899E2DE133EF71BF6687AEF5D1C72198F56A01A1CD");
        projection.Check();
        // test_x2_moth_saved_load regenerates the digests from the CPU.
        Assert.Equal(568 * 76, projected.Length);
        Assert.Equal(568 * 7 * 8, arrivals.Length);
        Assert.Equal(8212, chainLog.Length);
        Assert.Equal(1, game.Checkpoint);
        Assert.Equal("58329775B7B95558FE65BA86EFD35195ED9C72056F4873508A7559A7664C158F", Hash(projected));
        Assert.Equal("97205F39E0F99DD49D3858F18DA65F40FC004A78C30D80B959475CB1630F630D", Hash(arrivals));
        Assert.Equal("837EC781ED9ABE9176624F161C5FD534D331F9636163CFFE1E3AA940986D7F15", Hash(chainLog));
        Assert.Equal("E2A2B9CF4FDCA2997CADE313ED44F4F80EF3F3D3FC312126E17A7CC5A0E783B4", Hash(checkpoints));
    }

    private static string Hash(MemoryStream stream) => Convert.ToHexString(SHA256.HashData(stream.ToArray()));

    // Same projection as hook() in test_x2_moth_saved_load.py. Retired
    // slots contribute only the empty header. Links keep allocation order.
    private static void SnapshotChain(BinaryWriter writer, X2NormalGameplayClock game, X2StrikeChainTask task)
    {
        writer.Write(game.WeaponEnergy);
        writer.Write(task.Emission.Posted);
        writer.Write(task.Active ? byte.MaxValue : (byte)0);
        writer.Write(task.GunPose);
        writer.Write(task.Active);
        if (task.Active)
        {
            var tip = task.State;
            var sprite = task.Weapons[0];
            writer.Write(tip.Routine);
            writer.Write(tip.Phase);
            writer.Write((byte)tip.X);
            writer.Write(sprite.X!.Value);
            writer.Write((byte)tip.Y);
            writer.Write(sprite.Y);
            writer.Write(task.AnimationFlags);
            writer.Write(sprite.Flags);
            writer.Write(tip.Remaining);
            writer.Write(tip.Script);
            writer.Write(sprite.Group);
            writer.Write(task.FrameFlags);
            writer.Write(sprite.TilePage);
            writer.Write(tip.Vx);
            writer.Write(tip.Contact);
            writer.Write(tip.Material);
            writer.Write(tip.Timer);
            writer.Write((ushort)tip.RopeGunX);
        }
        for (int i = 0; i < 12; i++)
        {
            writer.Write(i < task.Links.Length);
            if (i >= task.Links.Length) continue;
            var link = task.Links[i];
            var segment = task.Segments[i];
            writer.Write(link.X!.Value);
            writer.Write(link.Y);
            writer.Write(link.Flags);
            writer.Write(segment.Remaining);
            writer.Write(segment.Script);
            writer.Write(link.Group);
            writer.Write((byte)(link.Frame | 128));
            writer.Write(link.TilePage);
        }
    }

    private static void Snapshot(BinaryWriter fields, X2NormalGameplayClock game, X2NormalDisplayResult end)
    {
        var p = game.Player;
        fields.Write(p.Mode);
        fields.Write(p.Substate);
        fields.Write((byte)p.Motion.XRaw);
        fields.Write((ushort)(p.Motion.XRaw >> 8));
        fields.Write((byte)p.Motion.YRaw);
        fields.Write((ushort)(p.Motion.YRaw >> 8));
        fields.Write(p.Animation.Flags);
        fields.Write(p.Flags11);
        fields.Write(p.Animation.Remaining);
        fields.Write(p.Animation.ScriptAddress);
        fields.Write(p.Animation.FrameFlags);
        fields.Write(p.Motion.VelocityX);
        fields.Write(p.Motion.VelocityY);
        fields.Write(p.Motion.GravityY);
        fields.Write(p.Descriptor20);
        fields.Write(p.Contacts2B);
        fields.Write(p.Contact2C);
        fields.Write(p.SideTile2D);
        fields.Write(p.Slope2E);
        fields.Write(p.Arm.Weapon33);
        fields.Write(p.Shot.Active35);
        fields.Write(game.Held);
        fields.Write(game.Pressed);
        fields.Write(p.Timers.StepTime);
        fields.Write(p.Timers.WalkGrace);
        fields.Write(p.Shot.Timer50);
        fields.Write(p.Timers.TapTime);
        fields.Write(p.Timers.DashTime);
        fields.Write(p.Timers.TapDirection);
        fields.Write(p.Timers.Tap);
        fields.Write(p.DashBoost55);
        fields.Write(p.Shot.Charge57);
        fields.Write(p.Shot.ChargeMode58);
        fields.Write(p.Arm.PaletteCountdown5A);
        fields.Write(p.Arm.PaletteTimer5B);
        fields.Write(p.Motion.AirSpeed);
        fields.Write(p.Motion.TerminalY);
        fields.Write(p.Ladder.Skip64);
        fields.Write(p.Arm.Direction69);
        fields.Write(p.Timers.DustCount);
        fields.Write(p.Motion.SurfaceDrift);
        fields.Write(p.Arm.Charged7D);
        fields.Write(p.Arm.Active7E);
        fields.Write(p.Timers.Sequence);
        fields.Write(p.Timers.SequenceTime);
        fields.Write(p.Arm.PaletteSelector82);
        fields.Write(p.Ladder.Offset86);
        fields.Write(p.FallFlags87);
        fields.Write(p.Arm.Stock8E);
        fields.Write(p.Arm.Stock8F);
        fields.Write(p.CachedFrame);
        fields.Write(p.Arm.TriggerA5);
        fields.Write(end.SubmittedQueue?.Offset ?? (byte)(game.Loader.Queue.Transfers.Length * 8));
        fields.Write(game.LogicCounter);
        fields.Write(game.Seed);
        fields.Write(game.CameraX);
        fields.Write(game.CameraY);
        fields.Write(game.BackgroundX);
        fields.Write(game.BackgroundY);
        fields.Write(end.SubmittedQueue?.Units ?? game.Loader.Queue.UsedUnits);
    }
}
