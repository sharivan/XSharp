using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using XSharp.Bosses.X3;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class VileMkIITests
{
    private static readonly byte[] Armor = Load("VileArmor", 0x2F8 + 244 + 101 + 166);
    private static readonly byte[] Vehicle = Load("VileKangaroo", 0xBB);
    private static readonly byte[] Rider = Load("VileRider", 0x11B);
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
        if (address >= VileMkIIControl.KangarooScript || address < VileMkIIControl.PilotScript)
        {
            bool body = address >= VileMkIIControl.KangarooScript;
            var bytes = body ? Vehicle : Rider;
            int pos = address - (body ? VileMkIIControl.KangarooScript : VileMkIIControl.RiderScript);
            return single ? bytes[pos] : bytes[pos] + (bytes[pos + 1] << 8);
        }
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
    [InlineData(248, 248, 0, 65)]
    [InlineData(128, 128, 0, 185)]
    [InlineData(0, 0, 0, 313)]
    [InlineData(248, 128, 0, 185)]
    [InlineData(0, 248, 0, 313)]
    [InlineData(248, 248, 3, 62)]
    [InlineData(248, 248, 4, 69)]
    public void WreckWaitsForBothPaletteRangesAndTransfersOnTheNextVisit(int stage, int actor, int phase, int transfer)
    {
        var c = Start();
        int Distance(int min) => StagePaletteFlash.Distance([new Color(248, 248, min, 255)]);
        c.BreakArmor(Read, Distance(stage), Distance(actor));
        for (int visit = 1; visit <= transfer; visit++)
        {
            c.Advance(default, () => 0, Read, taskClock: unchecked((byte)(visit + phase)), logicClock: 7);
            Assert.Equal(visit == transfer ? VilePhase.Change : VilePhase.Wreck, c.Phase);
            if (visit <= 60) Assert.Equal(0, c.WhiteSteps);
            if (visit == transfer - 1)
                Assert.Equal(31 - (System.Math.Min(stage, actor) >> 3), c.WhiteSteps);
        }
    }

    [Fact]
    public void StageFlashSaturatesComponentsIndividuallyAndKeepsTheTransparentKey()
    {
        Color[] colors = [new(0, 128, 248, 255), new(80, 120, 232, 0)];
        StagePaletteFlash.Apply(colors, 3);
        Assert.Equal(new Color(24, 152, 248, 255), colors[0]);
        Assert.Equal(new Color(80, 120, 232, 0), colors[1]);
        StagePaletteFlash.Apply(colors, 28);
        Assert.Equal(new Color(248, 248, 248, 255), colors[0]);
    }

    [Fact]
    public void ShieldUsesTheLogicClockAndClearsTheHighlightOnPulse()
    {
        var c = Start();
        for (int i = 0; i < 30; i++) c.Advance(default, () => 3, Read);
        int wait = c.Timer;
        Assert.Equal(VilePhase.Shield, c.Phase);
        for (int remaining = wait; remaining > 0; remaining--)
        {
            byte clock = (byte)(remaining + 1);
            c.Advance(default, () => 0, Read, taskClock: 0, logicClock: clock);
            Assert.Equal(remaining > 1 && (clock & 2) != 0, c.ShieldLit);
        }
        Assert.Equal(VilePhase.Pulse, c.Phase);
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
        // Both channels start with a zero component and the first
        // eligible color comparison is on visit 64.
        for (int i = 0; i < 312; i++) Tick();
        Assert.Equal(VilePhase.Wreck, c.Phase);
        Tick();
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

    // The packaged actor locks X on spawn ($07:94B2). With the loader
    // free, the following controller call runs $94D2 on visit 2.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FortressOscillatorHandsOffToTheWindowOrTheLongFillOnVisit65(bool seen)
    {
        var c = VileMkIIControl.InFortress();
        for (int t = 2; t <= 65; t++)
        {
            c.Advance(new Vector(50, 175), () => throw new InvalidOperationException(), Read,
                fortressIntroductionSeen: seen);
            if (t < 65) Assert.Equal(VilePhase.Arrival, c.Phase);
            if (t <= 32) Assert.Equal(32 - t, c.Timer);
        }
        Assert.Equal(160, c.Y.Floor());
        Assert.Equal(seen ? VilePhase.Fill : VilePhase.Dialogue, c.Phase);
        Assert.Equal(seen ? 120 : 0, c.Timer);
    }

    [Theory]
    [InlineData(144, -64, 192)]
    [InlineData(143, -64, 191)]
    [InlineData(239, 40, 192)]
    [InlineData(240, 40, 192)]
    public void KangarooUsesHalfOpenRangeAndAsymmetricVelocity(int x, int velocity, int after)
    {
        var c = VileMkIIControl.InFortress();
        VileStep Tick() => c.Advance(new Vector(x, 175), () => throw new InvalidOperationException(), Read);
        for (int i = 0; i < 160 && c.Phase != VilePhase.Idle; i++) Tick();
        Assert.Equal(VilePhase.Idle, c.Phase);
        Assert.Equal(160, c.Y.Floor());
        Assert.Equal(32, c.Fill);
        Assert.Equal(0x31, Tick().Sound);
        Assert.Equal(XSharp.Math.Fixed.FixedSingle.FromSubpixels(velocity), c.Velocity.X);
        Tick();
        Assert.Equal(after, c.X.Floor());
        Assert.Equal(x is 144 or 239 ? VilePhase.BrakeKangaroo : VilePhase.Approach, c.Phase);
        int hits = 0;
        for (int i = 0; i < 110 && c.Phase != VilePhase.Recover; i++)
        {
            if (Tick().Attack == VileAttack.Punch) hits++;
            Assert.InRange(VileMkIIControl.VehicleFrame(c.Pose), 0, 5);
            Assert.InRange(VileMkIIControl.VehicleFrame(c.Rider), 0, 5);
        }
        Assert.Equal(1, hits);
        Assert.Equal(60, c.Timer);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    public void X3BossDefeatDopplerPilotAlwaysLandsAndWaitsForTheFarewell(int column)
    {
        var c = Start();
        void Tick(bool speaking = false) => c.Advance((120, 175), () => 0, Read, speaking);
        c.BreakArmor(Read, 0, 0);
        for (int i = 0; i < 500 && (!c.Pilot || c.Y >= 150); i++) Tick();
        Assert.True(c.Pilot);
        Assert.True(c.Y < 150);
        var x = c.X;
        c.FinishPilot(column);
        Assert.True(c.Destroyed);
        Assert.False(c.Fighting);
        Assert.Equal(Vector.NULL_VECTOR, c.Velocity);
        for (int i = 0; i < 60 && c.Y < 168; i++) Tick();
        Assert.Equal(new Vector(x, 168), new Vector(c.X, c.Y));
        Assert.Equal(30, c.Timer);
        for (int i = 0; i < 29; i++) Tick();
        Assert.Equal(VilePhase.Retreat, c.Phase);
        Tick();
        Assert.Equal(VilePhase.Departure, c.Phase);
        for (int i = 0; i < 8; i++) Tick(speaking: true);
        Assert.Equal(VilePhase.Departure, c.Phase);
        Tick();
        Assert.Equal(VilePhase.Explosion, c.Phase);
    }

    [Theory]
    [InlineData(50, 1)]
    [InlineData(192, -1)]
    [InlineData(195, -1)]
    public void FortressRiderLoadsVelocityThenMovesUntilLandingAndHandsOffAfterReload(int playerX, int sign)
    {
        var c = VileMkIIControl.InFortress();
        void Tick() => c.Advance(new Vector(playerX, 175), () => throw new InvalidOperationException(), Read);
        for (int i = 0; i < 160 && c.Phase != VilePhase.Idle; i++) Tick();
        bool wreckRight = c.Right;
        c.BreakArmor(Read);
        Assert.Equal(Vector.NULL_VECTOR, c.Velocity);
        Assert.Equal(47, c.Rider);
        for (int t = 1; t <= 189; t++)
        {
            Tick();
            Assert.Equal(new Vector(192, 160), c.WreckPosition);
            Assert.Equal(wreckRight, c.WreckRight);
            Assert.Equal(System.Math.Max(96 - t, 0), c.WreckTimer);
            int k = t - 1;
            Assert.Equal(System.Math.Min(221, 192 + sign * System.Math.Min(k, 48)), c.X.Floor());
            Assert.Equal(XSharp.Math.Fixed.FixedSingle.FromSubpixels(
                t < 49 ? 160 * 256 - 1536 * k + 32 * k * (k + 1) : 167 * 256), c.Y);
            if (t < 49)
                Assert.Equal(new Vector(sign, XSharp.Math.Fixed.FixedSingle.FromSubpixels(-1536 + 64 * k)), c.Velocity);
            if (t < 54) Assert.Equal(t switch { < 49 => 47, 49 => 48, < 52 => 49, _ => 50 }, c.Rider);
            Assert.Equal(t is >= 54 and < 123, c.StandingPilot);
            Assert.Equal(t >= 123, c.Pilot);
            Assert.Equal(System.Math.Clamp((t - 123) / 2, 0, 32), c.Fill);
        }
        Assert.Equal(VilePhase.Jump, c.Phase);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(9, false)]
    [InlineData(10, true)]
    [InlineData(11, true)]
    [InlineData(18, false)]
    [InlineData(19, true)]
    [InlineData(20, true)]
    [InlineData(28, true)]
    public void EjectionKeepsWreckStationaryAndPilotOmitsSnare(int weapon, bool destroyed)
    {
        var c = VileMkIIControl.InFortress();
        VileStep Tick() => c.Advance(new Vector(50, 175), () => throw new InvalidOperationException(), Read);
        for (int i = 0; i < 160 && c.Phase != VilePhase.Idle; i++) Tick();
        c.BreakArmor(Read);
        Tick();
        Assert.Equal(new Vector(192, 160), c.WreckPosition);
        Assert.Equal(192, c.X.Floor());
        Assert.Equal(95, c.WreckTimer);
        Assert.Equal(47, c.Rider);
        for (int i = 0; i < 220 && !c.Fighting; i++) Tick();
        Assert.True(c.Pilot);
        Assert.Equal(0, c.WreckTimer);
        Assert.Equal(32, c.Fill);
        int fireballs = 0, shots = 0;
        for (int i = 0; i < 480; i++)
        {
            var step = Tick();
            if (step.Attack == VileAttack.Fireball) fireballs++;
            if (step.Attack == VileAttack.Bullet) shots++;
            Assert.NotEqual(VileAttack.Snare, step.Attack);
            if (shots > 0 && c.Phase == VilePhase.Idle) break;
        }
        Assert.Equal(1, fireballs);
        Assert.Equal(6, shots);
        c.FinishPilot(weapon);
        Assert.Equal(destroyed, c.Destroyed);
        Assert.False(c.Fighting);
        if (destroyed)
        {
            for (int i = 0; i < 30; i++) Tick();
            Assert.Equal(VilePhase.Retreat, c.Phase);
            Tick();
            Assert.Equal(VilePhase.Departure, c.Phase);
            c.Advance(new Vector(50, 175), () => 0, Read, speaking: true);
            Assert.Equal(VilePhase.Departure, c.Phase);
            Tick();
            Assert.Equal(VilePhase.Explosion, c.Phase);
            c.FinishExplosion();
            Assert.Equal(30, c.Timer);
        }
        for (int i = 0; i < 260 && c.Phase != VilePhase.Exit; i++) Tick();
        Assert.Equal(VilePhase.Exit, c.Phase);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    public void EscapeRequestsAllThreeBurstsBeforeBothColumnsEvenWhenSaturated(int freeSlots)
    {
        var order = new List<(string Kind, int X, int Y, int Value)>();
        int spawned = 0;
        VileMkIIControl.OpenFortressPassage((2048, 512),
            cue => order.Add(("cue", 0, 0, cue)),
            point =>
            {
                order.Add(("burst", point.X.Floor(), point.Y.Floor(), 0));
                if (spawned < freeSlots) spawned++;
            },
            (point, map) => order.Add(("map", point.X.Floor(), point.Y.Floor(), map)));

        Assert.Equal(freeSlots, spawned);
        Assert.Equal(new (string, int, int, int)[]
        {
            ("cue", 0, 0, 0x23),
            ("burst", 0x8F8, 0x230, 0), ("burst", 0x8F8, 0x240, 0), ("burst", 0x8F8, 0x250, 0),
            ("map", 0x900, 0x240, 0x13C), ("map", 0x900, 0x230, 0x12C), ("map", 0x900, 0x220, 0x11C),
            ("map", 0x8F0, 0x240, 0), ("map", 0x8F0, 0x230, 0), ("map", 0x8F0, 0x220, 0)
        }, order);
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
        int index = 5;
        VileMkIIControl.OpenFortressPassage((2048, 512), _ => { }, _ => { }, (point, map) =>
        {
            Assert.Equal(rom.Number(0x06EDC5 + 2 * index, 2), map);
            Assert.Equal(rom.Number(0x06EDD1 + 2 * index, 2), point.X.Floor());
            Assert.Equal(rom.Number(0x06EDDD + 2 * index, 2), point.Y.Floor());
            index--;
        });
        Assert.Equal(-1, index);
        Assert.Equal(0x079474, rom.LogicEntry(0x49).Entry);
        Check(0x079474, 0x32C, "A25DCC6456CAC7AC2D931BBADFD7B83985E4AE23A000D3D2639B2EE3CF7FC0C4");
        Assert.True(rom.Read(VileMkIIControl.KangarooScript, Vehicle.Length).SequenceEqual(Vehicle));
        Assert.True(rom.Read(VileMkIIControl.RiderScript, Rider.Length).SequenceEqual(Rider));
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
        int farewell = 0x390000 + rom.Number(0x39C1BC + 2 * 0x1B, 2);
        Assert.Equal(0x39D511, farewell);
        Assert.Equal(rom.Read(farewell, 101), Armor[0x3EC..0x451]);
        Assert.True(rom.Read(VileMkIIControl.PilotScript, Pilot.Length).SequenceEqual(Pilot));
        void Check(int address, int length, string expected) =>
            Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(rom.Read(address, length))));
    }
}
