using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using XSharp.Engine.Demos;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2TeleportPlayerTests
{
    private sealed class EntrancesAttribute : TheoryAttribute
    {
        public EntrancesAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")) ||
                !Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")))
                Skip = "Set XSHARP_TEST_MOVIES and XSHARP_TEST_ROM_X2 for the two private entrances.";
        }
    }

    [Entrances]
    [InlineData("neons", 925432, "F2D875B9C12710E0D31E5489B31E0E452175663F104D130B0C473BAAECAFE1A6")]
    [InlineData("burner", 943778, "A6483131E37C57D450978E7B2C67CBB7D54254AF87048C51D9923E6D83A9FA9F")]
    public void BothEntrancesMatchEveryTeleportVisit(string variant, int work, string expected)
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var bank = image.AsSpan(0x30000, 0x8000);
        string path = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!,
            $"Moth Stage (begin with {variant}).bk2");
        var inputs = Bk2MovieFile.Read(path);
        using var movie = ZipFile.OpenRead(path);
        var start = BizHawkStart.TryRead("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C",
            movie.GetEntry("Core.bin.zst")!, includeX2Video: true);
        Assert.NotNull(start);
        var ram = start.LowRam.Span;
        ushort inventory = 0;
        for (int i = 1; i <= 10; i++)
            if ((ram[0x1FB9 + i * 2] & 64) != 0)
                inventory |= (ushort)(1 << i);

        var incoming = X2PortAdmission.Resume(start);
        Assert.NotNull(incoming);
        int cursor = 0;
        while (!incoming.Admitted)
        {
            incoming.Advance();
            cursor++;
        }
        var ready = new X2ReadyAdmission(incoming, (ushort)start.CameraY, ram[0x9FF], (byte)start.HealthCapacity);
        using var projection = new X2AirborneSearchTests.Presentation(start, image, cursor,
            variant == "burner" ? X2AirborneSearchTests.Presentation.Burner : X2AirborneSearchTests.Presentation.Neons);
        ready.Loader.Queue.Video = projection.Memory;
        while (!ready.PlayerRequested)
        {
            ready.Advance(image);
            if (!ready.PlayerRequested)
            {
                projection.Ready(start, ready);
                cursor++;
            }
        }
        // Convert the display count to a zero-based input index.
        cursor--;
        Assert.Equal(188, cursor);
        var controller = X2NormalPlayerAdmission.Decode(X2NormalPlayerAdmission.Pad(inputs[cursor++]),
            BinaryPrimitives.ReadUInt16LittleEndian(ram[0xA0E..]), BinaryPrimitives.ReadUInt16LittleEndian(ram[0x9D6..]),
            [64, 128, 32, 8, 4, 1]);
        var first = ready.DispatchPlayer(controller, inventory, bank, ram[0x1FD0]);
        var particle = new X2ChargeParticleTask(ram);
        bool arms = (ram[0x1FD0] & 2) != 0;
        using var effects = new MemoryStream();
        using var effectFields = new BinaryWriter(effects);
        using var cameras = new MemoryStream();
        using var cameraFields = new BinaryWriter(cameras);
        void RecordEffect(byte owner)
        {
            effectFields.Write(owner);
            if (!particle.Active) return;
            Assert.Equal(0xB48, particle.Address);
            foreach (int raw in new[] { particle.Origin.X.RawValue, particle.Origin.Y.RawValue })
            {
                effectFields.Write((byte)(raw >> 8));
                effectFields.Write((ushort)(raw >> 16));
            }
            effectFields.Write(particle.Flags11);
            effectFields.Write(particle.Group);
            effectFields.Write((byte)(particle.Image | 128));
        }
        void RecordCamera(X2NormalGameplayClock clock)
        {
            cameraFields.Write(clock.CameraX);
            cameraFields.Write(clock.CameraY);
            cameraFields.Write(clock.BackgroundX);
            cameraFields.Write(clock.BackgroundY);
        }
        var player = new X2TeleportPlayer(first, inventory, (ushort)(start.PlayerX256 >> 8), start.PlayerY256, ram[0xA3C]);
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        int sum = 0;
        var terrain = X2LatePlayerWorkPlannerTests.StageForeground(1);
        var run = X2NormalGameplayClock.FromSpawn(ready, controller, first, player, ram, [64, 128, 32, 8, 4, 1], terrain);
        var bounds = new X2CameraBoundsControl();
        bounds.Initialize(new(0, 2048, 512, 760), new(0, 2048, 512, 760));
        X2GraphicsTrigger[] locks = [];
        X2PaletteUploadTask? palette = null;
        ushort paletteLink = 0;
        bool setup = false;
        int[] PaletteWork()
        {
            if (palette == null) return [];
            if (setup)
            {
                setup = false;
                return [X2SmallObjectWorkPlanner.StartPalette(0, 1, linked: true).IntrinsicMasterCycles];
            }
            return [palette.Visit(run.Loader.Queue, image.AsSpan(5 * 32768, 32768),
                image.AsSpan(6 * 32768, 32768), 1, (ushort)(run.Player.Motion.XRaw >> 8),
                (ushort)(run.Player.Motion.YRaw >> 8), 26).IntrinsicMasterCycles];
        }

        var items = new byte[0x300];
        X2TriggerPlacementBuffer Search(ushort? enemies, ulong occupiedSlots) =>
            new((ushort)(locks.Length == 0 ? 0 : 1), enemies, true,
                occupiedSlots, paletteLink == 0 ? [] : [paletteLink]);

        // Consecutive pre-instruction arrivals at $CF49, $D25A, $812B.
        // Retain both original held-input endpoints and extend the first
        // route through the burst, debris flight, hop and air dash.
        using var arrivals = new MemoryStream();
        using var arrival = new BinaryWriter(arrivals);
        void RecordTiming(int pass, X2NormalDisplayResult end)
        {
            int limit = variant == "neons" ? 287 : 179;
            if (pass > limit) return;
            arrival.Write(end.ArmorEntry);
            arrival.Write(end.HudEntry);
            arrival.Write(end.SlotAcknowledgement);
            if (variant == "burner" && pass == 179)
                Assert.Equal("C442A5F0178CBB758EF5FF66D32F903E47D9C0F43B1D27AF1542C1C1A06B55A2",
                    Convert.ToHexString(SHA256.HashData(arrivals.ToArray())));
            if (variant == "neons" && pass == 287)
                Assert.Equal("2BBA1EAA77E6CF3BD752FC5654B9BABC195F14F38D3EB2A05E89E99E90076CA0",
                    Convert.ToHexString(SHA256.HashData(arrivals.ToArray())));
            if (variant == "neons" && pass == 268)
                Assert.Equal("B95FA98EB892CFC312E493519A4C501E70FB4769041FFB1E71CFE9DD2D9F628B",
                    Convert.ToHexString(SHA256.HashData(arrivals.ToArray())));
            if (variant == "neons" && pass == 254)
                Assert.Equal("030F9C1084433D3816EE7A945AC4832DEB1B368D5DE26EB7C5BE6E4CA4D5E37F",
                    Convert.ToHexString(SHA256.HashData(arrivals.ToArray())));
            if (pass == (variant == "neons" ? 239 : 152))
                Assert.Equal(variant == "neons"
                    ? "9935B484EFA4FC3195A7CACA66924F3EC7FBC57195822D457FE7BDFC805F8D09"
                    : "138E54472CEEBA2A609325B5D0C1CA5CFF4900C2FDFE0D511BC8C1DA6B849628",
                    Convert.ToHexString(SHA256.HashData(arrivals.ToArray())));
        }
        void Accept(X2TriggerPlacementBuffer pool, X2NormalDisplayResult end)
        {
            Assert.False(end.Discarded);
            if (locks.Length != 0)
            {
                var visit = Assert.Single(end.Triggers);
                var actor = Assert.Single(locks);
                if (visit.BoundWrites != 0)
                    bounds.Request(X2GraphicsTriggerWorkPlanner.ReadCameraRequest(actor, 1,
                        image.AsSpan(2 * 32768, 32768), bounds.Requested));
                if (visit.Retired) locks = [];
                else locks[0] = visit.Retain(actor);
            }
            if (pool.Added.Count != 0)
            {
                Assert.Empty(locks);
                locks = [Assert.Single(pool.Added)];
            }
            if (pool.Palettes.Count != 0)
            {
                Assert.Null(palette);
                var actor = Assert.Single(pool.Palettes);
                Assert.Equal(new X2PalettePlacement(0, 0x20, 128, 896, 0xFA07), actor);
                paletteLink = actor.PlacementAddress;
                palette = new(actor.Selector);
                setup = true;
            }
        }
        using var lists = new X2AirborneSearchTests.SpriteLists(projection);
        void Finish(int pass)
        {
            run.TrackCamera(bounds);
            var pool = Search(null, palette == null ? 0UL : 1UL);
            X2Cx4SpriteRecord[] front = particle.Submitted ? [particle.Sprite] : [];
            byte[] counts = [0, 0, (byte)front.Length, 0, 0, 0];
            lists.Append(run, front, [], counts);
            var end = run.CompleteDisplay(image, 1, PaletteWork(), locks, 26, 26, true,
                front, [], true, true, placements: pool, itemSlots: items, priorityCounts: counts);
            Accept(pool, end);
            Assert.Equal(pass >= 33, locks.Length > 0);
            Assert.Equal(pass >= 37, palette != null);
            if (pass == 39) Assert.Equal((0x8128, 12), ((int)palette!.Instruction, (int)palette.Remaining));
            RecordTiming(pass, end);
        }
        Assert.Equal(first.Weapon, run.Player.Arm.Weapon33);
        Assert.Equal(ram[0xA41], run.Player.Arm.Direction69);
        Assert.Equal(player.Charge, run.Player.ArmCharge);
        Finish(1);
        X2NmiAudioState audio = (controller.Pressed & 0x30) != 0 ? new(true, true, 3) : default;
        void Position(int raw)
        {
            writer.Write((byte)raw);
            writer.Write((ushort)(raw >> 8));
        }
        for (int n = 2; n <= 69; n++)
        {
            var admission = run.BeginDisplay(X2NormalPlayerAdmission.Pad(inputs[cursor++]), audio);
            Assert.NotNull(admission);
            byte oldStep = player.Step;
            byte oldPhase = player.Charge.Phase;
            var visit = run.DispatchTeleport(player, bank, terrain, particle, 26, ram[0x1FD0]);
            Assert.Equal(player.Weapon, run.Player.Arm.Weapon33);
            Assert.Equal(player.Charge, run.Player.ArmCharge);
            Assert.Equal(0, run.Player.Shot.Timer50);
            audio = oldStep == 0 ? new(true, true, 0x10) : oldPhase == 2 && player.Charge.Phase == 4 ? new(true, true, 2) : (run.Pressed & 0x30) != 0 ? new(true, true, 3) : default;
            RecordEffect(run.Player.Arm.TriggerA5);
            sum += visit.IntrinsicMasterCycles;
            if (n == 2) Assert.Equal(variant == "neons" ? 12614 : 12700, visit.IntrinsicMasterCycles);
            Assert.Equal(n < 60 ? 0 : 4, player.Contacts);
            Assert.Equal(n < 61 ? 2 : n < 69 ? 4 : 0, player.Step);
            Assert.Equal(n < 69 ? 0x22 : 0, player.Action);
            writer.Write(visit.IntrinsicMasterCycles);
            writer.Write(player.Action);
            writer.Write(player.Step);
            Position(visit.RequestedYRaw);
            writer.Write(player.Animation.Remaining);
            writer.Write(player.Animation.ScriptAddress);
            writer.Write(player.Animation.FrameFlags);
            writer.Write(player.Weapon);
            writer.Write(player.Charge.Counter);
            writer.Write(player.Charge.Phase);
            writer.Write(player.Charge.PaletteTimer);
            writer.Write(player.Charge.PaletteLevel);
            writer.Write(player.Charge.PaletteIndex);
            writer.Write(player.Skip);
            writer.Write((byte)visit.Queue.Transfers.Length);
            writer.Write(visit.Queue.UsedUnits);
            writer.Write(visit.Queue.PlayerPaletteRequests);
            Position(player.YRaw);
            writer.Write(player.Contacts);
            Finish(n);
        }
        Assert.Equal(work, sum);
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(stream.ToArray())));
        Assert.Throws<InvalidOperationException>(() => player.Visit(default, [], terrain));

        Assert.Equal(212, run.LogicCounter);
        Assert.Equal(760, run.CameraY);
        Assert.Equal(380, run.BackgroundY);
        Assert.Equal(player.Landed(0x3B).Motion, run.Player.Motion);
        Assert.NotNull(palette);
        var charge = new XSharp.Engine.Players.X2BusterChargeControl();
        charge.Restore(player.Charge);
        int[] costs = variant == "neons"
            ? [30328, 17490, 48472, 23758, 18936, 18564, 18384, 20036, 18282,
                13462, 18280, 20080, 18268, 13332, 18174, 20390, 18152, 13332,
                18150, 20428, 18152, 13462, 18280, 19862, 18218, 13398, 18216,
                20286]
            : [30248, 42898, 22952, 19580, 23986, 12780, 18962, 19354, 18964,
                12780, 18962, 19398, 18950, 12650, 18832, 19596, 18970, 12650,
                18832, 19746, 18964, 12780, 18962, 19180, 18900, 12716, 25786];
        Assert.Equal(5, first.ArmorSlots);
        ulong occupied = 1;
        int late = 0;
        int[] ramp = variant == "neons"
            ? [943, 941, 939, 938, 936, 934, 933, 931, 929]
            : [942, 940, 938, 937, 935, 933, 931, 930, 928];
        using var dispatches = new MemoryStream();
        using var fields = new BinaryWriter(dispatches);
        var admissions = new List<X2PendingEnemy>();
        var pages = new X2AirborneSearchTests.ActorPages(ram[0x1FAD],
            ram[0x40] == 0 ? ram[0x1F18] : null, ram[0x98]);
        using var entrants = new Entrants(terrain, pages);
        for (int slot = 0; slot < 40; slot++)
            entrants.FractionsY[slot] = ram[0x1818 + 32 * slot + 7];
        var sprites = new X2Cx4SpriteRecord[64];
        var handlers = new int[40];
        // Retain the same placement mask for the dash effects, supports
        // and newly admitted guard through the following jump.
        bool neons = variant == "neons";
        lists.Check(69, 255, "8D4C5C1A164B277E69295FC3105B94CC69CA24DBC7798A5C3AD85402D0A76BF2");
        int heldEnd = neons ? 239 : 152;
        int last = neons ? heldEnd : 179;
        using var release = new MemoryStream();
        using var states = new BinaryWriter(release);
        using var points = new MemoryStream();
        using var visits = new BinaryWriter(points);
        void CheckEffectAndCamera()
        {
            Assert.Equal(neons
                ? "BB158F8ACE52A5CEA06902B8FFA94A3579708D1DB84649E8A02F9305DC7FED9C"
                : "B067D5B85B48267A96F6A3EF67A4ECAB3F76AD91DA5D121747FEB1F5E7CB57E2",
                Convert.ToHexString(SHA256.HashData(effects.ToArray())));
            Assert.Equal(neons
                ? "E2D7915397C9BF9AF85A69C36FBEE462ED32269EBCD4792D12C7458581EC76B5"
                : "2509EB71DCD3C3CC8F3E7863BAF84B2E17A2CB785A45BFABD0E85E3930E26B0A",
                Convert.ToHexString(SHA256.HashData(cameras.ToArray())));
        }

        void CheckHeldPrefix()
        {
            Assert.Equal(neons ? 200 : 150, charge.Snapshot.Counter);
            Assert.Equal(neons ? 10 : 8, charge.Snapshot.Phase);
            Assert.Equal(neons ? 2 : 1, charge.Snapshot.FirstStored);
            Assert.Equal(charge.Snapshot.FirstStored, charge.Snapshot.SecondStored);
            Assert.Equal(neons
                ? "DCA300D4D1A2900DC3C9774A74B9B6E9DBC211BE7975702129245142248E70DF"
                : "2BB1550E6FE7150991C058BB5BAD3FCBA9BD88DD5A97265BAF47775A30254612",
                Convert.ToHexString(SHA256.HashData(dispatches.ToArray())));
            Assert.Equal(neons
                ? "3C2B3E211CE6A4014251D2334A5C411DDBE02FD3E10E39A90567EEF9AC668279"
                : "55F38BFE0D0C0C94CC6710C57471D7A4E22A13923DD39BCD8CA58F8421B73D2D",
                entrants.Digest());
            if (!neons) CheckEffectAndCamera();
        }

        var burner = new X2AirborneBurnerTask(new(0x10D8, ram[0x10DC], ram[0x10DF]));
        for (int i = 0; i <= last - 70; i++)
        {
            Assert.NotNull(run.BeginDisplay(X2NormalPlayerAdmission.Pad(inputs[cursor++]), audio));
            var prior = run.Player;
            long stageEntry = run.Clock.MasterCycles;
            bool special = player.Weapon == 0x10 && (burner.Active || charge.Charging && (run.Held & 0x4000) == 0);
            var next = special
                ? run.DispatchAirborneBurner(burner, occupied, terrain, charge, arms, image.AsSpan(5 * 32768, 32768))
                : run.DispatchChargingPlayer(occupied, terrain, charge, arms);
            if (!special)
            {
                Assert.Equal(player.Weapon, next.Player.Arm.Weapon33);
                Assert.Equal(charge.Snapshot, next.Player.ArmCharge);
                Assert.Equal(255, next.Player.Shot.Timer50);
                Assert.Equal(next.Player.Arm, run.Player.Arm);
            }
            X2NormalStageTasks.AllocateEffects(prior, next, entrants.Effects, entrants.FractionsY);
            audio = next.RefreshArmor && next.Player.Mode is 0x14 or 0x54 or 6 ? new(true, true, 10) :
                // $97DB from a stride executes $9827 in this same player call.
                (prior.Mode == 4 && next.Player.Mode == 6 && next.Player.Substate == 2 ||
                 prior.Mode == 6 && prior.Substate == 0) ? new(true, true, 8) :
                prior.Mode == 8 && prior.Contacts2B == 4 ? new(true, true, 9) : default;
            if (special) audio = burner.Audio;
            byte floorState = run.Player.Mode is 6 or 8 or 0x54 or 0x5E or 0x56 ? (byte)8 : (byte)0;
            entrants.Small = next.SmallSlots;
            long early = run.Clock.MasterCycles;
            entrants.Visit(run, floorState, image, weapons: burner.Carrier is { } carrier ? [carrier] : []);
            var result = run.ResolveChargingPlayer(floorState, 0, terrain, particle, charge.Snapshot, 16, arms,
                [.. entrants.EnemyWork], special ? [burner.HandlerMasterCycles] : []);
            if (special)
            {
                visits.Write(stageEntry);
                visits.Write(early);
                visits.Write(run.Clock.MasterCycles);
                var p = run.Player;
                foreach (int z in new[] { p.Motion.XRaw, p.Motion.YRaw })
                {
                    states.Write((byte)z);
                    states.Write((ushort)(z >> 8));
                }
                states.Write(p.Mode);
                states.Write(p.Substate);
                states.Write(p.Animation.Remaining);
                states.Write(p.Animation.ScriptAddress);
                states.Write(p.Animation.Flags);
                states.Write(p.Animation.FrameFlags);
                states.Write(p.Contacts2B);
                states.Write(p.DamageGate8A);
                states.Write(p.Timers.DashTime);
                states.Write(p.Arm.Charged7D);
                states.Write(p.Shot.Active35);
                var stock = charge.Snapshot;
                states.Write(stock.Counter);
                states.Write(stock.Phase);
                states.Write(stock.FirstStored);
                states.Write(stock.SecondStored);
                states.Write(burner.Active);
                states.Write(burner.CanDamage);
                states.Write(burner.Sprite?.Frame ?? byte.MaxValue);
            }
            RecordEffect(run.Player.Arm.TriggerA5);
            fields.Write(next.IntrinsicMasterCycles);
            fields.Write(result.IntrinsicMasterCycles);
            fields.Write((int)run.Player.Motion.XRaw);
            fields.Write((int)run.Player.Motion.YRaw);
            fields.Write((byte)run.Player.Mode);
            fields.Write((byte)run.Player.Substate);
            fields.Write((byte)run.Player.Contacts2B);
            if (i < costs.Length)
            {
                Assert.Equal(costs[i], next.IntrinsicMasterCycles);
                late += result.IntrinsicMasterCycles;
                bool jump = i == costs.Length - 1;
                Assert.Equal(jump ? 0 : 4, run.Player.Contacts2B);
                int height = i < 10 ? 943 : i >= 10 + ramp.Length ? 927 : ramp[i - 10];
                Assert.Equal(height << 8, run.Player.Motion.YRaw);
                if (jump) Assert.Equal(6, run.Player.Mode);
            }
            run.TrackCamera(bounds);
            if (special) visits.Write(run.Clock.MasterCycles);
            RecordCamera(run);
            var supports = entrants.VisitSupports(run, image.AsSpan(0x2F * 32768, 32768));
            occupied = entrants.Small;
            int count = 0;
            if (burner.Sprite is { } flame) sprites[count++] = flame;
            if (entrants.ShieldSprite is { } shield) sprites[count++] = shield;
            int visited = X2NormalStageTasks.VisitEffects(run, entrants.Effects, entrants.FractionsY, ref occupied,
                handlers, sprites, ref count, out int sparks);
            // Charge and body are in $EA, ahead of small-object sparks.
            // The shield is on $E9, before small-object dust.
            int front = count - sparks;
            int extra = (particle.Submitted ? 1 : 0) + (entrants.DiskSprite.HasValue ? 1 : 0);
            sprites.AsSpan(front, sparks).CopyTo(sprites.AsSpan(front + extra));
            count = front;
            if (particle.Submitted) sprites[count++] = particle.Sprite;
            if (entrants.DiskSprite is { } disk) sprites[count++] = disk;
            count += sparks;
            var placements = Search(entrants.Occupied, occupied);
            byte[] counts = [0, (byte)front, (byte)(count - front), (byte)entrants.Behind.Count, 0, 0];
            var behind = entrants.Behind.ToArray();
            lists.Append(run, sprites.AsSpan(0, count), behind, counts);
            var end = run.CompleteDisplay(image, 1, [.. PaletteWork(), .. supports, .. handlers.AsSpan(0, visited)],
                locks, 26, 26, true, sprites.AsSpan(0, count), behind,
                previousResident: true, commandResident: true, placements: placements,
                enemyLinks: entrants.Links, itemSlots: items,
                priorityCounts: counts);
            Accept(placements, end);
            RecordTiming(i + 70, end);
            if (i + 70 == heldEnd) CheckHeldPrefix();
            foreach (var entry in placements.PendingEnemies)
            {
                Assert.Equal(admissions.Count switch { 0 => costs.Length + 2, 1 or 2 => 188 - 70, _ => 208 - 70 }, i);
                admissions.Add(entry);
                entrants.Place(entry);
            }
            Assert.Equal(placements.OccupiedEnemies!.Value, entrants.Occupied);
            if (i == costs.Length + 28)
            {
                Assert.Equal(8, run.Player.Mode);
                Assert.Equal(4, run.Player.Contacts2B);
                Assert.Equal(67 + costs.Length + 29, charge.Snapshot.Counter);
            }
            Assert.False(end.Discarded);
        }
        Assert.Equal(variant == "neons" ? 470066 : 449370, late);
        Assert.Equal(neons ? 4 : 1, admissions.Count);
        Assert.Equal(new X2PendingEnemy(0, 0x11, 0, 373, 872, 0xFA0C), admissions[0]);
        if (neons)
        {
            Assert.Equal(new X2PendingEnemy(1, 0x11, 0, 661, 864, 0xFA11), admissions[1]);
            Assert.Equal(new X2PendingEnemy(2, 0x11, 0, 643, 880, 0xFA16), admissions[2]);
            Assert.Equal(new X2PendingEnemy(0, 0x49, 0, 720, 896, 0xFA1B), admissions[3]);
        }
        if (neons)
        {
            // The visible charge is released with jump after entering the
            // air dash. The two action changes precede vertical movement.
            Assert.NotNull(run.BeginDisplay(X2NormalPlayerAdmission.Pad(inputs[cursor++])));
            var next = run.DispatchChargingPlayer(occupied, terrain, charge, arms);
            Assert.Equal(22634, next.IntrinsicMasterCycles);
            Assert.Equal(0x4E, run.Player.Mode);
            Assert.Equal(0, run.Player.Substate);
            Assert.Equal(0xA3F3, run.Player.Animation.ScriptAddress);
            Assert.Equal(2, run.Player.Animation.Remaining);
            Assert.Equal(0x52, run.Player.CachedFrame);
            Assert.Equal(159011, run.Player.Motion.XRaw);
            Assert.Equal(223521, run.Player.Motion.YRaw);
            Assert.Equal(0x375, run.Player.Motion.VelocityX);
            Assert.Equal(0x553, run.Player.Motion.VelocityY);
            Assert.Equal(0x178, run.Player.Motion.AirSpeed);
            Assert.Equal(0, charge.Snapshot.Phase);
            Assert.Equal(1, run.Player.Arm.PaletteCountdown5A);
            Assert.Equal(2, run.Player.Arm.Stock8E);
            Assert.Equal(2, run.Player.Arm.Stock8F);
            Assert.Null(next.ArmRequest);
            entrants.RestartDigest();
            entrants.Small = next.SmallSlots;
            entrants.Visit(run, 8, image);
            occupied = entrants.Small;
            var contact = run.ResolveChargingPlayer(8, 0, terrain, particle, charge.Snapshot, 16, arms, [.. entrants.EnemyWork]);
            RecordEffect(run.Player.Arm.TriggerA5);
            Assert.False(particle.Active);
            Assert.Equal(580, particle.HandlerMasterCycles);
            Assert.Equal(0, run.Player.Arm.TriggerA5);
            Assert.Equal(12044, contact.IntrinsicMasterCycles);
            for (int slot = 0; slot < 40; slot++)
                if (entrants.Effects[slot]?.Id == 0x0B && run.Player.Mode is not (0x14 or 0x54))
                    occupied &= ~(1UL << slot);
            lists.Check(170, 1257, "7192756B998376A9373C8BCCA3D352B4DF3009859A8923E1A4CBC7699B59C8FE");
            CheckReleasedShot(run, bounds, image, inputs, cursor, ram, entrants, occupied, terrain, items,
                RecordCamera, palette, RecordTiming, projection);
        }

        if (neons)
            CheckEffectAndCamera();
        else
        {
            Assert.False(burner.Active);
            Assert.Equal(8, run.Player.Mode);
            Assert.Equal(0, run.Player.DamageGate8A);
            Assert.Equal("758F4BD08DA776FDBF67CE96360CEAEF7FC28EDEC712619E296ECACD8B4EC623", entrants.Digest());
            Assert.Equal("D23B92E8809C98745A2A44D280362F2283A5A356A2D9189C59AC411AB732A59C",
                Convert.ToHexString(SHA256.HashData(effects.ToArray())));
            Assert.Equal("FAE90253A19109F66C0469CFF46A04322753AC6D2CE8E55F8885499E78E1BDDD",
                Convert.ToHexString(SHA256.HashData(cameras.ToArray())));
            Assert.Equal("1EBD04E5CA8D69479E4D4E4E1CE339652F432E070C6796C1310FBC89807B5238",
                Convert.ToHexString(SHA256.HashData(points.ToArray())));
            Assert.Equal("90599A01DCC5A5312B229982DCE4C4DE74D33FA7FD5E3004B5DE28B026447C5B",
                Convert.ToHexString(SHA256.HashData(release.ToArray())));
            lists.Check(110, 716, "0B217693ABECFEE4BD0D60B2A0DE245B1C3C617CAD8C444EED94313DAE11A531");
            Assert.Empty(locks);
            VerifyRecovery(run, bounds, image, inputs, cursor, terrain, entrants, occupied, palette,
                paletteLink, items, audio, ram, burner.ReleasedSlot, particle, projection);
        }
        projection.Check();
    }

    [Theory]
    [InlineData(48, 0, 4)]
    [InlineData(64, 0, 6)]
    [InlineData(64, 4, 6)]
    [InlineData(80, 0, 8)]
    public void TeleportCatchesTheSurfaceAfterMotionAndChangesStepOnTheNextCall(int floor, byte skip, int requests)
    {
        var first = X2SpawnDispatch.Measure(default, 0, [], 0);
        var player = new X2TeleportPlayer(first, 0, 64, 16 * 256 + 77, skip);
        byte Tile(ushort x, ushort y) => y >= floor ? (byte)0x33 : (byte)0;
        for (int n = 1; n <= requests; n++)
        {
            var before = player.Pose(0);
            Assert.Equal(n == 1 ? 0 : -0x800, before.Motion.VelocityY);
            Assert.Equal(player.Skip, before.Ladder.Skip64);
            Assert.Equal(player.Skip == 0 ? 0x40 : 0, before.Motion.GravityY);
            var result = player.Visit(default, [], Tile);
            Assert.Equal(n == requests ? 4 : 2, player.Step);
            Assert.Equal(n >= requests - 1 ? 4 : 0, player.Contacts);
            if (n < requests)
            {
                Assert.Empty(result.Queue.Transfers.ToArray());
                Assert.Equal(16 * 256 + 77 + (n - 1) * 2048, result.RequestedYRaw);
            }
        }
        Assert.Equal((floor - 17) * 256 + 77, player.YRaw);
        Assert.Equal(0x3D, player.Animation.FrameFlags);
    }
}
