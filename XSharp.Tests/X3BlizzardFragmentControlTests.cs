using System.Security.Cryptography;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Fragment = XSharp.Bosses.X3.BlizzardFragmentControl;

namespace XSharp.Tests;

public sealed class X3BlizzardFragmentControlTests
{
    private static readonly Vector Camera = new(5888, 768);

    private static Fragment Create(int slot = 0)
    {
        var fragment = new Fragment();
        fragment.Initialize((6080, 943), 0x0F, true, slot, () => 0);
        return fragment;
    }

    [Fact]
    public void BreakAttemptsFiveScriptsInOrderAndAllocatedSlotsDrawTwiceOnlyAtAdmission()
    {
        int[] expectedScripts = [15, 16, 17, 18, 14];
        int[] expectedFrames = [25, 26, 27, 28, 24];
        int draws = 0;
        byte Draw() => (byte)((draws++ & 1) == 0 ? 4 : 6);
        Assert.Equal(5, Fragment.Count);
        Assert.Equal(40, Fragment.SlotCount);
        for (int i = 0; i < Fragment.Count; i++)
        {
            var fragment = new Fragment();
            fragment.Initialize((6080.75, 943.25), Fragment.VariantAt(i), false, i, Draw);
            Assert.True(fragment.Active);
            Assert.False(fragment.Visible);
            Assert.False(fragment.FacingRight);
            Assert.Equal((0x62, expectedScripts[i], expectedFrames[i], 255, 0),
                (fragment.Group, fragment.Script, fragment.Frame, fragment.Remaining, fragment.Age));
            Assert.Equal(new Vector(6080, 943), fragment.Origin);
            Assert.Equal(new Vector(0.5, -2.5), fragment.Velocity);
            fragment.Advance(Camera);
            Assert.Equal(2 * (i + 1), draws);
        }
    }

    [Theory]
    [InlineData(0, -512, 768)]
    [InlineData(1, -256, 1024)]
    [InlineData(2, 128, 1408)]
    [InlineData(3, 384, 640)]
    [InlineData(4, -640, 896)]
    [InlineData(5, -384, 1152)]
    [InlineData(6, 256, 1280)]
    [InlineData(7, 512, 512)]
    public void BothDrawsMaskOnlyBitsOneThroughThree(int index, int horizontal, int upward)
    {
        var fragment = new Fragment();
        fragment.Initialize((6080, 943), 0x12, true, 39, () => (byte)(0xF1 | index << 1));
        Assert.Equal((horizontal, upward), (fragment.Horizontal, fragment.Upward));
        Assert.True(fragment.FacingRight);
        Assert.Equal(39, fragment.SlotIndex);
    }

    [Fact]
    public void GravityPrecedesMotionAndTheFallFlagUsesTheIncomingSpeed()
    {
        var f = Create();
        f.Advance(Camera);
        Assert.Equal((new Vector(6078, 940.1875), -512, 720, 254, true),
            (f.Origin, f.Horizontal, f.Upward, f.Remaining, f.Visible));
        f.Advance(Camera);
        Assert.Equal((new Vector(6076, 937.5625), 672, false), (f.Origin, f.Upward, f.Visible));
        for (int i = 2; i < 16; i++) f.Advance(Camera);
        Assert.Equal((new Vector(6048, 920.5), 0, false), (f.Origin, f.Upward, f.FallFlag));
        f.Advance(Camera);
        Assert.Equal((new Vector(6046, 920.6875), -48, true), (f.Origin, f.Upward, f.FallFlag));
        Assert.Equal(25, f.Frame);
    }

    [Fact]
    public void TheActualPoolIndexAlternatesSubmissionWithoutChangingTheTrajectory()
    {
        var even = Create(38);
        var odd = Create(39);
        for (int i = 1; i <= 24; i++)
        {
            even.Advance(Camera);
            odd.Advance(Camera);
            Assert.Equal((even.Origin, even.Velocity), (odd.Origin, odd.Velocity));
            Assert.Equal((i & 1) == 1, even.Visible);
            Assert.NotEqual(even.Visible, odd.Visible);
        }
    }

    [Theory]
    [InlineData(-64, 0, true)]
    [InlineData(-65, 0, false)]
    [InlineData(319, 0, true)]
    [InlineData(320, 0, false)]
    [InlineData(0, -64, true)]
    [InlineData(0, -65, false)]
    [InlineData(0, 287, true)]
    [InlineData(0, 288, false)]
    public void RetirementChecksTheIncomingPositionBeforeMotion(int x, int y, bool survives)
    {
        var f = Create();
        var initial = f.Origin;
        f.Advance(initial - new Vector(x, y));
        Assert.Equal(survives, f.Active);
        Assert.Equal(survives ? 720 : 768, f.Upward);
        Assert.Equal(survives ? 254 : 255, f.Remaining);
        Assert.False(f.Visible);
        Assert.Equal(survives ? new Vector(6078, 940.1875) : initial, f.Origin);
    }

    [Theory]
    [InlineData(-32, 0, true)]
    [InlineData(-33, 0, false)]
    [InlineData(287, 0, true)]
    [InlineData(288, 0, false)]
    [InlineData(0, -32, true)]
    [InlineData(0, -33, false)]
    [InlineData(0, 255, true)]
    [InlineData(0, 256, false)]
    public void SubmissionUsesTheMovedIntegerPositionAndTheSmallerWindow(int x, int y, bool visible)
    {
        var f = Create();
        f.Advance(new Vector(6078 - x, 940 - y));
        Assert.True(f.Active);
        Assert.Equal(visible, f.Visible);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RestoredFlightSurvivesOneLastMovementAndRetiresOnce(bool named)
    {
        var f = Create();
        for (int tick = 1; tick <= 17; tick++) f.Advance(Camera);
        var copy = BossSnapshot.Restore(f, named);
        for (int tick = 18; tick <= 54; tick++)
        {
            f.Advance(Camera);
            copy.Advance(Camera);
            Assert.Equal((f.Active, f.Visible, f.Age, f.Remaining, f.Frame, f.Script, f.SlotIndex),
                (copy.Active, copy.Visible, copy.Age, copy.Remaining, copy.Frame, copy.Script, copy.SlotIndex));
            Assert.Equal((f.Origin, f.Velocity, f.FacingRight, f.FallFlag),
                (copy.Origin, copy.Velocity, copy.FacingRight, copy.FallFlag));
        }
        Assert.Equal((true, false, new Vector(5972, 1059.4375), -1824),
            (copy.Active, copy.Visible, copy.Origin, copy.Upward));
        copy.Advance(Camera);
        Assert.False(copy.Active);
        Assert.False(copy.Visible);
        Assert.Equal(55, copy.Age);
        copy.Advance(Camera);
        Assert.Equal((55, new Vector(5972, 1059.4375), -1824), (copy.Age, copy.Origin, copy.Upward));
    }

    [Fact]
    public void ReinitializationUsesOnlyTheSlotsFractionAndResetsAllClocks()
    {
        var f = Create();
        for (int tick = 0; tick < 17; tick++) f.Advance(Camera);
        f.Initialize((6100.75, 912.5), 0x0E, false, 1, () => 0x0E, f.Origin);
        Assert.Equal(new Vector(6100, 912.6875), f.Origin);
        Assert.Equal((0, 255, 24, 512, 512), (f.Age, f.Remaining, f.Frame, f.Horizontal, f.Upward));
        Assert.False(f.FallFlag || f.Visible || f.FacingRight);
    }

    [Fact]
    public void UnsupportedSelectorsAndSlotsConsumeNoDraws()
    {
        var f = new Fragment();
        static byte Unexpected() => throw new InvalidOperationException("Unexpected fragment draw.");
        Assert.Throws<ArgumentOutOfRangeException>(() => Fragment.VariantAt(5));
        Assert.Throws<ArgumentOutOfRangeException>(() => f.Initialize(default, 0x0D, false, 0, Unexpected));
        Assert.Throws<ArgumentOutOfRangeException>(() => f.Initialize(default, 0x13, false, 0, Unexpected));
        Assert.Throws<ArgumentOutOfRangeException>(() => f.Initialize(default, 0x0E, false, 40, Unexpected));
        Assert.False(f.Active);
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to verify the reviewed fragment routines.";
        }
    }

    [SourceFact]
    public void FragmentTablesDispatchAndMovementMatchTheReviewedRevision()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        if (rom.Length % 32768 == 512) rom = rom[512..];
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", Convert.ToHexString(SHA1.HashData(rom)));
        void Match(int address, int size, string expected)
        {
            int offset = ((address & 0x7F0000) >> 1) | (address & 0x7FFF);
            Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(rom.AsSpan(offset, size))));
        }
        Match(0x089E3C, 0x37, "DF84421E9E36D6DBAD89BA13B7F58507834E46BFF86B53976FB774D4676ABC67");
        Match(0x02D9C0, 0x5B, "70181054DD014476BC735EA00B0270B26C0A77F06D310CBA9D6917F8810B4B90");
        Match(0x00F57D, 2, "8DFDDEC10FDA70769155CDD28A39673C33F811D2AACC66636CF3362C33B382CE");
        Match(0x00F67C, 5, "C9190D1FD8983A9B44ABBA2153828A623213A33031272B0903EDDF137E729E70");
        Match(0x02FD2B, 0xC8, "45063428623A5ACD28D07C1B212687B083C4B4DA2159B7CFB7FB95E6FB8B6EA2");
        Match(0x06DAE6, 0x20, "9EF262759E3406DC29CBC3FE1827094E9FE601358DF4567C57BF9551C94C767C");
        Match(0x02D58A, 0x21, "533E6EBBA9B11D474FBCAAD2BCAF3EBDB1DB43E02E05182E078A82FB18AD2412");
        Match(0x02D636, 0x25, "2BA66959D1C4791CFBF8135BCE6CDDDA4032B9BFC38D21A9B34CA15CA2BFC826");
        Match(0x02D6F8, 0x21, "E90E347483CDAF043EFE3159F3B3C73D540D8477E1F60166E4A59180BE1CA4D6");
        Match(0x02D78E, 0x34, "2605F82BF0F7D5DC4C9476CC8AC279D065664B9AB909C7AA6F2B1F95CB34578E");
        Match(0x3FB640, 0x19, "A6B02C7440041817B164D2E8B6C887200092EDC881F7D3AC64168F2A8134B4AC");
    }
}
