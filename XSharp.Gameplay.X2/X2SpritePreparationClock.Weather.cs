namespace XSharp.Gameplay.X2;

internal sealed partial class X2SpritePreparationClock
{
    private X2WeatherTiming RunWeather(X2WeatherVisit visit)
    {
        long start = timing.Intrinsic;
        DirectByte(); // $07:F6C9 LDX $01
        Step(8, 8, 8, 8, 8, 6, 8, 8); // JSR ($F6DE,X)
        Bus(32, 16);
        Branch(true); // Ordinary player
        DirectByte();
        DirectByte(); // Restore phase
        Step(8, 8, 6);
        Bus(48, 16, 48);
        Implied();
        Bus(48); // $F77C decrement the upper timer
        Step(8, 8, 6);
        Call();
        WeatherChoice(visit.Region);

        DirectByte(); // $F785 CPX $10
        Branch(false);
        DirectByte();
        Bus(40, 40);
        Branch(true); // Still positive
        Step(8, 8, 6);
        DirectByte(); // $F7C3
        bool clear = visit.Program == X2WeatherProgram.Clear;
        Branch(clear);
        if (clear)
        {
            Bus(40); // $F7F9 head index
            Implied();
            Bus(40);
            DirectByte();
            DirectByte();
        }
        else
        {
            Bus(40); // $F7C7 busy gate
            Branch(true);
        }

        DirectByte(); // $F806
        Bus(40);
        Implied();
        Step(8, 8, 8, 6, 8, 8); // JMP ($F810,X)
        DirectByte();
        Step(8, 8, 8, 6, 8, 8); // JMP ($F821,X) or JMP ($F874,X)
        if (clear)
            ClearWeather();
        else
            ExitWeather(visit);

        Step(8, 8, 6); // $F6CE
        Bus(40, 24);
        Step(8, 8, 6);
        Branch(true);
        LongReturn();
        int work = visit.IntrinsicMasterCycles;
        if (timing.Intrinsic - start != work)
            throw new InvalidOperationException("Instruction work disagrees with the X2 weather handler.");
        return new(timing.Clock.MasterCycles, work, visit.NextSeed, visit.Next);
    }

    private void WeatherChoice(byte region)
    {
        Step(8, 8, 6); // $FF03
        Bus(40, 24, 16, 16, 32);
        for (int offset = 0; offset < region; offset += 3)
        {
            Bus(40, 16, 40, 16, 32); // Crossed threshold
            Implied(3);
            Branch(true);
        }
        Bus(40, 16, 40);
        Branch(true);
        Step(8, 8, 6);
        Bus(32);
        LongCall(); // $FF29 JSL $08CB42
        PushByte();
        Step(8, 8, 6);
        Bus(40);
        Implied(2);
        Bus(40);
        Step(8, 6, 6); // XBA
        Step(8, 8, 6);
        Bus(32);
        Implied();
        Bus(32, 32);
        PullByte();
        LongReturn();
        Bus(16);
        Implied();
        Bus(32);
        Implied();
        Bus(32, 32);
        Step(8, 8, 6);
        Return();
    }

    private void ClearWeather()
    {
        Bus(16, 32, 16); // $F82B
        DirectByte();
        DirectByte();
        DirectByte();
        Bus(16);
        DirectByte();
        Bus(16);
        Step(8, 8, 8, 8, 6, 8); // TRB $00C1
        Step(8, 8, 8, 8, 6, 8);
        Bus(16);
        Step(8, 8, 8, 8, 6, 8); // TSB $00C1
        Bus(16);
        Step(8, 8, 8, 8, 6, 8);
        Bus(16, 32, 16, 32, 16);
        DirectByte(); // Hold = 20
        Bus(16);
        DirectByte();
        DirectByte();
        DirectByte();
        Branch(false);
        ModifyByte(); // $F866 first hold decrement
        Return();
    }

    private void ExitWeather(X2WeatherVisit visit)
    {
        Bus(16, 40); // $F940
        DirectByte();
        Bus(16);
        bool disable = visit.Program == X2WeatherProgram.Disable;
        Branch(disable);
        if (disable)
        {
            Bus(16);
            DirectByte();
            DirectByte();
            DirectByte();
            Bus(40, 32, 32); // $F975 clear busy and the next NMI's requests
            Return();
            return;
        }

        Bus(32, 16); // $F94C
        Branch(!visit.Advance);
        if (visit.Advance)
        {
            for (int i = 0; i < 4; i++) ModifyByte();
            DirectByte();
            Bus(32);
            DirectByte();
            Bus(32);
            DirectByte();
            Implied();
            Bus(32);
            Branch(true);
        }
        Step(8, 8, 6); // $F927
        DirectWord();
        Implied();
        DirectWord();
        DirectWord();
        Call();
        WeatherRows(visit);
        Call();
        WeatherHeaders(visit.Alternate);
        DirectWord(); // $F936 toggle
        Bus(24);
        DirectWord();
        Step(8, 8, 6);
        Return();
    }

    private void WeatherPage(bool alternate)
    {
        Bus(24); // LDX #$0000
        DirectWord();
        Implied();
        Branch(!alternate);
        if (alternate) Bus(24);
    }

    private void WeatherRows(X2WeatherVisit visit)
    {
        WeatherPage(visit.Alternate); // $FE93
        Bus(24, 48, 24, 48, 24, 40);
        DirectWord();
        Bus(24);
        Implied();
        for (int row = 0; row < 33; row++)
        {
            AbsoluteIndexedWord(); // $FEB8, indexes are words
            Bus(24);
            Implied();
            Bus(40, 48);
            AbsoluteIndexedWord();
            Bus(24, 40);
            DirectWord();
            Bus(24, 40, 40);
            for (int shift = 0; shift < visit.Next.Transition; shift++)
            {
                Step(8, 8, 8, 8, 8, 6, 8, 8); // DEC $0002
                Branch(false);
                Implied();
                Branch(true);
            }
            Step(8, 8, 8, 8, 8, 6, 8, 8);
            Branch(true);
            Implied(); // $FEE2
            Bus(40, 48);
            Implied(2);
            Bus(24);
            Implied(3);
            Step(8, 8, 8, 8, 8, 6, 8, 8); // DEC $0000
            Branch(row < 32);
        }
        Step(8, 8, 6, 8, 8, 6, 8, 8); // $FEF7 DEC $14
        Branch(!visit.Reload);
        if (visit.Reload)
        {
            Bus(24);
            DirectWord();
            Step(8, 8, 6, 8, 8, 6, 8, 8); // INC $0C
        }
        Return();
    }

    private void WeatherHeaders(bool alternate)
    {
        WeatherPage(alternate); // $FDDC
        Bus(40, 24, 24);
        for (int run = 0; run < 6; run++)
        {
            Bus(24, 16, 24);
            Branch(run > 0);
            if (run == 0) Bus(24);
            Implied();
            WeatherHeader();
            Implied(5); // TYA, INX three times, SEC
            Bus(24);
            Branch(true);
        }
        Bus(24);
        Branch(true); // Terminal 32-line run
        WeatherHeader();
        Implied(3);
        AbsoluteIndexedWord();
        AbsoluteIndexedWord();
        Return();
    }

    private void WeatherHeader()
    {
        Bus(24); // Full run LDA or terminal ORA
        AbsoluteIndexedWord();
        AbsoluteIndexedWord();
        Bus(24);
        Implied();
        Bus(40);
        AbsoluteIndexedWord();
        Implied();
        Bus(24);
        AbsoluteIndexedWord();
    }
}
