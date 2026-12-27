using System.Buffers.Binary;

namespace XSharp.Gameplay.X2;

internal readonly record struct X2SmallPoolPlan(X2RisingDustVisit[] Remaining, X2WeatherVisit? Weather,
    X2EarlySmallSlot[]? Earlier);

internal sealed partial class X2SpritePreparationClock
{
    internal X2SpriteSmallPoolResult? SmallObjects { get; private set; }

    // Validate and predict all remaining effects before charging any work.
    // Only slots before the chosen entry have contributed to the input counts.
    internal static X2SmallPoolPlan PlanWeatherPool(ReadOnlySpan<byte> memory, Span<byte> counts,
        X2WeatherQueueInput? queue, bool afterCamera, ReadOnlySpan<byte> bank06)
    {
        int owner = -1;
        for (int address = 0x1818; address < 0x1D18; address += 32)
        {
            if (memory[address] == 0 || memory[address + 10] != 0x19)
                continue;
            if (owner >= 0 || memory[address] != 1 || memory[address + 1] != 2)
                throw new NotSupportedException("Expected one active X2 weather owner at the ordinary dispatch.");
            owner = address;
        }
        if (owner < 0)
            throw new NotSupportedException("Missing X2 weather owner in the small pool.");

        X2WeatherVisit? weather = queue.HasValue ? X2WeatherVisit.Plan(memory, owner, queue.Value) : null;
        ushort cameraX = BinaryPrimitives.ReadUInt16LittleEndian(memory[0x1E5D..]);
        ushort cameraY = BinaryPrimitives.ReadUInt16LittleEndian(memory[0x1E60..]);
        var earlier = afterCamera ? PlanEarlierSlots(memory, owner, bank06, cameraX, cameraY, counts) : null;
        var remaining = new X2RisingDustVisit[(0x1D18 - owner) / 32 - 1];
        for (int i = 0; i < remaining.Length; i++)
        {
            var slot = memory.Slice(owner + (i + 1) * 32, 32);
            remaining[i] = PlanDust(slot, cameraX, cameraY, counts);
        }
        return new(remaining, weather, earlier);
    }

    private static X2RisingDustVisit PlanDust(ReadOnlySpan<byte> slot, ushort cameraX, ushort cameraY,
        Span<byte> counts)
    {
        if (slot[0] == 0)
            return default;
        var animation = new NativeAnimation();
        X2RisingDust.Import(slot, animation);
        ushort x = BinaryPrimitives.ReadUInt16LittleEndian(slot[5..]);
        int yRaw = slot[7] | BinaryPrimitives.ReadUInt16LittleEndian(slot[8..]) << 8;
        var visit = X2RisingDust.Visit(animation, slot[1] == 0, x, yRaw, cameraX, cameraY, counts[1] == 32);
        if (visit.Path == X2RisingDustPath.Submit)
            counts[1]++;
        return visit;
    }

    private void FinishSmallPool(X2SmallPoolPlan pool)
    {
        var effects = new List<X2RisingDustTiming>();
        var palettes = new List<X2PaletteGateTiming>();
        long? entry = pool.Earlier == null ? null : EarlierSlots(pool.Earlier, effects, palettes);
        long? weatherEntry = pool.Weather.HasValue ? timing.Clock.MasterCycles : null;
        X2WeatherTiming? weather = pool.Weather.HasValue ? RunWeather(pool.Weather.Value) : null;
        ReadOnlySpan<X2RisingDustVisit> remaining = pool.Remaining;
        long start = timing.Intrinsic;
        Return(); // $F758 RTS
        PoolAdvance(!remaining.IsEmpty); // $D01F..D028 for the weather slot
        int expected = 42 + 106 + 194 * remaining.Length - 6 + 64;
        for (int i = 0; i < remaining.Length; i++)
        {
            var visit = remaining[i];
            bool active = visit.Path != X2RisingDustPath.Inactive;
            PoolHeader(active);
            if (active)
            {
                CallSmallHandler();
                ushort address = (ushort) (0x1D18 - (remaining.Length - i) * 32);
                effects.Add(RisingDust(address, visit));
                Return(); // $F72F RTS
                expected += 174 + 104 + visit.IntrinsicMasterCycles;
            }
            PoolAdvance(i + 1 < remaining.Length);
        }
        Step(8, 8, 6); // $D02A SEP
        Return(); // $D02C RTS
        if (timing.Intrinsic - start != expected)
            throw new InvalidOperationException("Instruction work disagrees with the remaining X2 small pool.");
        SmallObjects = new(timing.Clock.MasterCycles, effects)
        {
            PoolEntry = entry, WeatherEntry = weatherEntry, PaletteVisits = palettes, Weather = weather
        };
    }

    private X2RisingDustTiming RisingDust(ushort address, X2RisingDustVisit visit)
    {
        long handler = timing.Clock.MasterCycles;
        long start = timing.Intrinsic;
        long? draw = null;
        DirectByte(); // $03:EAC3 LDA $01
        Branch(visit.Path != X2RisingDustPath.Initialize);
        if (visit.Path == X2RisingDustPath.Initialize)
        {
            ModifyByte(); // INC $01
            DirectByte();
            DirectByte(); // Consume +$0B.
            Implied(3);
            PresetRead();
            Implied();
            Bus(16, 40, 40);
            DirectByte();
            DirectByte();
            Bus(16);
            Branch(true); // $34 skips the optional attribute merge.
            PresetRead();
            DirectByte();
            PresetRead();
            DirectByte();
            PresetRead();
            Bus(32); // JML $08C690
            SetDustAnimation();
        }
        else
        {
            DirectByte(); // $03:EB03 LDX $02
            Step(8, 8, 8, 6, 8, 8); // JMP ($EB08,X)
            DirectByte(); // $03:EBC3 LDA $0F
            Branch(visit.Path != X2RisingDustPath.Retire);
            if (visit.Path == X2RisingDustPath.Retire)
            {
                Bus(32); // JML $00DB5C
                Step(8, 8, 6);
                DirectWord();
                DirectWord();
                DirectWord();
                Step(8, 8, 6);
                LongReturn();
            }
            else
            {
                LongCall(); // JSL $08C673
                AdvanceDustAnimation(visit.LoadFrame);
                LongCall(); // JSL $00D9AF
                MoveDust();
                Bus(32); // $03:EBD3 JML $00D859
                draw = timing.Clock.MasterCycles;
                DrawDust(visit.Path);
            }
        }
        if (timing.Intrinsic - start != visit.IntrinsicMasterCycles)
            throw new InvalidOperationException("Instruction work disagrees with the X2 rising dust visit.");
        return new(address, handler, draw, timing.Clock.MasterCycles, visit.Path == X2RisingDustPath.Submit);
    }

    private void SetDustAnimation()
    {
        PushByte(); // $08:C690
        PushByte();
        Step(8, 8, 6);
        Bus(40);
        DirectWord();
        Bus(24, 40);
        Implied(2);
        Bus(40);
        Implied();
        Bus(48);
        DirectWord();
        Step(8, 8, 6);
        Bus(40);
        PushByte();
        PullByte();
        Step(8, 8, 6);
        Bus(40, 24);
        Implied(2);
        Step(8, 8, 6, 8, 8, 6, 8, 8); // $C6BD LDA ($14),Y with word indices
        DirectWord();
        LoadDustFrame();
        ReturnFromAnimation();
    }

    private void AdvanceDustAnimation(bool load)
    {
        PushByte(); // $08:C673
        PushByte();
        Step(8, 8, 6);
        ModifyByte(); // DEC $13
        Branch(!load);
        if (load)
        {
            Bus(16);
            PushByte();
            PullByte();
            Step(8, 8, 6);
            DirectWord();
            Bus(24);
            DirectByte();
            Branch(true); // Marker visits retired before calling $C673.
            LoadDustFrame();
        }
        ReturnFromAnimation();
    }

    private void LoadDustFrame()
    {
        DirectWord(); // $08:C6C1
        Step(8, 8, 6);
        // All sheet $17 animation-zero entries keep bytes 0..2 on one page.
        Step(8, 8, 6, 8, 8, 8);
        DirectByte();
        Bus(16);
        Step(8, 8, 6, 8, 8, 8);
        DirectByte();
        Implied();
        Step(8, 8, 6, 8, 8, 8);
        DirectByte();
        Bus(16);
        ModifyByte();
    }

    private void ReturnFromAnimation()
    {
        PullByte();
        PullByte();
        LongReturn(); // $08:C6DA
    }

    private void MoveDust()
    {
        PushByte(); // $00:D9AF
        Step(8, 8, 6);
        DirectWord();
        DirectWord();
        DirectWord();
        Step(8, 8, 6);
        Bus(16);
        DirectByte();
        Branch(true); // Nonnegative horizontal speed
        DirectByte();
        DirectByte();
        Step(8, 8, 6);
        Implied();
        DirectWord();
        DirectWord();
        DirectWord();
        Step(8, 8, 6);
        Bus(32);
        DirectByte();
        Branch(true); // Positive upward speed
        DirectByte();
        Bus(32);
        DirectByte();
        PullByte();
        LongReturn();
    }

    private void DrawDust(X2RisingDustPath path)
    {
        Step(8, 8, 6); // $D859 REP
        DrawCoordinate();
        Branch(path == X2RisingDustPath.OutsideX);
        if (path != X2RisingDustPath.OutsideX)
        {
            DrawCoordinate();
            Branch(path != X2RisingDustPath.OutsideY);
        }
        Step(8, 8, 6); // SEP
        if (path is X2RisingDustPath.OutsideX or X2RisingDustPath.OutsideY)
            DirectByte(); // STZ $0E
        else
        {
            Bus(16);
            DirectByte(); // $81 is also written on a full queue.
            Step(8, 8, 6);
            DirectByte();
            Branch(true);
            Step(8, 8, 8, 6, 8, 8); // JMP ($D88F,X)
            Bus(32, 16);
            Branch(path == X2RisingDustPath.Full);
            if (path == X2RisingDustPath.Submit)
            {
                Implied(2);
                Step(8, 8, 6);
                Implied();
                AbsoluteIndexedWord();
                Step(8, 8, 6);
                Step(8, 8, 8, 8, 6, 8); // INC $00E9
            }
        }
        LongReturn();
    }

    private void DrawCoordinate()
    {
        Implied();
        DirectWord();
        Bus(40);
        Implied();
        Bus(24, 24);
    }

    private void LongCall() => Step(8, 8, 8, 8, 6, 8, 8, 8);
    private void LongReturn() => Step(8, 6, 6, 8, 8, 8);
    private void DirectByte() => Step(8, 8, 6, 8);
    private void DirectWord() => Step(8, 8, 6, 8, 8);
    private void ModifyByte() => Step(8, 8, 6, 8, 6, 8);
    private void PresetRead() => Step(8, 8, 8, 6, 8); // Y=$50 carries at each base from $06:E7EF to $06:E7F2.
}
