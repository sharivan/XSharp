using System.Security.Cryptography;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Beam = XSharp.Bosses.X3.BlizzardBeamControl;
using Freeze = XSharp.Bosses.X3.BlizzardBeamFreezeControl;

namespace XSharp.Tests;

public sealed class X3BlizzardBeamControlTests
{
    private const int Left = 0x1700, Start = Left + 128, Y = 911;

    private static void Tick(Beam beam, bool hold = true, int x = 0, int y = Y, bool eligible = true,
        int camera = Left, bool interrupted = false) =>
        beam.Advance(camera, 768, hold, interrupted, x, y, eligible);

    private static Beam Fired(bool right = true, bool rematch = false, int? x = null)
    {
        var beam = new Beam();
        int start = x ?? (rematch ? 0x0D80 : Start);
        beam.Initialize((start + 0.25, Y + 0.75), right, rematch);
        for (int i = 0; i < 24; i++) Tick(beam, camera: rematch ? 0x0D00 : Left);
        Assert.Equal(Beam.State.Expanding, beam.Mode);
        return beam;
    }

    [Fact]
    public void InitializationDoesNotConsumeAPoseTickAndTheOldMarkerTriggersTheOnlyCue()
    {
        var beam = new Beam();
        beam.Initialize((Start, Y), true);
        Tick(beam);
        Assert.True(beam.RequestWindow);
        Assert.False(beam.Visible);
        Assert.Equal((0, 6), (beam.Frame, beam.Remaining));
        for (int tick = 1; tick <= 22; tick++)
        {
            Tick(beam);
            Assert.False(beam.RequestWindow);
            Assert.True(beam.Visible);
            Assert.False(beam.WindowActive);
            Assert.Equal(0, beam.Sound);
            Assert.Equal(tick switch { < 6 => 0, < 10 => 29, < 14 => 30, < 18 => 31, _ => 32 }, beam.Frame);
        }
        Assert.Equal(255, beam.Remaining);
        Tick(beam);
        Assert.Equal((0x72, 32, 254), (beam.Sound, beam.Frame, beam.Remaining));
        Assert.Equal((128, 128, 119), (beam.WindowLeft, beam.WindowRight, beam.WindowTop));
        Assert.Equal((Start, Start), (beam.TrailingX, beam.LeadingX));
        Assert.True(beam.TipVisible);
        Assert.Equal(new Vector(Start + 6, Y), beam.TipOrigin);
        Tick(beam);
        Assert.Equal(0, beam.Sound);
        Assert.Equal(Start + 4, beam.LeadingX);
        Assert.Equal(new Box(-10, -26, 20, 52), beam.Hitbox);
        Assert.Equal(2, beam.ContactDamage);
    }

    [Theory]
    [InlineData(true, 3, 0, false)]
    [InlineData(true, 4, -26, true)]
    [InlineData(true, 4, -27, false)]
    [InlineData(true, 7, 25, true)]
    [InlineData(true, 7, 26, false)]
    [InlineData(true, 8, 0, false)]
    [InlineData(false, -9, 0, false)]
    [InlineData(false, -8, 0, true)]
    [InlineData(false, -5, 0, true)]
    [InlineData(false, -4, 0, false)]
    public void FreezeUsesPlayerOriginAndTrimsFourPixelsAtTheEmitter(bool right, int dx, int dy, bool expected)
    {
        var beam = Fired(right);
        Tick(beam, x: Start + dx, y: Y + dy);
        Assert.False(beam.RequestFreeze);
        Tick(beam, x: Start + dx, y: Y + dy);
        Assert.Equal(expected, beam.RequestFreeze);
        Tick(beam, x: Start + dx, y: Y + dy, eligible: false);
        Assert.False(beam.RequestFreeze);
    }

    [Theory]
    [InlineData(true, false, 96, 0x1900)]
    [InlineData(false, false, 33, 0x16FC)]
    [InlineData(true, true, 96, 0x0F00)]
    [InlineData(false, true, 33, 0x0CFC)]
    public void RoomEdgesStopTheTipButOnlyTheOwnerReleasesTheTail(bool right, bool rematch, int ticks, int boundary)
    {
        int camera = rematch ? 0x0D00 : Left;
        var beam = Fired(right, rematch);
        int origin = beam.TrailingX;
        for (int i = 1; i < ticks; i++) Tick(beam, camera: camera);
        Assert.Equal(Beam.State.Expanding, beam.Mode);
        Tick(beam, camera: camera);
        Assert.Equal((Beam.State.Sustained, boundary), (beam.Mode, beam.LeadingX));
        Assert.False(beam.TipVisible);
        Assert.Equal(right ? (128, 255) : (0, 128), (beam.WindowLeft, beam.WindowRight));
        for (int i = 0; i < 200; i++) Tick(beam, camera: camera);
        Assert.Equal(origin, beam.TrailingX);
        Tick(beam, hold: false, camera: camera);
        Assert.Equal(Beam.State.Retracting, beam.Mode);
        Assert.Equal(origin, beam.TrailingX);
        for (int i = 1; i < ticks; i++) Tick(beam, hold: false, camera: camera);
        Assert.True(beam.Alive);
        Tick(beam, hold: false, camera: camera);
        Assert.False(beam.Alive);
        Assert.False(beam.WindowActive);
        Assert.False(beam.Visible);
        Assert.Equal(new Vector(boundary + 0.25, Y + 0.75), beam.Origin);
    }

    [Fact]
    public void HorizontalClippingIsIndependentOfSpriteAdmissionAndPlayerContact()
    {
        var beam = Fired(x: Left + 255);
        Tick(beam);
        Assert.True(beam.Visible);
        Assert.False(beam.WindowActive);
        Tick(beam, x: Left + 259, camera: Left + 1);
        Assert.True(beam.RequestFreeze);
        Assert.Equal((254, 255), (beam.WindowLeft, beam.WindowRight));
        Tick(beam, camera: Left + 300);
        Assert.False(beam.Visible);
        Assert.False(beam.WindowActive);
        Assert.True(beam.Alive);
    }

    [Fact]
    public void AReleasedShortBeamDoesNotKeepGrowingAndInterruptionClearsItsWindow()
    {
        var beam = Fired();
        Tick(beam);
        Tick(beam);
        Tick(beam, hold: false);
        Assert.Equal(Beam.State.Retracting, beam.Mode);
        Tick(beam, hold: false);
        Assert.Equal((Start + 4, Start + 8), (beam.TrailingX, beam.LeadingX));
        Tick(beam, interrupted: true);
        Assert.False(beam.Alive);
        Assert.False(beam.RequestFreeze || beam.TipVisible || beam.Visible || beam.WindowActive);
    }

    [Fact]
    public void RestoringTheLeadAndTailPreservesGeometryThroughRetirement()
    {
        var original = Fired(false);
        for (int i = 0; i < 15; i++) Tick(original);
        var copy = BossSnapshot.Restore(original);
        for (int i = 0; i < 70; i++)
        {
            Tick(original, i < 22, Start - 25);
            Tick(copy, i < 22, Start - 25);
            Assert.Equal((original.Mode, original.Frame, original.Remaining, original.Origin, original.LeadingX),
                (copy.Mode, copy.Frame, copy.Remaining, copy.Origin, copy.LeadingX));
            Assert.Equal((original.WindowLeft, original.WindowRight, original.RequestFreeze, original.Visible),
                (copy.WindowLeft, copy.WindowRight, copy.RequestFreeze, copy.Visible));
            if (i == 30) copy = BossSnapshot.Restore(copy);
        }
        Assert.False(copy.Alive);
    }

    [Fact]
    public void FreezeChecksEightNewButtonUpdatesAtTheEndOfEachThirtyTickWindow()
    {
        var ice = new Freeze();
        var point = new Vector(Start + 0.5, Y + 0.75);
        ice.Initialize(point);
        ice.Advance(point, true, true, true);
        Assert.Equal((13, 0), (ice.Frame, ice.Timer));
        ice.Advance(point, true, true, true);
        Assert.Equal((30, 0), (ice.Timer, ice.Presses));
        for (int i = 0; i < 30; i++) ice.Advance(point, true, true, i < 7);
        Assert.Equal((30, 0), (ice.Timer, ice.Presses));
        for (int i = 0; i < 29; i++) ice.Advance(point, true, true, i < 7);
        Assert.True(ice.Alive);
        Assert.Equal(new Vector(Start, Y), ice.Origin);
        foreach (var instance in new[] { ice, BossSnapshot.Restore(ice) })
        {
            instance.Advance(point, true, true, true);
            Assert.False(instance.Alive);
            Assert.True(instance.Release);
            Assert.Equal(0x2C, instance.Sound);
            instance.Advance(point, false, true, false);
            Assert.False(instance.Release);
            Assert.Equal(0, instance.Sound);
        }
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void LosingThePlayerOrTheHoldCancelsFreeze(bool holding, bool alive)
    {
        var ice = new Freeze();
        ice.Initialize((Start, Y));
        ice.Advance((Start, Y), true, true, false);
        ice.Advance((Start, Y), true, true, false);
        ice.Advance((Start, Y), holding, alive, false);
        Assert.True(ice.Release);
        Assert.False(ice.Alive);
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to verify the projectile, animation and effect spans.";
        }
    }

    [SourceFact]
    public void LocalRevisionMatchesTheBeamAndItsLinkedEffects()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        if (rom.Length % 32768 == 512) rom = rom[512..];
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", Convert.ToHexString(SHA1.HashData(rom)));
        void Match(int address, int size, string hash)
        {
            int offset = ((address & 0x7F0000) >> 1) | (address & 0x7FFF);
            Assert.Equal(hash, Convert.ToHexString(SHA256.HashData(rom.AsSpan(offset, size))));
        }
        Match(0x089D47, 53, "9BB5D93ECFF73D59FE8E6B582A2068520AAC968363213FD5FC0D3A9CD9ECB3AB");
        Match(0x089E73, 612, "07CB3B26B15E2E4F1FC07F9AC9D61802B3807374B4B1795A959D4EF5DB825EE6");
        Match(0x06EE73, 22, "16BFB24B96CEE307D460567AB825F9956F6468FA9F06DF1DAE360D9C6E8A37D3");
        Match(0x3FB62C, 21, "7D6D88209FFD794F60A5AE570753FC74EBED4836C6E87E787252956F33C4A065");
        Match(0x01D025, 312, "C3B84E299364DBA5D740BABD95710F8BDB32FA83C97CC976624C9CA9899EDB60");
        Match(0x3FB5FB, 16, "F6E28BE9C02936F8485D436E869E8C17F279ADE133B3187090CFA00173745CC9");
    }
}
