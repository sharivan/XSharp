using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using Xunit;
using Batton = XSharp.Enemies.X1.BattonBone;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, 10, true)]
    [InlineData(true, 10, true)]
    [InlineData(true, 12, false)]
    public void BattonBoneChecksWeaponContactOnceBeforeCameraRetirement(bool outside, int shotOffset, bool hits)
    {
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        engine.Camera.SetOrigin(128, 128, false);
        var player = Target();
        Prepare(typeof(Batton));
        var bat = (Batton) Spawn(typeof(Batton));
        bat.SpawnOnCameraColumn = true;
        bat.CameraEventSlotAddress = 0x0E68;
        bat.KillOnOffscreen = true;
        if (outside)
            bat.Origin = (800, 100);

        var weapon = HitNotificationProbe();
        typeof(Weapon).GetProperty("Shooter")!.SetValue(weapon, player);
        // Closed Bone's half-width is 7 ($86:CF0F), the probe's is 4.
        weapon.Origin = bat.Origin + (shotOffset, 0);
        Assert.True(bat.OwnsWeaponCollisionPass);
        Assert.Equal(hits, weapon.CanHit(bat));

        bat.PreThink();
        bat.DoFrame();
        bat.PostThink();

        Assert.Equal(hits ? 1 : 0, weapon.HitNotifications);
        Assert.Equal(hits ? 1 : 0, weapon.AcceptedCallbacks);
        Assert.Equal(hits ? 1 : 2, bat.Health.Floor());
        Assert.Equal(outside, bat.KilledOnOffscreen);
        Assert.Equal(outside, bat.MarkedToRemove);
    }
}
