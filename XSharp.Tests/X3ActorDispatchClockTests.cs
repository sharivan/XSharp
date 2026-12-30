using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ActorDispatchClockTests
{
    [Theory]
    [InlineData(0x20, 0x25, false, 174)]
    [InlineData(0x20, 0xA5, false, 174)]
    [InlineData(0x21, 0xA5, true, 144)]
    [InlineData(0x20, 0xA7, true, 230)]
    public void PlayerTransferGateIgnoresThePendingBit(byte table, byte pose, bool requested, int clocks)
    {
        var gate = new X3PlayerPoseGate(table, 0x20, pose, 0x25);
        Assert.Equal((requested, clocks), (gate.Requested, gate.CpuMasterCycles));
    }

    [Theory]
    [InlineData(6, 8, 7, 0, 164)]
    [InlineData(7, 0, 0, 0, 284)]
    [InlineData(7, 4, 0, 0x7E, 282)]
    [InlineData(7, 8, 0, 0x80, 272)]
    [InlineData(7, 12, 0, 0x80, 272)]
    [InlineData(8, 8, 9, 0, 164)]
    [InlineData(255, 4, 0, 0, 164)]
    public void SteeringTestsOnlyTheIncrementedTimerAndRetainsTheFraction(byte timer, byte pad,
        byte next, byte high, int clocks)
    {
        foreach (ushort page in new ushort[] { 0xD18, 0xD00 })
        {
            var effect = new X3FrostFlightClock(page, timer, 0x7F43, pad);
            Assert.Equal((next, unchecked((short)(high * 256 + 0x43))), effect.Advance(out int actual));
            Assert.Equal(clocks - (page == 0xD00 ? (timer == 7 ? 24 : 18) : 0), actual);
        }
    }

    [Theory]
    [InlineData(0, 0, false, 162)]
    [InlineData(0, 1, true, 144)]
    [InlineData(32, 0, true, 160)]
    [InlineData(32, 1, false, 156)]
    public void AlternatingEffectBranchesDoNotCostTheSameOnBothParities(byte slot, byte counter,
        bool submitted, int clocks)
    {
        foreach (ushort page in new ushort[] { 0x1818, 0x1900 })
        {
            var gate = new X3EffectDisplayGate(page, slot, counter);
            Assert.Equal(submitted, gate.Submitted);
            Assert.Equal(clocks - (page == 0x1900 ? 12 : 0), gate.CpuMasterCycles);
        }
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 0)]
    [InlineData(false, 13)]
    [InlineData(true, 14)]
    public void LiveShieldFollowsRepeatedPulsesAndNeutralNeighbors(bool right, byte material)
    {
        var shot = new X3FrostShieldControl();
        shot.Begin((1000.25, 1000.5), right, material, true);
        var input = new X3FrostShieldControl.Input(0, 0, Width: 4096, Height: 4096);
        static X3FrostShieldControl.Terrain Air(XSharp.Math.Fixed.Geometry.Vector p, XSharp.Math.Fixed.Geometry.Box _) =>
            new(p, 0);
        for (int i = 0; i < 300 && shot.Snapshot.Phase == 0; i++) shot.Step(input, Air);
        Assert.Equal(2, shot.Snapshot.Phase);
        int y = shot.Snapshot.Y;
        foreach (byte pad in new byte[] { 8, 0, 4, 12 })
        {
            for (int i = 1; i <= 8; i++)
            {
                byte held = i == 8 ? pad : (byte)12;
                shot.Step(input with { Dpad = held }, Air);
                int vy = i != 8 || pad == 0 ? 0 : pad == 4 ? -256 : 256;
                y -= vy;
                Assert.Equal((i & 7, vy, y), ((int)shot.Snapshot.Timer, (int)shot.Snapshot.NativeVy, shot.Snapshot.Y));
            }
        }
    }
}
