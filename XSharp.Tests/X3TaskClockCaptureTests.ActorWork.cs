using XSharp.Engine.Content;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Gameplay;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record ContactInput(ushort Page, byte[] Actor, byte Control, ushort X, ushort Y, byte Flags);

    private sealed record TerrainInput(X3TerrainLookupClock[] Queries, int Other,
        ContactInput[]? Contacts = null, int? Residual = null);

    private sealed record ChargeCall(X3ChargePaletteClock Before, byte Timer, byte Next, byte? Copied, bool Notify);

    private sealed record FrameCall(X3AnimationTick Before, X3AnimationTick After);

    private sealed record TransferCall(X3PoseTransfer Before, X3PoseTransfer After);

    private sealed record RequestCall(X3PlayerPoseGate Before, bool Requested);

    private sealed record SteeringCall(X3FrostFlightClock Before, byte Timer, short Speed);

    private sealed record FlickerCall(X3EffectDisplayGate Before, bool Submitted);

    private sealed record DisplayInput(ChargeCall[] Palette, FrameCall[] Ticks, TransferCall[] Transfers, int Other,
        RequestCall[]? Requests = null, SteeringCall[]? Steering = null, FlickerCall[]? Flicker = null);

    private sealed record MotionCall(X3ActorMotionClock Entry, X3ActorMotion Before, X3ActorMotion After);

    private sealed record MotionInput(MotionCall[] Moves, int Other);

    private sealed record WindowCall(X3ActorWindowClock Entry, bool Inside);

    private sealed record VisibilityInput(WindowCall[] Checks, int Other);

    private sealed record PairCall(X3ActorPairClock Before, X3PairResult Result);

    private sealed record SlotPair(ushort Slot, X3PairResult Result);

    private sealed record ScanCall(X3ReceiverScanClock Before, X3ReceiverWeapon?[] Shots, SlotPair[] Checks,
        ushort Slot, byte Health);

    private sealed record CollisionInput(PairCall[] Pairs, ScanCall[] Scans, int Other);

    private sealed record WrapperCall(byte Pool, byte Family, ushort Stub, int Entry);

    private sealed record WrapperInput(WrapperCall[] Calls, int Other);

    private sealed record FragmentCall(X3FragmentClock Entry, X3FragmentState Before,
        X3FragmentState After, bool Moves);

    private sealed record FragmentInput(FragmentCall[] Calls, int Other);

    private sealed record ControllerInput(X3MainInputClock Entry, byte[] Bindings, X3MainInput Before,
        X3MainInput After, int Other);

    private sealed record ArmorCall(ushort Page, byte[] Player, byte[] Before, byte[] After);

    private sealed record ArmorInput(ArmorCall[] Calls, int Other);

    private sealed record SweepInput(ulong[] Visits, int Measured, TerrainInput? Terrain = null,
        DisplayInput? Display = null, MotionInput? Motion = null, VisibilityInput? Visibility = null,
        CollisionInput? Collisions = null, WrapperInput? Wrappers = null, FragmentInput? Fragments = null,
        ulong[]? Repeated = null, ControllerInput? Input = null, ArmorInput? Armor = null,
        ChargeParticleInput? Particles = null, ShieldInput? Shields = null, EnvironmentInput? Environment = null,
        PlayerPostInput? PlayerPost = null, RotorInput? Rotor = null, HealthItemInput? HealthItems = null,
        CommanderInput? Commanders = null, ServiceInput? Services = null,
        PrepassInput? Prepass = null, ShoulderInput? Shoulders = null, TailInput? Tail = null,
        ActionInput? Action = null, ArcInput? Arcs = null, DustInput? Dust = null, SparkInput? Sparks = null,
        RecoveryInput? Recovery = null, MarkerInput? Markers = null, IdleInput? Idle = null, TapInput? Taps = null,
        WindupInput? Windups = null, CrablasterInput? Crabs = null,
        FragmentStartInput? FragmentStarts = null, CrabBreakInput? CrabBreaks = null,
        CatfishInput? Catfish = null, CameraLockInput? CameraLocks = null, AirInput? Air = null);

    private sealed record CameraInput(ushort X, ushort Y, ushort PreviousX, ushort PreviousY,
        byte Health, byte[] Planes, int Other, ushort NextX, byte[] Expected, SweepInput? Sweep = null);

    private static readonly Lazy<Func<int, int, byte>> Material = new(() =>
    {
        using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "Catfish.xlevel"));
        var lookup = X3BossTerrainFixture.Read(stream);
        return (x, y) => (byte)lookup(x, y);
    });

    private static int ArmorWork(SweepInput pass, int other, int clocks)
    {
        if (pass.Armor is not { } input) return clocks;
        Assert.NotNull(pass.Wrappers);
        Assert.Equal(pass.Wrappers.Calls.Count(w => w.Pool == 7 && w.Entry == 0x01836B), input.Calls.Length);
        var ram = new byte[8192];
        foreach (var call in input.Calls)
        {
            Assert.Equal(32, call.Before.Length);
            Assert.Equal(32, call.After.Length);
            Assert.Equal(32, call.Player.Length);
            var part = new X3ArmorFollower(call.Before[11]);
            Assert.Equal(part.Address, call.Page);
            call.Before.CopyTo(ram, call.Page);
            part.Import(ram, new(OriginalGame.X3));
            Assert.True(part.Active);
            clocks += new X3ArmorFollowerClock(call.Page, part.Initialization).CpuMasterCycles;
            part.Visit(X3ArmorPose.Read(call.Player));
            Assert.Equal(call.After[0], part.Activation);
            X3ArmorFollowerTests.CheckActive(part, call.After);
        }
        Assert.Equal(other, clocks);
        return clocks;
    }

    private static int ControllerWork(ControllerInput? input, int other, int clocks)
    {
        if (input is null) return clocks;
        Assert.Equal(input.After, input.Entry.Advance(input.Before, input.Bindings, out int work));
        clocks += work;
        Assert.Equal(other, clocks);
        return clocks;
    }

    private static int FragmentWork(FragmentInput? input, int other, int clocks)
    {
        if (input is null) return clocks;
        foreach (var call in input.Calls)
        {
            Assert.Equal((call.After, call.Moves), call.Entry.Advance(call.Before, out int work));
            clocks += work;
        }
        Assert.Equal(other, clocks);
        return clocks;
    }

    private static int WrapperWork(SweepInput pass, byte[] image, int other, int clocks)
    {
        if (pass.Wrappers is not { } input) return clocks;
        var remaining = pass.Visits.Select(System.Numerics.BitOperations.PopCount).ToArray();
        if (pass.Repeated is { } second)
        {
            Assert.Equal(2, second.Length);
            for (int pool = 0; pool < second.Length; pool++)
                remaining[pool] += System.Numerics.BitOperations.PopCount(second[pool]);
        }
        foreach (var call in input.Calls)
        {
            Assert.True(remaining[call.Pool] > 0);
            remaining[call.Pool]--;
            var route = new X3ActorWrapperClock(call.Pool, call.Family);
            Assert.Equal((call.Stub, call.Entry), route.Dispatch(image.AsSpan(0, 0x8000), out int work));
            clocks += work;
        }
        Assert.All(remaining, count => Assert.Equal(0, count));
        Assert.Equal(other, clocks);
        return clocks;
    }

    private static int CollisionWork(CollisionInput? input, byte[] image, int other, int clocks)
    {
        if (input is null) return clocks;
        var bank = image.AsSpan(6 * 0x8000, 0x8000);
        foreach (var pair in input.Pairs)
        {
            Assert.Equal(pair.Result, pair.Before.Advance(bank, out int work));
            clocks += work;
        }
        foreach (var scan in input.Scans)
        {
            var contacts = new List<SlotPair>();
            var result = scan.Before.Advance(bank, scan.Shots, out int work,
                (slot, check) => contacts.Add(new(slot, check)));
            Assert.Equal((scan.Health, scan.Slot), result);
            Assert.Equal(scan.Checks, contacts);
            clocks += work;
        }
        Assert.Equal(other, clocks);
        return clocks;
    }

    private static int VisibilityWork(VisibilityInput? input, byte[] ram, byte[] expected, int other, int clocks)
    {
        if (input is null) return clocks;
        Assert.NotEmpty(input.Checks);
        foreach (var call in input.Checks)
        {
            Assert.Equal(call.Inside, call.Entry.Advance(ram, out int work));
            clocks += work;
        }
        Assert.Equal(other, clocks);
        // Rebuild each active list in service order, before its
        // independent traversal by the CX4 sprite producer.
        Assert.Equal(expected[0xE8..0xEE], ram[0xE8..0xEE]);
        for (int group = 0; group < 6; group++)
        {
            int start = 0x700 + group * 64, end = start + ram[0xE8 + group] * 2;
            Assert.Equal(expected[start..end], ram[start..end]);
        }
        return clocks;
    }

    private static int MotionWork(MotionInput? motion, int other, int clocks)
    {
        if (motion is null) return clocks;
        Assert.NotEmpty(motion.Moves);
        foreach (var call in motion.Moves)
        {
            Assert.Equal(call.After, call.Entry.Advance(call.Before, out int work));
            clocks += work;
        }
        Assert.Equal(other, clocks);
        return clocks;
    }

    private static int DisplayWork(DisplayInput display, byte[] image, int clocks)
    {
        foreach (var call in display.Requests ?? [])
        {
            Assert.Equal(call.Requested, call.Before.Requested);
            clocks += call.Before.CpuMasterCycles;
        }
        foreach (var call in display.Steering ?? [])
        {
            Assert.Equal((call.Timer, call.Speed), call.Before.Advance(out int work));
            clocks += work;
        }
        foreach (var call in display.Flicker ?? [])
        {
            Assert.Equal(call.Submitted, call.Before.Submitted);
            clocks += call.Before.CpuMasterCycles;
        }
        foreach (var call in display.Palette)
        {
            var visit = call.Before.Advance();
            Assert.Equal((call.Timer, call.Next, call.Copied, call.Notify),
                (visit.Timer, visit.Next, visit.Copied, visit.Notify));
            clocks += visit.CpuMasterCycles;
        }
        foreach (var call in display.Ticks)
        {
            Assert.Equal(call.After, call.Before.Advance(image.AsSpan(0x3F * 0x8000, 0x8000), out int work));
            clocks += work;
        }
        foreach (var call in display.Transfers)
        {
            Assert.Equal(call.After, call.Before.Advance(image.AsSpan(5 * 0x8000, 0x8000), out int work));
            clocks += work;
        }
        return clocks;
    }

    private static int TerrainWork(TerrainInput terrain, byte[] image, int other)
    {
        int previous = terrain.Other + terrain.Queries.Sum(query => query.CpuMasterCycles);
        if (terrain.Contacts is not { } contacts)
        {
            Assert.Null(terrain.Residual);
            Assert.Equal(terrain.Other, other);
            return other + terrain.Queries.Sum(query => query.CpuMasterCycles);
        }

        Assert.NotEmpty(contacts);
        Assert.NotNull(terrain.Residual);
        Assert.Equal(terrain.Residual.Value, other);
        int clocks = other + terrain.Queries.Where(q => q.Direct).Sum(q => q.CpuMasterCycles);
        var generated = new List<X3TerrainLookupClock>();
        foreach (var call in contacts)
        {
            var result = X3TerrainContactClock.Advance(call.Page, call.Actor, call.Control,
                image.AsSpan(6 * 0x8000, 0x8000), Material.Value, generated.Add);
            Assert.Equal((call.X, call.Y, call.Flags), (result.X, result.Y, result.Flags));
            clocks += result.CpuMasterCycles;
        }
        Assert.Equal(terrain.Queries.Where(q => !q.Direct), generated);
        Assert.Equal(previous, clocks);
        return clocks;
    }

    // The optional projection splits $DFC6 and $E0C6 out of the
    // instruction count. Neither final plane nor the expected total
    // participates in the prediction.
    private static int FrontWork(TaskInput input, byte[] image) => FrontWork(input, image, out _);

    private static int FrontWork(TaskInput input, byte[] image, out int remainder)
    {
        remainder = input.Front;
        if (input.Restricted is { } restricted)
        {
            Assert.Null(input.CameraVisit);
            Assert.Empty(restricted.Visits);
            int work = ActorWork(restricted, new byte[8192], input.Memory, image, out remainder);
            Assert.Equal(input.Front, work);
            return work;
        }
        if (input.CameraVisit is not { } visit) return input.Front;
        var ram = new byte[8192];
        void Put(int at, ushort value) => System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(at), value);
        Put(0x9DD, visit.X);
        Put(0x9E0, visit.Y);
        Put(0x9FA, visit.PreviousX);
        Put(0x9FC, visit.PreviousY);
        ram[0x9FF] = visit.Health;
        Assert.Equal(128, visit.Planes.Length);
        visit.Planes.CopyTo(ram, 0x1E58);
        var camera = X3CameraVisitClock.Advance(ram);
        int other = remainder = visit.Other;
        if (visit.Sweep is { } pass)
        {
            other = ActorWork(pass, ram, input.Memory, image, out remainder, visit);
            Assert.Equal(visit.Other, other);
        }
        int predicted = other + camera.CpuMasterCycles;
        Assert.Equal(visit.Expected, ram[0x1E58..0x1ED8]);
        Assert.Equal(visit.NextX, System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0x9DD)));
        Assert.Equal(input.Front, predicted);
        return predicted;
    }

    private static int ActorWork(SweepInput pass, byte[] ram, byte[] expected, byte[] image,
        out int remainder, CameraInput? camera = null)
    {
        int otherWork = pass.Display?.Other ?? pass.Terrain?.Residual ?? pass.Terrain?.Other ?? pass.Measured;
        int beforeMotion = pass.Motion?.Other ?? otherWork;
        int beforeContacts = pass.Visibility?.Other ?? beforeMotion;
        int beforeWrappers = pass.Collisions?.Other ?? beforeContacts;
        int beforeFragments = pass.Wrappers?.Other ?? beforeWrappers;
        int beforeInput = pass.Fragments?.Other ?? beforeFragments;
        int beforeArmor = pass.Input?.Other ?? beforeInput;
        int beforeParticles = pass.Armor?.Other ?? beforeArmor;
        int beforeShields = pass.Particles?.Other ?? beforeParticles;
        int beforeEnvironment = pass.Shields?.Other ?? beforeShields;
        int beforePost = pass.Environment?.Other ?? beforeEnvironment;
        int beforeRotor = pass.PlayerPost?.Other ?? beforePost;
        int beforeItems = pass.Rotor?.Other ?? beforeRotor;
        int beforeCommanders = pass.HealthItems?.Other ?? beforeItems;
        int beforeServices = pass.Commanders?.Other ?? beforeCommanders;
        int beforePrepass = pass.Services?.Other ?? beforeServices;
        int beforeShoulders = pass.Prepass?.Other ?? beforePrepass;
        int beforeTail = pass.Shoulders?.Other ?? beforeShoulders;
        int beforeAction = pass.Tail?.Other ?? beforeTail;
        int beforeArcs = pass.Action?.Other ?? beforeAction;
        int beforeDust = pass.Arcs?.Other ?? beforeArcs;
        int beforeSparks = pass.Dust?.Other ?? beforeDust;
        int beforeMarkers = pass.Sparks?.Other ?? beforeSparks;
        int beforeIdle = pass.Markers?.Other ?? beforeMarkers;
        int beforeRecovery = pass.Idle?.Other ?? beforeIdle;
        int beforeTaps = pass.Recovery?.Other ?? beforeRecovery;
        int beforeWindups = pass.Taps?.Other ?? beforeTaps;
        remainder = pass.Air?.Other ?? pass.CameraLocks?.Other ?? pass.Catfish?.Other ?? pass.CrabBreaks?.Other ??
            pass.FragmentStarts?.Other ?? pass.Crabs?.Other ?? pass.Windups?.Other ?? beforeWindups;
        int afterWindups = CrablasterWork(pass, pass.Windups?.Other ?? beforeWindups, image);
        int afterTaps = WindupWork(pass, beforeWindups, image, afterWindups);
        int afterRecovery = TapWork(pass, beforeTaps, afterTaps);
        int afterIdle = RecoveryWork(pass, beforeRecovery, camera != null, afterRecovery);
        int afterMarkers = IdleWork(pass, beforeIdle, image, afterIdle);
        int afterSparks = MarkerWork(pass, beforeMarkers, image, camera, afterMarkers);
        int afterDust = SparkWork(pass, beforeSparks, afterSparks);
        int afterArcs = DustWork(pass, beforeDust, afterDust);
        int afterAction = ArcWork(pass, beforeArcs, afterArcs);
        int afterTail = ActionWork(pass.Action, beforeAction, afterAction);
        int afterShoulders = TailWork(pass.Tail, beforeTail, afterTail);
        int afterPrepass = ShoulderWork(pass.Shoulders, beforeShoulders, afterShoulders);
        int actors = PrepassWork(pass.Prepass, beforePrepass, afterPrepass);
        actors = SweepServiceWork(pass.Services, beforeServices, actors);
        actors = CommanderWork(pass, beforeCommanders, actors);
        actors = HealthItemWork(pass, beforeItems, actors);
        actors = RotorWork(pass, beforeRotor, actors);
        actors = PlayerPostWork(pass, beforePost, camera, actors);
        actors = EnvironmentWork(pass, beforeEnvironment, image, actors);
        actors = ShieldWork(pass, beforeShields, actors);
        actors = ParticleWork(pass, beforeParticles, actors);
        actors = ArmorWork(pass, beforeArmor, actors);
        actors = ControllerWork(pass.Input, beforeInput, actors);
        actors = FragmentWork(pass.Fragments, beforeFragments, actors);
        actors = WrapperWork(pass, image, beforeWrappers, actors);
        actors = CollisionWork(pass.Collisions, image, beforeContacts, actors);
        actors = VisibilityWork(pass.Visibility, ram, expected, beforeMotion, actors);
        actors = MotionWork(pass.Motion, otherWork, actors);
        if (pass.Display is { } display)
            actors = DisplayWork(display, image, actors);
        if (pass.Terrain is { } terrain)
        {
            Assert.NotEmpty(terrain.Queries);
            actors = TerrainWork(terrain, image, actors);
        }
        Assert.Equal(pass.Measured, actors);
        if (pass.Visits.Length == 0)
        {
            // Recovery is already included above. Older partial exports keep dispatch measured.
            Assert.Null(pass.Wrappers);
            Assert.Null(pass.Repeated);
            return actors;
        }
        return actors + X3ActorSweepClock.CpuMasterCycles(pass.Visits, pass.Repeated);
    }
}
