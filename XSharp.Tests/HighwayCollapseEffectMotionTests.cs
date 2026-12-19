using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class HighwayCollapseEffectMotionTests
{
    [Theory]
    [InlineData(0, "76543210")]
    [InlineData(1, "FEDCBA98")]
    [InlineData(2, "CDEF0123")]
    [InlineData(3, "BA984567")]
    [InlineData(4, "13579BDF")]
    [InlineData(5, "02468ACE")]
    [InlineData(6, "4567FEDC")]
    [InlineData(7, "012389AB")]
    public void OneDrawSelectsTheWholeBurstInAllocationOrder(int draw, string variants)
    {
        for (int i = 0; i < 8; i++)
        {
            var expected = Convert.ToByte(variants[i].ToString(), 16);
            Assert.Equal(expected, HighwayCollapseEffectMotion.DebrisVariant((byte)draw, i));
            Assert.Equal(expected, HighwayCollapseEffectMotion.DebrisVariant((byte)(draw | 0xF8), i));
        }
        Assert.Throws<ArgumentOutOfRangeException>(() => HighwayCollapseEffectMotion.DebrisVariant(0, 8));
    }

    [Fact]
    public void FallingFloorDustRetainsSlotSpeedsAndRetiresOnTerminalEntry()
    {
        // X1 Rev 1, falling floor $1928. Logic 161..202 excludes one repeated display.
        var origin = new Vector(3984, 386.125);
        var effect = new HighwayCollapseEffectMotion(origin, false, 2, 0, 0x40, (0, -7), 32);
        for (int age = 1; age <= 41; age++)
        {
            Assert.True(effect.Advance((byte)(160 + age), 3860, 256));
            Assert.True(effect.Visible);
            Assert.Equal(0x34, effect.Attributes);
            Assert.Equal(0, effect.Palette);
            Assert.Equal(0x17, effect.Sheet);
            Assert.Equal(8 + age / 3 % 7, effect.Image);
            Assert.Equal(0xAE62 + 3 * (age / 3), effect.Cursor);
            Assert.Equal(3 - age % 3, effect.Timer);
            Assert.Equal(origin, effect.Origin);
            Assert.Equal(1792, effect.Upward);
            Assert.Equal(32, effect.Gravity);
        }
        Assert.False(effect.Advance(202, 3920, 256));
        Assert.Equal(0xAE8C, effect.Cursor);
        Assert.Equal(3, effect.Timer);
        Assert.Equal(14, effect.Image);
        Assert.False(effect.Visible);
        Assert.False(effect.Advance(203, 3921, 256));
    }

    [Theory]
    [InlineData(-33, 0, false)]
    [InlineData(-32, -16, true)]
    [InlineData(287, 239, true)]
    [InlineData(288, 0, false)]
    [InlineData(0, -17, false)]
    [InlineData(0, 240, false)]
    public void DebrisChecksTheNewPositionAgainstHalfOpenCameraLimits(int dx, int dy, bool retained)
    {
        // Variant 0 moves up (512 - 48) subpixels on its first update.
        var origin = Subpixels((1000 + dx) * 256 + 255, (500 + dy) * 256 + 464);
        var effect = new HighwayCollapseEffectMotion(origin, true, 0, 0);
        Assert.Equal(retained, effect.Advance(1, 1000, 500));
        Assert.Equal(retained, effect.Visible);
        Assert.Equal(500 + dy, effect.Origin.Y.Floor());
    }

    [Fact]
    public void AlternateDebrisArtUsesTheSameTrajectoryAndShorterAnimationClock()
    {
        var first = new HighwayCollapseEffectMotion((120, 100), true, 2, 0);
        var other = new HighwayCollapseEffectMotion((120, 100), true, 0x82, 0);
        for (byte counter = 1; counter <= 4; counter++)
        {
            Assert.True(first.Advance(counter, 0, 0));
            Assert.True(other.Advance(counter, 0, 0));
            Assert.Equal(first.Origin, other.Origin);
            Assert.Equal(first.Velocity, other.Velocity);
            Assert.Equal(0x49, other.Sheet);
            Assert.Equal(0xC2C9, other.Cursor);
            Assert.Equal(6, other.Image);
            Assert.Equal(2 - counter % 2, other.Timer);
        }
    }

    [Theory]
    [InlineData(3, 15, 30)]
    [InlineData(4, 21, 36)]
    public void BeeBladerDeckEffectsContinueAnimatingOutsideTheDrawWindow(int variant, int firstImage, int duration)
    {
        var effect = new HighwayCollapseEffectMotion((2672.75, 616), false, (byte)variant, 0x40);
        Assert.True(effect.Advance(0, 2544, 256));
        Assert.False(effect.Visible);
        Assert.Equal(0x74, effect.Attributes);
        Assert.Equal(firstImage, effect.Image);
        Assert.Equal(5, effect.Timer);
        Assert.True(effect.Advance(1, 2544, 313));
        Assert.True(effect.Visible);
        for (byte age = 3; age < duration; age++)
            Assert.True(effect.Advance(age, 2544, 256));
        Assert.False(effect.Advance((byte)duration, 2544, 256));
    }

    [Fact]
    public void DebrisMovesOnHiddenUpdatesAndRetainsTheFinalFallSpeed()
    {
        // Falling floor $1948 from the first burst at 347 to retirement at 390.
        var effect = new HighwayCollapseEffectMotion((3968.75, 370.53125), true, 4, 0x2E, 0x40,
            (18.15625, -1.75), 0x78);
        Assert.False(effect.Initialized);
        Assert.Equal(0x1228, effect.Horizontal);
        Assert.True(effect.Advance(161, 3860, 256));
        Assert.Equal(0x81, effect.Visibility);
        Assert.Equal(0x80, effect.AnimationFlags);
        Assert.Equal(0x37, effect.Sheet);
        Assert.Equal(0xBEAA, effect.Cursor);
        Assert.Equal(2, effect.Image);
        Assert.Equal(7, effect.Timer);
        Assert.Equal(0x2E, effect.Attributes);
        Assert.Equal(0x40, effect.Palette);
        Assert.Equal(-256, effect.Horizontal);
        Assert.Equal(696, effect.Upward);
        Assert.Equal(72, effect.Gravity);
        Assert.Equal(Subpixels(1015744, 94160), effect.Origin);
        Assert.True(effect.Advance(162, 3861, 256));
        Assert.Equal(1, effect.Visibility);
        Assert.False(effect.Visible);
        Assert.Equal(Subpixels(1015488, 93536), effect.Origin);
        for (byte counter = 163; counter <= 202; counter++)
            Assert.True(effect.Advance(counter, 3900, 256));
        Assert.Equal(Subpixels(1005248, 127616), effect.Origin);
        Assert.False(effect.Advance(203, 3921, 256));
        Assert.Equal(Subpixels(1004992, 129944), effect.Origin);
        Assert.Equal(-2328, effect.Upward);
        Assert.Equal(5, effect.Timer);
        Assert.Equal(0, effect.AnimationFlags);
        Assert.Equal(0, effect.Visibility);
    }

    [Fact]
    public void HiddenBirthAndRestoredDebrisOnlyCullOnTheirDrawTurn()
    {
        // $1968 has odd variant 5, first observed on odd counter 161.
        var effect = new HighwayCollapseEffectMotion((3968, 374.25), true, 5, 0x2E, 0x40);
        Assert.True(effect.Advance(161, 0, 0));
        Assert.False(effect.Visible);
        Assert.Equal(0, effect.Visibility);
        Assert.Equal(3, effect.Image);
        Assert.Equal(713, effect.Upward);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(effect);
        stream.Position = 0;
        var restored = (HighwayCollapseEffectMotion)serializer.ReadObject();
        Assert.True(restored.Advance(162, 3861, 256));
        Assert.Equal(Subpixels(1016768, 94437), restored.Origin);
        Assert.True(restored.Visible);
        Assert.Equal(6, restored.Timer);
        Assert.True(restored.Advance(163, 0, 0));
        Assert.False(restored.Visible);
        Assert.False(restored.Advance(164, 0, 0));
    }

    [Fact]
    public void ImpactAdapterOnlyRunsInPreparedLevelsAndSurvivesPrecacheResets()
    {
        var registry = new XSharp.Engine.Content.EnemyContentRegistry();
        registry.RegisterModule(new X1EnemiesModule());
        registry.RegisterModule(new XSharp.Bosses.X1.X1BossesModule());
        var prepared = new HashSet<Type>();
        Assert.Null(registry.GetX1EffectImporter(0x22, prepared));
        for (int i = 0; i < 2; i++)
        {
            prepared.Add(typeof(HighwayCollapseEffect));
            Assert.NotNull(registry.GetX1EffectImporter(0x22, prepared));
            Assert.Null(registry.GetX1EffectImporter(0x23, prepared));
            prepared.Clear();
            Assert.Null(registry.GetX1EffectImporter(0x22, prepared));
        }
        Assert.Throws<InvalidOperationException>(() =>
            registry.RegisterX1EffectImporter<HighwayCollapseEffect>(0x22, HighwayCollapseEffect.ImportImpact));
    }

    [Fact]
    public void ImportedHiddenImpactRetiresBeforeTheNextBurstReusesItsFractions()
    {
        // Falling floor capture starts mid-effect. $1948 still belongs to the deck.
        var record = Convert.FromHexString("01010000C0140D885002220400FA000000340005AEAE179800002812C0017800");
        var fx = HighwayCollapseEffectMotion.RestoreImpact(record);
        Assert.NotNull(fx);
        Assert.True(fx.Initialized);
        Assert.False(fx.Visible);
        Assert.Equal(Subpixels(3348 * 256 + 192, 592 * 256 + 136), fx.Origin);
        Assert.Equal(0x1228, fx.Horizontal);
        Assert.Equal(0x1C0, fx.Upward);
        for (byte i = 0; i < 17; i++)
        {
            Assert.Equal(24 + (i + 1) / 6, fx.Image);
            Assert.Equal(6 - (i + 1) % 6, fx.Timer);
            Assert.Equal(i < 16, fx.Advance(i, 3552, 256));
            Assert.False(fx.Visible);
        }
        Assert.Equal(0xAEB7, fx.Cursor);
        Assert.Equal(255, fx.Timer);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    [InlineData(10, 0x23)]
    [InlineData(11, 255)]
    [InlineData(19, 0)]
    [InlineData(19, 7)]
    [InlineData(20, 0xAF)]
    [InlineData(20, 0xB7)]
    [InlineData(22, 0)]
    [InlineData(23, 0x99)]
    public void UnsupportedRecordDoesNotReserveASlot(int offset, byte value)
    {
        var record = Convert.FromHexString("01010000C0140D885002220400FA000000340005AEAE179800002812C0017800");
        record[offset] = value;
        Assert.Null(HighwayCollapseEffectMotion.RestoreImpact(record));
        Assert.Null(HighwayCollapseEffectMotion.RestoreImpact(record.AsSpan(0, 31)));
    }

    private static Vector Subpixels(int x, int y) => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
}
