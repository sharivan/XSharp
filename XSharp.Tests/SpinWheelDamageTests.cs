using System.Reflection;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    //06:F40A/F4C8, columns0A/13. These are receiver resistance entries,
    // not the weapon's generic two-point fallback for custom enemies.
    [Theory]
    [InlineData(typeof(XSharp.Enemies.X2.DiskBoy08), false, 5)]
    [InlineData(typeof(XSharp.Enemies.X2.DiskBoy08), true, 10)]
    [InlineData(typeof(XSharp.Enemies.X2.CannonDriver), false, 25)]
    [InlineData(typeof(XSharp.Enemies.X2.CannonDriver), true, 50)]
    public void SpinWheelUsesTheReviewedNativeReceiverDamageColumn(Type type, bool charged, int damage)
    {
        Prepare(type);
        var enemy = type == typeof(XSharp.Enemies.X2.CannonDriver) ? SpawnStationaryCannonDriver() : Spawn(type);
        var weapon = new X2SpinWheelWeapon { Charged = charged };
        var resolver = type.GetMethod("GetWeaponDamage", BindingFlags.Instance | BindingFlags.NonPublic)!;
        Assert.Equal((FixedSingle)damage, (FixedSingle)resolver.Invoke(enemy, [weapon, (FixedSingle)2])!);
    }
}
