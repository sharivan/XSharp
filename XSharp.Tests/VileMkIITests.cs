using System;
using System.IO;
using System.Security.Cryptography;
using XSharp.Bosses.X3;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class VileMkIITests
{
    private static readonly byte[] Armor = Load("VileArmor", 0x2F8 + 244 + 101 + 166);
    private static readonly byte[] Pilot = Load("VilePilot", 0x191);

    private static byte[] Load(string name, int length)
    {
        using var source = typeof(VileMkIITests).Assembly.GetManifestResourceStream($"Objects/X3/{name}.bin")!;
        using var buffer = new MemoryStream();
        source.CopyTo(buffer);
        return buffer.ToArray()[^length..];
    }

    private static int Read(int address, bool single)
    {
        bool armor = address >= VileMkIIControl.ArmorScript;
        var data = armor ? Armor : Pilot;
        int i = address - (armor ? VileMkIIControl.ArmorScript : VileMkIIControl.PilotScript);
        return single ? data[i] : data[i] + (data[i + 1] << 8);
    }

    private static VileMkIIControl Start()
    {
        var c = new VileMkIIControl();
        VileStep Tick(bool speaking = false) => c.Advance(default, () => throw new InvalidOperationException(), Read, speaking);
        for (int i = 0; i < 62; i++) Tick();
        Assert.Equal(VilePhase.Dialogue, c.Phase);
        Assert.Equal(152, c.Y.Floor());
        for (int i = 0; i < 12; i++) Tick(true);
        Assert.Equal(VilePhase.Dialogue, c.Phase);
        Tick();
        for (int i = 1; i <= 64; i++) Assert.Equal(i % 2 == 0 ? 0x15 : 0, Tick().Sound);
        Assert.False(Tick().Start);
        Assert.True(Tick().Start);
        Assert.Equal(32, c.Fill);
        return c;
    }

    [Theory]
    [InlineData(0, VilePhase.Bombs, 3, 120)]
    [InlineData(1, VilePhase.Ram, 0, 48)]
    [InlineData(2, VilePhase.Ram, 0, 48)]
    [InlineData(3, VilePhase.Shield, 1, 60)]
    public void ArmorUsesScriptMarkersAndRecoveryTimers(byte roll, VilePhase phase, int shots, int delay)
    {
        var c = Start();
        VileStep Tick() => c.Advance(new Vector(40, 175), () => roll, Read);
        for (int i = 0; i < 30; i++) Tick();
        Assert.Equal(phase, c.Phase);
        Assert.False(c.RamContact);
        int impacts = 0;
        for (int i = 0; i < 500 && c.Phase != VilePhase.Idle; i++)
        {
            var step = Tick();
            if (step.Shake)
            {
                Assert.True(c.RamContact);
                Assert.Equal(44, c.X.Floor());
                Assert.Equal(0, c.Velocity.X.Floor());
                Assert.Equal(50, c.Timer);
                impacts++;
            }
            if (step.Attack == VileAttack.Bomb) Assert.Equal(--shots, step.Index);
            if (step.Attack == VileAttack.Pulse) { Assert.Equal(3, step.Index); shots--; }
        }
        Assert.Equal(0, shots);
        Assert.Equal(phase == VilePhase.Ram ? 1 : 0, impacts);
        Assert.Equal(VilePhase.Idle, c.Phase);
        Assert.Equal(delay, c.Timer);
        Assert.False(c.RamContact);
    }

    [Theory]
    [InlineData(0, false, 6)]
    [InlineData(1, false, 1)]
    [InlineData(1, true, 1)]
    public void PilotRefillsThenAlternatesJumpAndAirAttack(byte roll, bool snared, int expected)
    {
        var c = Start();
        VileStep Tick() => c.Advance(new Vector(120, 175), () => roll, Read, snared: snared, canGrab: true);
        c.BreakArmor(Read);
        Assert.False(c.Fighting);
        for (int i = 0; i < 256; i++) Tick();
        Assert.True(c.Pilot);
        Assert.Equal(168, c.Y.Floor());
        for (int i = 0; i < 286; i++) Tick();
        Assert.Equal(VilePhase.PilotFill, c.Phase);
        for (int i = 1; i <= 66; i++) Assert.Equal(i == 66, Tick().Start);
        Assert.Equal(32, c.Fill);
        int jumps = 0, shots = 0, strikes = 0;
        for (int i = 0; i < 700; i++)
        {
            var step = Tick();
            if (step.Attack == VileAttack.Fireball) jumps++;
            else if (step.Attack != VileAttack.None)
            {
                shots++;
                Assert.Equal(roll == 0 ? VileAttack.Bullet : VileAttack.Snare, step.Attack);
            }
            if (step.Strike) strikes++;
            if (shots > 0 && c.Phase == VilePhase.Idle) break;
        }
        Assert.Equal(VilePhase.Idle, c.Phase);
        Assert.Equal(1, jumps);
        Assert.Equal(expected, shots);
        Assert.Equal(snared ? 2 : 0, strikes);
        c.Defeat();
        Assert.False(c.Fighting);
        Assert.Equal(default, Tick());
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 USA image.";
        }
    }

    [SourceFact]
    public void DispatchAndReceiverMatchTheSuppliedGame()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(0x05AB30, rom.LogicEntry(0x63).Entry);
        Assert.Equal(0x05A2D2, rom.LogicEntry(0x61).Entry);
        Assert.Equal(0x39AE36, rom.Number(rom.Number(0x00F8D8 + 2 * 0x2B, 2) + 1, 3));
        Assert.Equal(0x05B523, rom.Number(rom.Number(0x00F8D8 + 2 * 0x2E, 2) + 1, 3));
        Check(0x05AB30, 0x629, "F096EFA092C61F548360B4BE615E94988950C41C79A7B9F0373E73CF5516CF4A");
        Check(0x05A2D2, 0x85E, "472B74401A50CB48A19B0301FE9C1612FF33A98B61A782C37F8F0E946F91812F");
        Check(0x05B523, 0x24A, "07BAB07412111AE8BF19B0637FB35B6EA86135057F7C4D13E085FA8E13B81EC4");
        Check(0x39AE36, 0x51E, "F7C95E0306372FB749FB8EC54577BBC84BAE87681F0B558BDE2CF5EDEC67E277");
        foreach (int receiver in new[] { 0x1C, 0x1D })
        {
            int row = 0x06E4A5 + rom.Number(0x06E4A5 + 2 * receiver, 2);
            for (int i = 0; i < 38; i++)
                Assert.Equal(rom.Number(row + i), VileMkIIControl.Damage(receiver == 0x1C, i));
        }
        Assert.True(rom.Read(VileMkIIControl.ArmorScript, 0x2F8).SequenceEqual(Armor[..0x2F8]));
        Assert.True(rom.Read(VileMkIIControl.PilotScript, Pilot.Length).SequenceEqual(Pilot));
        void Check(int address, int length, string expected) =>
            Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(rom.Read(address, length))));
    }
}
