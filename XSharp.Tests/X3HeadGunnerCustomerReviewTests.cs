using System.Reflection;
using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private HeadGunnerCustomer SpawnCustomGunner()
    {
        Prepare(typeof(HeadGunnerCustomer));
        var shot = typeof(HeadGunnerShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[shot.AssemblyQualifiedName!] =
            new PrecacheAction(shot) { Called = true };
        Target();
        return (HeadGunnerCustomer) Spawn(typeof(HeadGunnerCustomer));
    }

    [Theory]
    [InlineData(true, 150, 100, 340)]
    [InlineData(false, 50, 100, -356)]
    [InlineData(true, 150, 60, 380)]
    [InlineData(false, 50, 60, -396)]
    // The complement at $07:C6F7 puts the sign boundary one pixel past the muzzle.
    [InlineData(true, 104, 100, 12)]
    [InlineData(true, 105, 100, -20)]
    [InlineData(true, 4201, 100, -32748)]
    public void HeadGunnerCustomerBallisticLaunchUsesTheSignedWordAndHeightCorrection(
        bool right, int targetX, int targetY, int speed)
    {
        var gunner = SpawnCustomGunner();
        gunner.Origin = (100, 100);
        gunner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        var commands = new List<byte>();
        engine.NativeSoundRequested += request => commands.Add(request.Command);
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(gunner, [new Vector(targetX, targetY)]);

        var shot = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        Assert.True(shot.IsBallistic);
        Assert.Equal(new Vector(right ? 104 : 96, 80), shot.Origin);
        var launch = new Vector(FixedSingle.FromSubpixels(speed), -5);
        Assert.Equal(launch, shot.LaunchVelocity);
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(launch, shot.Velocity);
        Assert.Equal(21, shot.AnimationFrame);
        Assert.Equal(new byte[] { 0x42 }, commands);
    }

    [Fact]
    public void HeadGunnerCustomerVolleyFiresThreeRoundsThenSpendsOneIntervalRecovering()
    {
        var gunner = SpawnCustomGunner();
        gunner.Direction = Direction.RIGHT;
        Assert.True(gunner.IsCustom);
        Assert.False(gunner.UsesGenericController);
        Assert.Equal(18, (int) gunner.Health);
        Assert.Equal(6, (int) gunner.ContactDamage);
        var commands = new List<byte>();
        engine.NativeSoundRequested += request => commands.Add(request.Command);
        var launches = new List<int>();
        for (int tick = 1; tick <= 400; tick++)
        {
            int count = commands.Count;
            gunner.PreThink();
            gunner.DoFrame();
            gunner.PostThink();
            if (commands.Count == count || commands[^1] != 0x42) continue;
            Assert.Equal(6, gunner.AnimationSelector);
            launches.Add(tick);
        }
        Assert.Equal(new[] { 256, 304, 352 }, launches);
        Assert.Equal(new byte[] { 0x13, 0x13, 0x42, 0x42, 0x42 }, commands);
        Assert.Equal(3, engine.Entities.OfType<HeadGunnerShot>().Count(shot => shot.IsBallistic));
        Assert.Equal(0, gunner.ActionCode);
        Assert.Equal(64, gunner.AttackTicks);
        Assert.Equal(3, gunner.RemainingRounds);
    }
}
