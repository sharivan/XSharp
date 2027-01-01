using System;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record ShoulderInput(int Other, X3PlayerShoulderClock Entry, byte DelayAfter, bool Selector);

    private static int ShoulderWork(ShoulderInput? input, int before, int? nested = null)
    {
        if (input == null) return nested ?? before;
        Assert.InRange(input.Other, 0, before);
        var entry = input.Entry;
        int clocks = (nested ?? input.Other) + entry.Cursor() + entry.Fang();
        byte delay = entry.Delay;
        if (input.Selector)
            clocks += entry.Selection(out delay);
        Assert.Equal(input.DelayAfter, delay);
        Assert.Equal(before, clocks);
        return clocks;
    }

    [Fact]
    public void ShoulderTimerRunsBeforeTheCharacterLockAndOnlyTheFirstStopIsCharged()
    {
        X3PlayerShoulderClock entry = new() { Weapon = 14, Delay = 2, Zero = 1, Gate1F36 = 1, Lock6E = 1,
            Active = 2, LockAA = 1, Flags7E = 3, Gate1F45 = 1, Action = 0x18, Pressed3A = 0x20 };
        Assert.Equal(178, entry.Selection(out byte delay));
        Assert.Equal(1, delay);
        entry = entry with { Delay = 0 };
        Check(192);
        entry = entry with { Zero = 0 };
        Check(240);
        entry = entry with { Gate1F36 = 0 };
        Check(286);
        entry = entry with { Lock6E = 0 };
        Check(332);
        Assert.Equal(8824, ShoulderWork(new(8054, entry, 0, true), 8824));
        entry = entry with { Active = 0 };
        Check(378);
        entry = entry with { LockAA = 0 };
        Check(438);
        entry = entry with { Flags7E = 2 };
        Check(486);
        entry = entry with { Gate1F45 = 0 };
        Check(548);
        entry = entry with { Action = 0x42 };
        Check(580);
        entry = entry with { Action = 0 };
        Assert.Throws<NotSupportedException>(() => entry.Selection(out _));
        entry = entry with { Pressed3A = 8 };
        Check(748);

        void Check(int expected)
        {
            Assert.Equal(expected, entry.Selection(out byte after));
            Assert.Equal(0, after);
        }
    }

    [Theory]
    [InlineData(0, 16, 32, 32, 0, true, 25990, 530)]
    [InlineData(16, 14, 32, 32, 0, true, 22120, 438)]
    [InlineData(14, 16, 16, 16, 10, true, 19104, 848)]
    [InlineData(16, 0, 48, 32, 10, true, 12546, 438)]
    [InlineData(16, 0, 48, 32, 10, false, 12484, 438)]
    public void SparseScanChargesTheListOnlyForASpecialWeapon(byte old, byte selected, byte held,
        byte pressed, byte charge, bool arms, int scan, int checks)
    {
        X3PlayerShoulderClock entry = new()
        {
            Weapon = selected, Pressed3A = pressed, Charge = charge, Blink = (byte)(charge == 0 ? 0 : 1)
        };
        Assert.Equal(scan, entry.Change(old, held, arms));
        Assert.Equal(checks, entry.Cursor() + entry.Fang());
        Assert.Throws<NotSupportedException>(() => (entry with { Active = 1 }).Change(old, held, arms));
        Assert.Throws<NotSupportedException>(() => entry.Change(old, 0, arms));
    }

    [Fact]
    public void TheNewSelectionControlsBothGuardsAndTheListLoaderIsNotCountedTwice()
    {
        X3PlayerShoulderClock entry = new() { Weapon = 16, Pressed3A = 0x20 };
        Assert.Equal(36784, ShoulderWork(new(36254, entry, 0, false), 36784));
        Assert.Equal(31240, ShoulderWork(new(30802, entry with { Weapon = 14 }, 0, false), 31240));
        Check(entry with { Action = 0x2C }, 158, 156);
        Check(entry with { Active = 2, Charge = 1, Blink = 1 }, 220, 264);
        Check(entry with { Charge = 1, Blink = 2 }, 220, 372);
        Check(entry with { Weapon = 4 }, 266, 218);
        Check(entry with { Weapon = 4, Charge = 1 }, 328, 218);
        entry = entry with { Charge = 10, Blink = 1, Held37 = 0x42, FangEnergy = 0x80 };
        Check(entry, 220, 628);
        Check(entry with { Held37 = 1, Gate1F71 = 1 }, 220, 586);
        Assert.Throws<NotSupportedException>(() => (entry with { Gate1F71 = 1 }).Fang());
        Assert.Throws<NotSupportedException>(() => (entry with { FangCount = 1 }).Fang());
        Assert.Throws<NotSupportedException>(() => (entry with { FangEnergy = 0x81 }).Fang());
        entry = entry with { Weapon = 4, Held37 = 1, CursorEnergy = 0xC0 };
        Check(entry, 542, 218);
        Assert.Throws<NotSupportedException>(() => (entry with { CursorCount = 1 }).Cursor());
        Assert.Throws<NotSupportedException>(() => (entry with { CursorEnergy = 1 }).Cursor());

        static void Check(X3PlayerShoulderClock value, int cursor, int fang)
        {
            Assert.Equal(cursor, value.Cursor());
            Assert.Equal(fang, value.Fang());
        }
    }
}
