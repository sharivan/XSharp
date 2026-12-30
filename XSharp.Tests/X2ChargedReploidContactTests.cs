using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ChargedReploidContactTests
{
    [Theory]
    [InlineData(true, 658, 836, false, 0, true, 0, 0, 9452, true)]
    [InlineData(true, 658, 836, false, 0, false, 1, 0, 10104, true)]
    [InlineData(true, 658, 836, false, 2048, true, 8, 0, 10978, true)]
    [InlineData(true, 658, 836, false, -2048, false, 0, 0, 9876, true)]
    [InlineData(true, 658, 836, false, 0, true, 0, 2, 2240, false)]
    [InlineData(true, 662, 836, false, 0, true, 0, 0, 9646, true)]
    [InlineData(true, 640, 836, false, 0, true, 0, 0, 9966, true)]
    [InlineData(true, 639, 836, false, 0, true, 0, 0, 4568, false)]
    [InlineData(true, 666, 855, false, 0, true, 0, 0, 5418, false)]
    [InlineData(true, 666, 854, false, 0, true, 0, 0, 10512, true)]
    [InlineData(false, 664, 836, true, 2048, true, 0, 0, 10224, true)]
    [InlineData(false, 664, 836, true, -2048, false, 0, 0, 10260, true)]
    [InlineData(false, 664, 836, true, 0, true, 0, 0, 10400, true)]
    [InlineData(false, 664, 836, true, 2048, true, 0, 4, 2240, false)]
    [InlineData(false, 650, 877, true, 2048, true, 1, 0, 10022, true)]
    [InlineData(false, 632, 871, true, 2048, true, 0, 0, 4550, false)]
    [InlineData(false, 664, 832, true, 2048, true, 0, 0, 10224, true)]
    [InlineData(false, 664, 831, true, 2048, true, 0, 0, 5274, false)]
    public void FirstShotUsesItsCurrentDescriptorAndHeaderBeforeTheBodyScan(bool support,
        int x, int y, bool wide, short speed, bool right, int slot, int mask, int work, bool lethal)
    {
        var target = support
            ? new X2ContactBox(662, 864, 0, -34, 6, 15, false)
            : new X2ContactBox(662, 866, 0, 0, 5, 16, false);
        int halfX = wide ? 24 : 13, halfY = wide ? 18 : 9;
        var shot = new X2ArmFlightActor((ushort)(0x10D8 + slot * 64), 0, 0, x << 8, y << 8,
            speed, 0, 0, 0, 0, (byte)(right ? 0x66 : 0x26), 0, mask == 0)
        {
            Group = 0x9E,
            PrimaryHitbox = mask == 0 ? new Box((x + (right ? -1 : 1) * (wide ? 9 : -3), y),
                (-halfX, -halfY), (halfX, halfY)) : null
        };
        Assert.Equal(work, target.WeaponScan(true, [shot], out bool depleted, (byte)(support ? 1 : 8)));
        Assert.Equal(lethal, depleted);
        Assert.Equal(work, target.WeaponScan(true, [shot with { Submitted = !shot.Submitted }],
            out bool alternate, (byte)(support ? 1 : 8)));
        Assert.Equal(lethal, alternate);
        Assert.Equal(356, target.WeaponScan(false, [shot], out bool blocked));
        Assert.False(blocked);
    }
}
