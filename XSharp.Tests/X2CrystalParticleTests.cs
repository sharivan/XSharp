using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(12, -33, 0, -1)]
    [InlineData(12, -32, 0, -2)]
    [InlineData(-20, 0, -2, 0)]
    [InlineData(0, 36, 0, 1)]
    [InlineData(23, -33, 0, 0)]
    public void X2CrystalParticleCopiesTheWeaponContactAfterTheGunRequest(int dx, int dy, int pushX, int pushY)
    {
        var (player, block) = SettledCrystal();
        var requested = block.Origin.RoundToFloor() + new Vector(dx + 0.75, dy + 0.25);
        player.Origin = requested;
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(player, requested);
        typeof(Player).GetField("armMotionIntegrated", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(player, true);
        VisitClimbable(block);
        var corrected = requested + new Vector(pushX, pushY);
        Assert.Equal(corrected, player.Origin);
        Assert.Equal(requested, player.ArmAttachmentOrigin);

        var particle = new ChargingEffect { Charger = player };
        var slot = new SnesObjectSlot(0xB48, 0x30, 0xA0);
        particle.BindX2Particle(slot);
        Assert.Equal(slot.ApplyFractions(corrected), particle.Origin);

        // The effect's next read must not reapply this visit's correction.
        player.Tick(Keys.NONE);
        particle.BindX2Particle(slot);
        Assert.Equal(slot.ApplyFractions(player.ArmAttachmentOrigin), particle.Origin);
    }
}
