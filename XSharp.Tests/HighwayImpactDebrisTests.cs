using XSharp.Bosses.X1;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class HighwayImpactDebrisTests
{
    [Theory]
    [InlineData(0x24)]
    [InlineData(0x25)]
    public void X1ModuleRestoresBothKindsOnlyInPreparedLevels(byte kind)
    {
        var registry = new EnemyContentRegistry();
        HashSet<Type> prepared = [typeof(HighwayImpactDebris)];
        Assert.Null(registry.GetX1EffectType(kind));
        Assert.Null(registry.GetX1EffectEmitter(kind, prepared));
        registry.RegisterModule(new X1BossesModule());
        Assert.Equal(typeof(HighwayImpactDebris), registry.GetX1EffectType(kind));
        Assert.NotNull(registry.GetX1EffectImporter(kind, prepared));
        Assert.NotNull(registry.GetX1EffectEmitter(kind, prepared));
        prepared.Clear();
        Assert.Null(registry.GetX1EffectImporter(kind, prepared));
        Assert.Null(registry.GetX1EffectEmitter(kind, prepared));
    }

    // X1 Rev 1, first Bee Blader. $1928 bank before allocation and at the
    // end of the same logic tick. $82:8398 leaves the final motion intact.
    [Theory]
    [InlineData(2386, 8, 0xC0, 0x00, 2747, 630, 0x40, 256, -64, 64, 3)]
    [InlineData(2386, 7, 0xC0, 0x00, 2731, 625, 0x44, 256, 188, 68, 1)]
    [InlineData(2386, 6, 0xC0, 0x00, 2613, 626, 0x30, 256, 464, 48, 3)]
    [InlineData(2386, 5, 0x00, 0x00, 2599, 626, 0x50, -768, -80, 80, 1)]
    [InlineData(2386, 4, 0x00, 0x00, 2734, 595, 0x42, -512, -322, 66, 2)]
    [InlineData(2386, 3, 0x00, 0x00, 2733, 592, 0x48, 256, 440, 72, 3)]
    [InlineData(2386, 2, 0x00, 0x00, 2709, 593, 0x38, 512, 200, 56, 2)]
    [InlineData(2386, 1, 0x00, 0x00, 2695, 593, 0x48, 256, 184, 72, 3)]
    [InlineData(2386, 0, 0x00, 0x00, 2675, 594, 0x30, 256, -48, 48, 2)]
    [InlineData(2390, 5, 0xC0, 0x00, 2733, 594, 0x48, 512, 184, 72, 6)]
    [InlineData(2390, 4, 0xC0, 0x40, 2661, 593, 0x80, 0, 192, 64, 5)]
    [InlineData(2390, 3, 0xC0, 0x44, 2675, 594, 0x7C, -512, -56, 56, 4)]
    [InlineData(2390, 2, 0xC0, 0x30, 2690, 584, 0x78, -256, 440, 72, 7)]
    [InlineData(2390, 1, 0x00, 0x50, 2697, 541, 0x90, -768, 704, 64, 5)]
    [InlineData(2390, 0, 0x00, 0x42, 2695, 541, 0x82, 768, 704, 64, 5)]
    [InlineData(2411, 12, 0xC0, 0x48, 2744, 590, 0x88, 1024, 448, 64, 6)]
    [InlineData(2411, 11, 0xC0, 0x80, 2742, 588, 0xC0, 512, 960, 64, 5)]
    [InlineData(2411, 10, 0xC0, 0x7C, 2741, 584, 0xBC, 256, 1984, 64, 6)]
    [InlineData(2411, 9, 0xC0, 0x78, 2659, 591, 0xC0, -512, 952, 72, 5)]
    [InlineData(2411, 8, 0x00, 0x48, 2694, 592, 0x8C, -256, 700, 68, 4)]
    [InlineData(2411, 7, 0x00, 0x38, 2730, 590, 0x78, 256, 1728, 64, 6)]
    [InlineData(2411, 6, 0x00, 0x48, 2742, 590, 0x8C, 512, 1212, 68, 5)]
    public void FirstDeckAndWreckDispatchPreservesTheMotionEvenAfterRetirement(
        int sample, byte variant, int oldX, int oldY, int x, int y, int newY, int vx, int up, int gravity, int image)
    {
        var deck = sample == 2386;
        byte kind = deck ? (byte)0x24 : (byte)0x25;
        byte attributes = deck ? (byte)0x2C : (byte)0x28;
        var position = Position(deck ? 2672 : 2708, oldX, deck ? 616 : 576, oldY);
        var motion = new HighwayImpactDebrisMotion(position, kind, variant, attributes);
        bool survives = sample == 2390 && variant < 2;
        Assert.Equal(survives, motion.Advance((byte)(sample - 2273), 2564, sample == 2411 ? 259 : 256));
        Assert.Equal(Position(x, oldX, y, newY), motion.Origin);
        Assert.Equal(vx, motion.Horizontal);
        Assert.Equal(up, motion.Upward);
        Assert.Equal(gravity, motion.Gravity);
        Assert.Equal(image, motion.Image);
        Assert.Equal(attributes, motion.Attributes);
        Assert.Equal(deck ? 0x27 : 0x36, motion.Sheet);
        Assert.Equal(deck ? 8 : 1, motion.Timer);
        Assert.Equal(survives ? 0x80 : 0, motion.AnimationFlags);
        Assert.Equal(0, motion.Visibility);
    }

    // Both surviving slots stay below the draw window. First Bee, samples
    // 2390..2412 ($1A08/$1A28). Second Bee, 665..688 ($1A28/$1A48).
    [Theory]
    [InlineData("0101000000890A901D022501000000800028060189BE3685000000FDC0024000", 117, 2697, 0)]
    [InlineData("0101000000870A821D022500000000800028060189BE368500000003C0024000", 117, 2695, -14)]
    [InlineData("0101000000090DC41D022501000000800028060189BE3685000000FDC0024000", 32, 3337, 52)]
    [InlineData("0101000000070D141E022500000000800028060189BE368500000003C0024000", 32, 3335, 132)]
    public void HiddenWreckSlotsResumeWithoutRepeatingTheirLaunch(string hex, int clock, int x, int yResidue)
    {
        // Native Y in 1/256 px. Only the retained fraction differs between
        // slots. The three-pixel camera shake buys the second pair one update.
        ReadOnlySpan<int> y = [138640, 138000, 137424, 136912, 136464, 136080, 135760, 135504,
            135312, 135184, 135120, 135120, 135184, 135312, 135504, 135760, 136080, 136464,
            136912, 137424, 138000, 138640, 139344, 140112];
        bool first = clock == 117;
        var motion = HighwayImpactDebrisMotion.Restore(Convert.FromHexString(hex));
        Assert.NotNull(motion);
        int last = first ? 22 : 23;
        for (int i = 0; i <= last; i++)
        {
            if (i > 0)
            {
                int cameraX = first ? (i == 22 ? 2566 : 2564) :
                    i switch { 21 => 3206, 22 => 3209, 23 => 3213, _ => 3204 };
                int cameraY = (clock + i) % 2 == 0 ? 259 : 256;
                Assert.Equal(i < last, motion.Advance((byte)(clock + i), cameraX, cameraY));
            }
            Assert.Equal(new Vector(x + (motion.Variant == 1 ? -3 : 3) * i,
                FixedSingle.FromSubpixels(y[i] + yResidue)), motion.Origin);
            Assert.Equal(704 - 64 * i, motion.Upward);
            Assert.Equal(0xBE89, motion.Cursor);
            Assert.Equal(1, motion.Timer);
            Assert.Equal(0, motion.Visibility);
        }
        var end = motion.Origin;
        Assert.False(motion.Advance(0, 0, 0));
        Assert.Equal(end, motion.Origin);
    }

    [Theory]
    [InlineData(-65, 0, false, false)]
    [InlineData(-64, -64, true, false)]
    [InlineData(-32, -16, true, true)]
    [InlineData(287, 239, true, true)]
    [InlineData(288, 240, true, false)]
    [InlineData(319, 287, true, false)]
    [InlineData(320, 0, false, false)]
    [InlineData(0, -65, false, false)]
    [InlineData(0, 288, false, false)]
    public void DeckChecksRetentionBeforeTheSmallerDrawWindow(int dx, int dy, bool alive, bool visible)
    {
        var motion = new HighwayImpactDebrisMotion((1000, 500), 0x24, 0, 0x2C);
        Assert.Equal(alive, motion.Advance(0, 1003 - dx, 478 - dy));
        Assert.Equal(visible, motion.Visible);
    }

    [Fact]
    public void WreckSkipsOnlyTheDrawCheckOnMatchingParity()
    {
        var motion = new HighwayImpactDebrisMotion((1000, 500), 0x25, 0, 0x28);
        Assert.True(motion.Advance(1, 900, 400));
        Assert.Equal(0x81, motion.Visibility);
        Assert.True(motion.Advance(2, 900, 400));
        Assert.Equal(1, motion.Visibility);
        Assert.True(motion.Advance(3, 900, 400));
        Assert.Equal(0x81, motion.Visibility);
        Assert.False(motion.Advance(4, 0, 0));
        Assert.Equal(0, motion.Visibility);
    }

    [Fact]
    public void PendingDeckRetainsThePreviousGravityUntilItsFirstDispatch()
    {
        var motion = new HighwayImpactDebrisMotion((1000, 500), 0x24, 8, 0x2C, retainedGravity: 0x78);
        Assert.False(motion.Initialized);
        Assert.Equal(0x78, motion.Gravity);
        Assert.True(motion.Advance(1, 950, 400));
        Assert.Equal(0x40, motion.Gravity);
        Assert.Equal(0xB73C, motion.Cursor);
        Assert.Equal(8, motion.Timer);
        Assert.True(motion.Visible);

        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(motion);
        stream.Position = 0;
        var restored = (HighwayImpactDebrisMotion)serializer.ReadObject();
        Assert.True(restored.Advance(2, 950, 400));
        Assert.Equal(new Vector(1076, 514.75), restored.Origin);
        Assert.Equal(-128, restored.Upward);
        Assert.Equal(8, restored.Timer);
        Assert.True(restored.Visible);
    }

    [Fact]
    public void ImportRejectsVacantOrInconsistentRecords()
    {
        byte[] record = Convert.FromHexString("0101000000890A901D022501000000800028060189BE3685000000FDC0024000");
        Assert.Null(HighwayImpactDebrisMotion.Restore(record.AsSpan(0, 31)));
        foreach (int offset in new[] { 0, 1, 10, 11, 15, 19, 20, 22, 23, 24 })
        {
            record[offset] ^= 0x40;
            Assert.Null(HighwayImpactDebrisMotion.Restore(record));
            record[offset] ^= 0x40;
        }
    }

    private static Vector Position(int x, int fx, int y, int fy) =>
        new(FixedSingle.FromPixelsAndSubPixels(x, fx), FixedSingle.FromPixelsAndSubPixels(y, fy));
}
