using System.Security.Cryptography;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2TeleportPlayerTests
{
    // CPU observations after the regular actor pass include the arm before
    // its first active visit, the support contact and the falling body.
    private static void CheckReleasedShot(X2NormalGameplayClock run, X2CameraBoundsControl bounds,
        byte[] image, DemoMovie inputs, int cursor, ReadOnlySpan<byte> ram, Entrants entrants, ulong occupied,
        Func<ushort, ushort, byte> terrain, byte[] items, Action<X2NormalGameplayClock> recordCamera,
        X2PaletteUploadTask palette, Action<int, X2NormalDisplayResult> recordTiming,
        X2AirborneSearchTests.Presentation projection)
    {
        int AdvancePalette() => palette.Visit(run.Loader.Queue, image.AsSpan(5 * 32768, 32768),
            image.AsSpan(6 * 32768, 32768), 1, (ushort)(run.Player.Motion.XRaw >> 8),
            (ushort)(run.Player.Motion.YRaw >> 8), 26).IntrinsicMasterCycles;

        using var tracked = new MemoryStream();
        using var fields = new BinaryWriter(tracked);
        using var armSlots = new MemoryStream();
        using var pieces = new MemoryStream();
        using var small = new BinaryWriter(pieces);
        entrants.RecordFragments(small);
        using var owners = new MemoryStream();
        using var slots = new BinaryWriter(owners);
        entrants.RecordSmallOwners(slots, null);
        using var weapon = new BinaryWriter(armSlots);
        void RecordPlayer(int visit)
        {
            var p = run.Player;
            fields.Write((ushort)visit);
            fields.Write(p.Mode);
            fields.Write(p.Substate);
            void Coordinate(int n)
            {
                fields.Write((byte)n);
                fields.Write((ushort)(n >> 8));
            }
            Coordinate(p.Motion.XRaw);
            Coordinate(p.Motion.YRaw);
            fields.Write((short)p.Motion.VelocityX);
            fields.Write((short)p.Motion.VelocityY);
            fields.Write(p.Animation.Remaining);
            fields.Write(p.Animation.ScriptAddress);
            fields.Write(p.Flags11);
            fields.Write(p.Animation.FrameFlags);
            fields.Write(p.Animation.Flags);
            fields.Write(p.Contacts2B);
            fields.Write(p.Shot.Active35);
            fields.Write(p.Timers.TapTime);
            fields.Write(p.Timers.DashTime);
            fields.Write(p.DashBoost55);
            fields.Write(p.Arm.PaletteCountdown5A);
            fields.Write(p.Arm.PaletteTimer5B);
            fields.Write(p.Arm.Charged7D);
            fields.Write(p.Arm.Active7E);
            fields.Write(p.Arm.Stock8E);
            fields.Write(p.Arm.Stock8F);
            fields.Write(p.Arm.PaletteSelector82);
            fields.Write(p.FallFlags87);
            fields.Write(p.Arm.TriggerA5);
            fields.Write((byte)(run.Loader.Queue.Transfers.Length * 8));
            fields.Write((byte)run.Loader.Queue.UsedUnits);
        }
        Assert.Equal(0, run.Player.Arm.TriggerA5);
        X2GraphicsTrigger[] triggers = [];
        X2TracerPlacement? tracer = null;
        RecordPlayer(240);
        weapon.Write((byte)255);
        run.TrackCamera(bounds);
        recordCamera(run);
        var nextWave = new X2TriggerPlacementBuffer(0, entrants.Occupied, queuePendingEnemies: true);
        var supports0 = entrants.VisitSupports(run, image.AsSpan(0x2F * 32768, 32768));
        int count0 = 0;
        var sprites0 = new X2Cx4SpriteRecord[48];
        var costs0 = new int[40];
        if (entrants.ShieldSprite is { } shield) sprites0[count0++] = shield;
        int active0 = X2NormalStageTasks.VisitEffects(run, entrants.Effects, entrants.FractionsY, ref occupied,
            costs0, sprites0, ref count0, out int sparks0);
        int front0 = count0 - sparks0;
        if (entrants.DiskSprite is { } disk)
        {
            sprites0.AsSpan(front0, sparks0).CopyTo(sprites0.AsSpan(front0 + 1));
            sprites0[front0] = disk;
            count0++;
        }
        using var lists = new X2AirborneSearchTests.SpriteLists(projection);
        byte[] counts0 = [0, (byte)front0, (byte)(count0 - front0), (byte)entrants.Behind.Count, 0, 0];
        var behind0 = entrants.Behind.ToArray();
        lists.Append(run, sprites0.AsSpan(0, count0), behind0, counts0);
        var finish = run.CompleteDisplay(image, 1, [AdvancePalette(), .. supports0, .. costs0.AsSpan(0, active0)], [], 26, 26, true, sprites0.AsSpan(0, count0), behind0,
            priorityCounts: counts0,
            previousResident: true, commandResident: true, placements: nextWave,
            enemyLinks: entrants.Links, itemSlots: items);
        recordTiming(240, finish);
        Assert.Empty(nextWave.PendingEnemies);
        Assert.False(finish.Discarded);
        var task = new X2AirborneBusterTask(ram);
        Queue<byte> commands = new();
        commands.Enqueue(3);
        for (int visit = 241; visit <= 287; visit++)
        {
            // One request per ready NMI. The stored-shot cue and air
            // dash can both enter the queue on the same player visit.
            X2NmiAudioState audio = commands.TryDequeue(out byte command) ? new(true, true, command) : default;
            Assert.NotNull(run.BeginDisplay(X2NormalPlayerAdmission.Pad(inputs[cursor++]), audio));
            var previousPlayer = run.Player;
            var flight = run.DispatchAirborneBuster(task, occupied, terrain, out var dispatch);
            X2NormalStageTasks.AllocateEffects(previousPlayer, dispatch, entrants.Effects, entrants.FractionsY);
            if (flight.Launch is { First: true } launch) commands.Enqueue(launch.Sound);
            if (flight.Display.NotifyStoredShot) commands.Enqueue(7);
            if (dispatch.RefreshArmor && dispatch.Player.Mode == 0x54) commands.Enqueue(10);
            entrants.Small = dispatch.SmallSlots;
            Assert.InRange(flight.Weapons.Length, 0, 1);
            entrants.Visit(run, 8, image, task, flight.Weapons.IsEmpty ? null : flight.Weapons[0].PrimaryHitbox,
                task.WeaponMask != 0 ? flight.Weapons : []);
            if (entrants.StartedBurst) commands.Enqueue(0x23);
            occupied = entrants.Small;
            run.ResolvePlayer(8, 0, terrain, flight.WeaponHandlers, pool0D18: [.. entrants.EnemyWork]);
            RecordPlayer(visit);
            if (task.WeaponMask != 0)
            {
                var shot = flight.Weapons[0];
                weapon.Write((byte)3);
                weapon.Write((byte)shot.XRaw);
                weapon.Write((ushort)(shot.XRaw >> 8));
                weapon.Write((byte)shot.YRaw);
                weapon.Write((ushort)(shot.YRaw >> 8));
                weapon.Write(shot.VelocityX);
                weapon.Write(shot.VelocityY);
                weapon.Write(shot.Flags);
                weapon.Write(shot.Selector);
                weapon.Write(shot.Group);
                weapon.Write(shot.Image);
                weapon.Write(shot.Remaining);
            }
            weapon.Write((byte)255);
            run.TrackCamera(bounds);
            recordCamera(run);
            entrants.VisitExplosion(run, ref occupied, image.AsSpan(0x2F * 32768, 32768));
            entrants.RecordFragments(small);
            int extra = 0;
            int active = X2NormalStageTasks.VisitEffects(run, entrants.Effects, entrants.FractionsY,
                ref occupied, costs0, sprites0, ref extra, out int sparks);
            Assert.Equal(extra, sparks);
            int[] markerCosts = [];
            if (tracer is { } live)
            {
                markerCosts = [X2SmallObjectWorkPlanner.ItemTracerMarker(live.X, live.Y, run.CameraX,
                    run.CameraY, true, out bool gone)];
                Assert.False(gone);
            }
            var supports = entrants.VisitSupports(run, image.AsSpan(0x2F * 32768, 32768));
            byte[] counts = flight.PriorityCounts.ToArray();
            List<X2Cx4SpriteRecord> front = [.. flight.BeforePlayer];
            if (entrants.ShieldSprite is { } h) { front.Insert(counts[1], h); counts[1]++; }
            if (entrants.DiskSprite is { } d) { front.Add(d); counts[2]++; }
            if (entrants.FlashSprite is { } flash) { front.Insert(counts[1], flash); counts[1]++; }
            front.AddRange(entrants.Chips);
            counts[2] += (byte)entrants.Chips.Count;
            front.AddRange(sprites0.AsSpan(0, extra));
            counts[2] += (byte)extra;
            counts[3] += (byte)entrants.Behind.Count;
            var scan = new X2TriggerPlacementBuffer((ushort)((1 << triggers.Length) - 1),
                entrants.Occupied, queuePendingEnemies: true, occupiedSmall: occupied,
                smallLinks: tracer is { } found ? [found.PlacementAddress] : []);
            var before = front.ToArray();
            X2Cx4SpriteRecord[] after = [.. flight.AfterPlayer, .. entrants.Behind];
            lists.Append(run, before, after, counts);
            var end = run.CompleteDisplay(image, 1, [AdvancePalette(), .. supports, .. entrants.BurstCosts, .. markerCosts, .. costs0.AsSpan(0, active), .. flight.EffectHandlers], triggers, 26, 26, true,
                before, after, previousResident: true, commandResident: true,
                placements: scan, enemyLinks: entrants.Links, priorityCounts: counts, itemSlots: items);
            recordTiming(visit, end);
            for (int i = 0; i < triggers.Length; i++)
            {
                Assert.False(end.Triggers[i].Retired);
                triggers[i] = end.Triggers[i].Retain(triggers[i]);
            }
            if (scan.Markers.Count != 0)
            {
                Assert.Null(tracer);
                tracer = Assert.Single(scan.Markers);
                occupied = scan.OccupiedSmall!.Value;
            }
            entrants.RecordSmallOwners(slots, tracer);
            if (!scan.ItemSlots.IsEmpty) scan.ItemSlots.CopyTo(items);
            triggers = [.. triggers, .. scan.Added];
            Assert.False(end.Discarded);
            Assert.Empty(scan.PendingEnemies);
        }
        lists.Check(48, 449, "270005118760AC296D9DD6CEF3965928CA9B17635053B8B334251D14ABF8070F");
        Assert.Empty(commands);
        Assert.Equal(1, entrants.SupportsReleased);
        Assert.Equal(1, entrants.BodiesDepleted);
        Assert.Equal(new X2TracerPlacement(1, 816, 768, 0xFA25), tracer);
        Assert.Equal(2, triggers.Length);
        Assert.Equal(0xFFUL, occupied);
        Assert.Equal("3659461B6460B742DF2066EFCA915A3BEB243581C5303792E47152E8E96E8565",
            Convert.ToHexString(SHA256.HashData(owners.ToArray())));
        Assert.Equal("4B8BC954B997E50E16569FBC3B8789AAC5E31FD5691388EC51209639DD53B9CE",
            Convert.ToHexString(SHA256.HashData(pieces.ToArray())));

        Assert.Equal("5CDFD963BB08D60D911A6A83E6447C3106FC3E96C1E47384C2E8D569D3823C8D",
            Convert.ToHexString(SHA256.HashData(tracked.ToArray())));
        Assert.Equal("8A794D2A28567222A11E14773DF92B3CAD593BC575360640BB475CECCDF4E872",
            Convert.ToHexString(SHA256.HashData(armSlots.ToArray())));
        Assert.Equal("B549A5C5D30B32094E825610D6AAAFE8A31E5AE43D9807FA76A3DA943CB1A537",
            entrants.Digest());
        Assert.Equal((0x812E, 4), ((int)palette.Instruction, (int)palette.Remaining));
        X2AirborneSearchTests.VerifyWindow(run, task, bounds, image, entrants.Transfer(run.Seed),
            occupied, triggers, items, palette, entryPalette: true, stored: true, inputs, tracer.Value, cursor, ram[0x1FB3],
            new(ram[0x9FF], ram[0x1FD1], ram[0x1FD3], ram[0x1F1D] != 0), projection);
    }
}
