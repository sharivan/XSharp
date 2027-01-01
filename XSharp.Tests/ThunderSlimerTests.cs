using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies.Minibosses.ThunderSlimer;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class ThunderSlimerTests
{
    [Theory]
    [InlineData(198, 29, 36, 276)]
    [InlineData(199, 30, 37, 277)]
    public void DefeatDistortsTheShellThenErasesEightBandsBeforeRelease(
        int lethal, int contract, int blank, int release)
    {
        var control = new ThunderSlimerControl();
        control.Initialize((3200, 832));
        control.Defeat();
        int fragments = 0, bursts = 0;
        for (int u = 1; u <= release; u++)
        {
            byte clock = (byte)(lethal + u);
            var step = control.Advance(new(3104, true, false, true, false, clock), () => 0, _ => 0);
            Assert.Equal(u == 1 ? 0x21 : -1, step.Sound);
            Assert.Equal(u == release ? 3 : -1, step.Map);
            Assert.Equal(u < release, control.Exploding);
            if (!control.Exploding) break;
            if ((clock & 3) == 0) fragments++;
            if ((clock & 7) == 0) bursts++;
            var rows = Enumerable.Range(0, 224).Select(control.ShellSourceLine).ToArray();
            if (u == contract - 28) Assert.Equal(113, rows.Distinct().Count());
            if (u == contract - 2) Assert.Equal(16, rows.Distinct().Count());
            int erased = System.Math.Clamp(u - contract + 1, 0, 8);
            Assert.Equal(erased * 28, rows.Count(r => r < 0));
            Assert.Equal(u >= blank, control.ShellInterval == 0);
        }
        Assert.Equal((69, 35), (fragments, bursts));
    }

    [Fact]
    public void RepeatedReboundsResolveTheCeilingBeforeRecentering()
    {
        var control = new ThunderSlimerControl();
        control.Initialize((3126, 929));
        int returns = 0;
        bool touchedCeiling = false;
        for (int tick = 0; tick < 2400; tick++)
        {
            var previous = control.Phase;
            control.Advance(new(3112, true, false, false, false, (byte)tick), () => 5,
                p => p.X < 3088 || p.X >= 3312 || p.Y < 800 || p.Y >= 960 ? (byte)0x3C : (byte)0);
            Assert.InRange(control.Origin.Y.Floor(), 768, 991);
            if (control.Phase == SlimerPhase.Rebound && (control.Contact & 8) != 0)
                touchedCeiling = true;
            if (previous == SlimerPhase.Rebound && control.Phase == SlimerPhase.Center)
            {
                Assert.True(touchedCeiling);
                touchedCeiling = false;
                returns++;
            }
        }
        Assert.True(returns >= 2, $"Only {returns} returns, phase={control.Phase}, origin={control.Origin}, contact={control.Contact}");
    }

    [X1RomFact]
    public void SourceMatchesTheReviewedRoomProjectilesAndResistanceRows()
    {
        var rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        static int Offset(int address) => (address >> 16 & 127) * 32768 + (address & 32767);
        string Hash(int start, int end) => Convert.ToHexString(SHA256.HashData(rom.AsSpan(Offset(start), end - start)));
        Assert.Equal("B42FB073879C7169BF3C46C3F536425615B001CF75CBA2B30699B807235465C7", Hash(0x84AE3D,0x84B8A2));
        Assert.Equal("6443CE327B4C62BEF0A760267328A3370FD55877B58329B602A6FB7424BB7193", Hash(0x81B49C,0x81B50C));
        Assert.Equal("7E5F784E25AB6F92935A36547231217956AC402B9C087446E3E16B28E5683C61", Hash(0x83A8BD,0x83AB56));
        Assert.Equal("725A5A7BE3A459CD6B65AEFD52CA7ADA167CFB8F53B7874996D5B2BF325ADE51", Hash(0x82F942,0x82F9DA));
        Assert.Equal("A0C9506E1A666896951232CA5428F1D238C87BFE7755FE934F4AD8963F860A27", Hash(0x84C169,0x84C1B0));
        foreach (int row in new[] { 10, 5, 3 })
        {
            int table = Offset(0x86EF37);
            int start = table + BinaryPrimitives.ReadUInt16LittleEndian(rom.AsSpan(table + 2 * row));
            for (int column = 0; column < 30; column++)
                Assert.Equal(rom[start + column], ThunderSlimer.Damage(row, column));
        }
        for (int i = 0; i <= 32; i += 4)
        {
            int start = Offset(0x86C2D9) + i;
            int height = rom[start + 3];
            Assert.Equal(new Box(-4, rom[start + 1] - height, 8, height * 2), SlimerProjectile.BoltBox(i));
        }
    }

    [Theory]
    [InlineData(2, 18, 4)]
    [InlineData(5, 27, 64)]
    public void LightningSelectsTheOriginalFramesAndContactMarkers(int selector, int frame, int flags)
    {
        using var stream = typeof(ThunderSlimerTests).Assembly.GetManifestResourceStream("Objects/X1/ThunderSlimer.bin");
        using var palette = typeof(ThunderSlimerTests).Assembly.GetManifestResourceStream("Objects/X1/ThunderSlimerPalette.bin");
        var art = BaseEngine.ReadSlimer(stream!, palette!);
        Assert.Equal(32, art.Body.Frames.Length);
        Assert.Equal(24, art.Goo.Frames.Length);
        int Read(int address, bool single)
        {
            var source = art.Scripts.AsSpan(address - BaseEngine.SlimerAnimations);
            return single ? source[0] : BinaryPrimitives.ReadUInt16LittleEndian(source);
        }
        var animation = new NativeSpriteAnimation();
        animation.Set(BaseEngine.SlimerAnimations, selector, Read);
        Assert.Equal(17, animation.Frame);
        animation.Advance(0xAF0000, Read);
        Assert.Equal(17, animation.Frame);
        animation.Advance(0xAF0000, Read);
        Assert.Equal(frame, animation.Frame);
        Assert.Equal(flags, animation.Flags);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CameraAdmissionSealsChargeDamageAndExit(bool outage)
    {
        var control = new ThunderSlimerControl();
        control.Initialize((3126, 929));
        int clock = 0;
        SlimerStep Tick(int x = 3112, bool ready = true) =>
            control.Advance(new(x, ready, outage, false, false, (byte)clock++), () => 1, _ => 0);
        for (int i = 0; i < 24; i++)
            Assert.Equal(i % 8 == 0 ? 4 + i / 8 : -1, Tick().Map);
        Assert.Equal(32, Tick().Sound);
        Tick(3103);
        Assert.Equal(SlimerPhase.Waiting, control.Phase);
        Tick(3104);
        Tick(3104, false);
        Assert.Equal(SlimerPhase.Camera, control.Phase);
        for (int i = 0; i < 24; i++)
            Assert.Equal(i % 8 == 0 ? i / 8 : -1, Tick().Map);
        Assert.Equal(32, Tick().Sound);
        Assert.Equal(1, Tick().Pose);
        for (int i = 0; i < 32; i++) Tick();
        Assert.Equal(SlimerPhase.Recover, control.Phase);
        int sparks = 0;
        for (int i = 0; i < 59; i++)
        {
            var result = Tick();
            Assert.Equal(!outage && i % 2 == 0, result.Flash);
            if (result.Spark) sparks++;
        }
        Assert.Equal(!outage, sparks > 0);
        Assert.Equal(3, Tick().Pose);
        for (int i = 0; i < 30; i++) Tick();
        for (int i = 0; i < 32; i++) Tick();
        Assert.Equal(SlimerPhase.Bolt, control.Phase);
        Assert.Equal(new Vector(3168,832), control.Origin);
        Assert.Equal(new Vector(-1,0), control.Velocity);
        for (int i = 1; i <= 30; i++)
            Assert.Equal(i == 15, Tick().Lightning);
        Assert.Equal(10, control.DamageRow);
        control.Hit();
        for (int i = 1; i <= 8; i++)
        {
            Tick();
            Assert.Equal(i < 8 ? 5 : 3, control.DamageRow);
        }
        control.Defeat();
        Assert.Equal(33, Tick().Sound);
        for (int i = 0; i < 274; i++) Assert.Equal(-1, Tick().Map);
        int exit = Tick().Map;
        if (exit == -1) exit = Tick().Map;
        Assert.Equal(3, exit);
        Assert.Equal(SlimerPhase.Removed, control.Phase);
        Assert.Equal(-1, Tick().Map);
    }
}
