using System.Buffers.Binary;
using System.Globalization;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2AirborneBusterWorkTests
{
    private const int P = X2SceneMemory.PlayerAddress;
    private const ushort Buttons = 0xC100;

    internal static byte[] Initial()
    {
        byte[] ram = new byte[X2SceneMemory.BytesPerFrame];
        void Word(int offset, int value) =>
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(P + offset), unchecked((ushort)value));
        void Position(int offset, int value)
        {
            ram[P + offset] = (byte)value;
            Word(offset + 1, value >> 8);
        }
        ram[P] = 1;
        ram[P + 1] = 2;
        ram[P + 2] = 0x50;
        ram[P + 3] = 2;
        Position(4, 177660);
        Position(7, 213012);
        ram[P + 0x11] = 0x42;
        ram[P + 0x13] = 2;
        Word(0x14, 0xA3C8);
        ram[P + 0x17] = ram[P + 0xA4] = 95;
        Word(0x1A, 885);
        Word(0x1C, 1363);
        ram[P + 0x1E] = 64;
        Word(0x20, 0xA153);
        ram[P + 0x27] = 16;
        Word(0x31, 0x9609);
        Word(0x36, Buttons);
        ram[P + 0x58] = 2;
        Word(0x5C, 376);
        Word(0x5F, -1408);
        ram[P + 0x67] = 3;
        ram[P + 0x69] = 0x40;
        ram[P + 0x7E] = 1;
        ram[P + 0x7F] = 2;
        ram[P + 0x80] = 17;
        ram[P + 0x8F] = 2;
        ram[0x1FD0] = 0x0A;
        return ram;
    }

    internal static X2NormalGameplayClock Load(byte[] memory)
    {
        var loader = new X2ObjectGraphicsLoader();
        loader.PostDisplaySignal();
        var clock = X2NormalGameplayClock.FromInitialState(new(1364, 0, 1), loader,
            new(), memory, [0x40, 0x80, 0x20, 8, 4, 1]);
        Array.Clear(memory);
        return clock;
    }

    [Fact]
    public void ComingFromTheAirDashPreservesTheCompactContactDescriptor()
    {
        var memory = Initial();
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(P + 0x20), 0xB045);
        memory[P + 0x57] = 1;
        memory[P + 0x80] = 16;
        memory[P + 0xA5] = 2;
        var p = Load(memory).Player;
        for (int i = 0; i < 8; i++)
        {
            var work = X2PlayerDispatchWorkPlanner.MeasureNormal(p,
                new(Buttons, 0, (byte)(82 + i), 0, WeaponSlots: 0), static (_, _) => 0);
            p = work.Player;
            Assert.Equal(0xB045, p.Descriptor20);
            Assert.Equal(i + 2, p.Shot.Charge57);
            Assert.Equal(i == 7, work.ArmRequest.HasValue);
        }
        Assert.Equal(10, p.Arm.TriggerA5);
        Assert.Equal((180668, 204412), (p.Motion.XRaw, p.Motion.YRaw));
        Assert.Throws<NotSupportedException>(() => X2PlayerDispatchWorkPlanner.MeasureNormal(
            p with { Descriptor20 = 0xFFFF }, new(Buttons, 0, 90, 0, WeaponSlots: 7), static (_, _) => 0));
    }

    [Theory]
    [InlineData(0, 1, 17014, 9)]
    [InlineData(0, 3, 17014, 9)]
    [InlineData(1, 1, 16548, 8)]
    [InlineData(2, 2, 16548, 8)]
    [InlineData(3, 3, 16548, 8)]
    public void TheChargedCounterAloneGuardsTheNextPlayerVisit(byte charged, byte active, int cost, int charge)
    {
        var memory = Initial();
        memory[P + 0x14] = 0xD4;
        memory[P + 0x0F] = 4;
        memory[P + 0x13] = 1;
        memory[P + 0x17] = 0xE1;
        memory[P + 0xA4] = 0x61;
        memory[P + 0x57] = 8;
        memory[P + 0x35] = active;
        memory[P + 0x7D] = charged;
        memory[P + 0x8F] = 0;
        memory[P + 0xA5] = 8;
        var p = Load(memory).Player;
        var work = X2PlayerDispatchWorkPlanner.MeasureNormal(p,
            new(Buttons, 0, 90, 0, WeaponSlots: 7), static (_, _) => 0);
        Assert.Equal(cost, work.IntrinsicMasterCycles);
        Assert.Equal(charge, work.Player.Shot.Charge57);
        Assert.Equal(0xA3D7, work.Player.Animation.ScriptAddress);
        Assert.Null(work.ArmRequest);
    }

    [Fact]
    public void FourteenIndependentArmDispatchesMatchThePlayerStatesAroundTheRepeatedDisplay()
    {
        static int[] Snapshot(X2PlayerDispatchState p) =>
            [p.Mode, p.Substate, p.Motion.XRaw, p.Motion.YRaw, p.Motion.VelocityX,
             p.Motion.VelocityY, p.Animation.ScriptAddress, p.Animation.Remaining];

        // Measure the complete sequence before reading the observations.
        // This checks admitted work only. It cannot select the interrupt.
        var p = Load(Initial()).Player;
        var observed = new List<int[]> { Snapshot(p) };
        ushort weapons = 0;
        for (int i = 0; i < 14; i++)
        {
            var work = X2PlayerDispatchWorkPlanner.MeasureNormal(p,
                new(Buttons, 0, (byte)(82 + i), 0, WeaponSlots: weapons), static (_, _) => 0);
            if (work.ArmRequest is { } shot) weapons |= (ushort)(1 << shot.Slot);
            p = work.Player;
            observed.Add(Snapshot(p));
        }

        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "neons.csv"))
            .Skip(1).Select(line => line.Split(','))
            .Where(row => row[0] == "x2" && row[1] == "474" &&
                int.Parse(row[2], CultureInfo.InvariantCulture) is >= 475 and <= 490).ToArray();
        Assert.Equal(16, rows.Length);
        for (int i = 0; i < rows.Length; i++)
        {
            var row = rows[i];
            int Read(int field) => int.Parse(row[field], CultureInfo.InvariantCulture);
            Assert.Equal(475 + i, Read(2));
            Assert.Equal("...R..YB....", row[3]);
            Assert.Equal(i == 9 ? 0 : 1, Read(10));
            int[] expected = [Read(4), Read(5), Read(6), Read(7), Read(8), Read(9), Read(11), Read(12)];
            Assert.Equal(expected, observed[i < 9 ? i : i - 1]);
        }
        Assert.NotEqual(observed[8][2], observed[9][2]);
    }

    [Fact]
    public void TheSecondShotRunsBeforeTheTransitionToTheRepeatedCell()
    {
        var p = Load(Initial()).Player;
        int[] expected = [13462, 17074, 13462, 13462, 14036, 13462, 17074, 21204,
            17014, 13402, 13402, 13402, 13402, 13402];
        for (int i = 0; i < expected.Length; i++)
        {
            var step = X2PlayerDispatchWorkPlanner.MeasureNormal(p, new(Buttons, 0, (byte)(82 + i), 0,
                WeaponSlots: (ushort)(i < 8 ? 0 : 1)),
                static (_, _) => 0);
            p = step.Player;
            Assert.Equal(expected[i], step.IntrinsicMasterCycles);
            Assert.Equal(i is 1 or 6 or 8 ? 2 : 0, step.Transfers.Count);
            Assert.Equal(177660 + 376 * (i + 1), p.Motion.XRaw);
            Assert.Equal(1363 - 64 * (i + 1), p.Motion.VelocityY);
            Assert.Equal(213012 - (i + 1) * (1363 - 32 * (i + 2)), p.Motion.YRaw);
            Assert.Equal(376, p.Motion.VelocityX);
            Assert.Equal((0x50, 2), ((int)p.Mode, (int)p.Substate));
            Assert.Equal(i + 1, p.Shot.Charge57);
            Assert.Equal(i < 7 ? 0 : 1, p.Shot.Active35);
            if (i == 7)
            {
                Assert.Equal(new X2PlayerAnimationState(1, 4, 0xE1, 0xA3D4), p.Animation);
                Assert.Equal(97, p.CachedFrame);
                Assert.Empty(step.Transfers);
            }
        }
        Assert.Equal(new X2PlayerAnimationState(7, 5, 98, 0xA3D7), p.Animation);
    }

    private static byte[] AtMarker()
    {
        var ram = Initial();
        ram[P + 0x0F] = 0x43;
        ram[P + 0x13] = 1;
        ram[P + 0x14] = 0xD1;
        ram[P + 0x17] = ram[P + 0xA4] = 97;
        ram[P + 0x57] = 7;
        ram[P + 0x80] = 10;
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(P + 0x1A), 376);
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(P + 0x1C), 915);
        return ram;
    }

    [Fact]
    public void TheActiveWeaponSlotsDetermineTheScanCostAndPendingStock()
    {
        for (int index = 0; index <= 9; index++)
        {
            var running = Load(AtMarker());
            Assert.NotNull(running.BeginDisplay(Buttons));
            Assert.Equal(Buttons, running.Held);
            Assert.Equal(0, running.Pressed);
            ushort mask = (ushort)((1 << index) - 1);
            var work = running.DispatchPlayer(0x19, static (_, _) => 0, weaponSlots: mask);
            Assert.Equal(0x19UL, work.SmallSlots);
            Assert.Equal(8, work.Player.Shot.Charge57);
            Assert.Equal(0xA3D4, work.Player.Animation.ScriptAddress);
            Assert.Empty(work.Transfers);
            if (index == 9)
            {
                Assert.Equal(15802, work.IntrinsicMasterCycles);
                Assert.Null(work.ArmRequest);
                Assert.Equal(2, work.Player.Arm.Stock8F);
                Assert.Equal(0, work.Player.Arm.TriggerA5);
                Assert.Equal(0, work.Player.Shot.Active35);
                continue;
            }

            Assert.Equal(21204 + 174 * index, work.IntrinsicMasterCycles);
            var request = Assert.IsType<X2ArmDispatchRequest>(work.ArmRequest);
            Assert.Equal(0x10D8 + 64 * index, request.Address);
            Assert.Equal(new byte[] { 29, 4, 8, 132, 30, 6 },
                new[] { request.Actor, request.Attribute12, request.Pose18, request.Command3C, request.Posted1F1E, request.Sound });
            Assert.Equal(0, work.Player.Arm.Stock8F);
            Assert.Equal(8, work.Player.Arm.TriggerA5);
            Assert.Equal(1, work.Player.Shot.Active35);
        }
    }

    [Theory]
    [InlineData(0xC100, 376, 915, 64, 0, 21204, 376, 851)]
    [InlineData(0xC200, 376, 915, 64, 0, 21190, -376, 851)]
    [InlineData(0xC200, -376, 915, 0, 0, 21200, -376, 851)]
    [InlineData(0xC000, 0, 915, 64, 0, 21018, 0, 851)]
    [InlineData(0x4100, 376, 915, 64, 0, 21298, 376, -64)]
    [InlineData(0xC100, 376, -1408, 64, 0, 21214, 376, -1472)]
    [InlineData(0xC100, 376, -1360, 64, 0, 21182, 376, -1424)]
    [InlineData(0xC100, 376, 915, 64, 1, 21144, 376, 851)]
    public void DirectionReleaseAndTheTerminalComparisonAreIndependentOfTheShot(
        ushort held, short vx, short vy, byte facing, byte active, int clocks, short nextVx, short nextVy)
    {
        var p = Load(AtMarker()).Player;
        p = p with
        {
            Flags11 = (byte)(facing | 2),
            Arm = p.Arm with { Direction69 = facing },
            Shot = p.Shot with { Active35 = active },
            Motion = p.Motion with { VelocityX = vx, VelocityY = vy }
        };
        var work = X2PlayerDispatchWorkPlanner.MeasureNormal(p, new(held, 0, 2, 0, WeaponSlots: 0x1FE), static (_, _) => 0);
        Assert.Equal(clocks, work.IntrinsicMasterCycles);
        Assert.Equal((nextVx, nextVy), (work.Player.Motion.VelocityX, work.Player.Motion.VelocityY));
        Assert.Equal(nextVx < 0 ? 0 : 64, work.Player.Arm.Direction69);
        Assert.Equal(active + 1, work.Player.Shot.Active35);
    }

    [Fact]
    public void UnknownSlotOwnershipCannotStandInForAnEmptyPool()
    {
        var p = Load(AtMarker()).Player;
        var input = new X2PlayerDispatchInput(Buttons, 0, 82, 0);
        void Reject(X2PlayerDispatchState state, X2PlayerDispatchInput controls) =>
            Assert.Throws<NotSupportedException>(() =>
                X2PlayerDispatchWorkPlanner.MeasureNormal(state, controls, static (_, _) => 0));
        Reject(p, input);
        var admitted = input with { WeaponSlots = 0 };
        Reject(p with { Arm = default }, admitted);
        Reject(p with { Contacts2B = 1 }, admitted);
        Reject(p with { Shot = p.Shot with { Charge57 = 19 } }, admitted);
        Reject(p, admitted with { Pressed = 0x8000 });
        Reject(p, admitted with { Held = 0x8100 });
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(p, admitted, static (_, _) => 0x0E));
    }

    [Theory]
    [InlineData(true, 0xC100, 19, 11232, 18574, 12936)]
    [InlineData(true, 0xC200, 19, 11210, 18570, 12932)]
    [InlineData(true, 0xC000, 19, 11040, 18388, 12750)]
    [InlineData(true, 0x4100, 19, 11286, 18574, 12936)]
    [InlineData(true, 0x4200, -64, 11148, 18570, 12932)]
    [InlineData(true, 0x4000, 0, 11094, 18388, 12750)]
    [InlineData(false, 0xC100, 19, 11242, 18574, 12936)]
    [InlineData(false, 0xC200, 19, 11220, 18570, 12932)]
    [InlineData(false, 0xC000, 19, 11050, 18398, 12760)]
    [InlineData(false, 0x4100, 19, 11296, 18574, 12936)]
    [InlineData(false, 0x4200, -64, 11158, 18570, 12932)]
    [InlineData(false, 0x4000, 0, 11104, 18398, 12760)]
    public void ReleasingTheSecondArmPreservesItsFrameUntilFallPreparation(
        bool right, ushort held, short speedY, int exit, int first, int next)
    {
        foreach (byte parts in new byte[] { 1, 3 })
        {
            var p = Load(Initial()).Player;
            var stopped = new X2PlayerAnimationState(255, 0x86, 0xE2, 0xA3DA);
            p = p with
            {
                Animation = stopped, CachedFrame = 98, Descriptor20 = 0xB045,
                Flags11 = (byte)(right ? 66 : 2),
                Timers = p.Timers with { SequenceTime = 7 },
                Shot = new(255, 9, 2, parts),
                Arm = new(1, 0, 10, (byte)(right ? 64 : 0)) { Charged7D = parts },
                Motion = p.Motion with { XRaw = 185556, YRaw = 199173, VelocityX = (short)(right ? 376 : -376),
                    VelocityY = speedY }
            };
            int dx = (held & 0x100) != 0 ? 376 : (held & 0x200) != 0 ? -376 : 0;
            int vy = (held & 0x8000) == 0 && speedY > 0 ? 0 : speedY;
            int x = p.Motion.XRaw, y = p.Motion.YRaw;
            for (int age = 0; age < 3; age++)
            {
                var step = X2PlayerDispatchWorkPlanner.MeasureNormal(p,
                    new(held, 0, (byte)(196 + age), 0, WeaponSlots: 7), static (_, _) => 0);
                Assert.Equal(age switch { 0 => exit, 1 => first, _ => next }, step.IntrinsicMasterCycles);
                p = step.Player;
                if (age > 0)
                {
                    vy -= 64;
                    x += dx;
                    y -= vy;
                }
                Assert.Equal((x, y, dx, vy), (p.Motion.XRaw, p.Motion.YRaw, (int)p.Motion.VelocityX,
                    (int)p.Motion.VelocityY));
                Assert.Equal(8, p.Mode);
                Assert.Equal(age == 0 ? 0 : 2, p.Substate);
                Assert.Equal(age == 0 ? 4 : 0, p.FallFlags87);
                Assert.Equal(dx == 0 ? right : dx > 0, (p.Flags11 & 64) != 0);
                Assert.Equal(0, p.Arm.Active7E);
                Assert.Equal(parts, p.Arm.Charged7D);
                Assert.Equal(new X2JumpShotState(255, 9, 2, parts), p.Shot);
                Assert.Equal(0xB045, p.Descriptor20);
                Assert.Equal(6 - age, p.Timers.SequenceTime);
                Assert.Null(step.ArmRequest);
                Assert.Equal(age == 1 ? 3 : 0, step.Transfers.Count);
                Assert.Equal(age == 0 ? stopped :
                    new X2PlayerAnimationState((byte)(4 - age), 0x82, 27, 0xA530), p.Animation);
            }
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public void RestoringAnAirborneSecondShotKeepsItsLivePartsDuringTheFall(byte step)
    {
        var memory = Initial();
        memory[P + 2] = 8;
        memory[P + 3] = step;
        memory[P + 0x0F] = (byte)(step == 0 ? 0x86 : 0x82);
        memory[P + 0x13] = (byte)(step == 0 ? 255 : 3);
        memory[P + 0x14] = (byte)(step == 0 ? 0xDA : 0x30);
        memory[P + 0x15] = (byte)(step == 0 ? 0xA3 : 0xA5);
        memory[P + 0x17] = (byte)(step == 0 ? 0xE2 : 27);
        memory[P + 0xA4] = (byte)(memory[P + 0x17] & 127);
        memory[P + 0x87] = (byte)(step == 0 ? 4 : 0);
        memory[P + 0x7E] = memory[P + 0x8F] = 0;
        memory[P + 0x35] = memory[P + 0x7D] = 3;
        memory[P + 0x50] = 255;
        memory[P + 0x57] = 9;
        memory[P + 0xA5] = 10;
        var p = Load(memory).Player;
        Assert.Equal(new X2JumpShotState(255, 9, 2, 3), p.Shot);
        Assert.Equal(3, p.Arm.Charged7D);
        Assert.Equal(0, p.Arm.Active7E);
        Assert.Equal(10, p.Arm.TriggerA5);
        var next = X2PlayerDispatchWorkPlanner.MeasureNormal(p, new(Buttons, 0, 196, 0, WeaponSlots: 7),
            static (_, _) => 0);
        Assert.Equal(2, next.Player.Substate);
        Assert.Equal(0, next.Player.FallFlags87);
        Assert.Equal(p.Shot, next.Player.Shot);
        Assert.Equal(p.Arm, next.Player.Arm);
        Assert.Equal(0xA530, next.Player.Animation.ScriptAddress);
    }
}
