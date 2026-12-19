using XSharp.Enemies.X3;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void StepVictoroid(Entity actor, int ticks)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void VictoroidFiresOncePerRecoilAndChangesArmsAfterRecovery(int side)
    {
        Floor();
        Prepare(typeof(Victoroid));
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(VictoroidBullet).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(VictoroidBullet)) { Called = true };
        var player = Target();
        player.Origin = (100 + 70 * side, 100);
        var body = (Victoroid) Spawn(typeof(Victoroid));
        body.KillOnOffscreen = false;
        Vector initial = body.Origin;
        Assert.False(body.UsesGenericController);
        Assert.Equal(0, body.Script);
        StepVictoroid(body, 48);
        Assert.Equal(0, body.Script);
        StepVictoroid(body, 1);
        Assert.Equal(1, body.Script);
        StepVictoroid(body, 12);
        Assert.Equal(2, body.Script);
        StepVictoroid(body, 2);
        Assert.Equal(3, body.Script);
        Assert.Empty(engine.Entities.OfType<VictoroidBullet>());
        StepVictoroid(body, 1);
        var first = Assert.Single(engine.Entities.OfType<VictoroidBullet>());
        Assert.Equal(initial + (49 * side, -18), first.Origin);
        first.CreateResources();
        first.NotifySpawn();
        first.PostSpawn();
        first.KillOnOffscreen = false;
        Assert.Equal(new Vector(3 * side, 0), first.Velocity);
        Assert.Equal((FixedSingle) 14, first.CurrentAnimation.CurrentFrameBoundingBox.Width);
        StepVictoroid(first, 2);
        Assert.Equal(initial + (55 * side, -18), first.Origin);
        Assert.Equal((FixedSingle) 16, first.CurrentAnimation.CurrentFrameBoundingBox.Width);
        StepVictoroid(first, 93);
        Assert.False(first.MarkedToRemove);
        StepVictoroid(first, 1);
        Assert.True(first.MarkedToRemove);
        StepVictoroid(body, 19);
        Assert.Equal(0, body.Script);
        Assert.Equal(initial, body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        StepVictoroid(body, 63);
        Assert.Equal(0, body.Script);
        StepVictoroid(body, 1);
        Assert.Equal(5, body.Script);
        StepVictoroid(body, 16);
        Assert.DoesNotContain(engine.Entities.OfType<VictoroidBullet>(), b => b != first);
        StepVictoroid(body, 1);
        var second = Assert.Single(engine.Entities.OfType<VictoroidBullet>(), b => b != first);
        Assert.Equal(initial + (40 * side, -2), second.Origin);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(6, false)]
    [InlineData(1, true)]
    [InlineData(3, true)]
    public void VictoroidOnlyEvadesChargedBustersDuringWait(int weaponId, bool evade)
    {
        Floor();
        Prepare(typeof(Victoroid));
        Player player = Target();
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (Type type in new[] { typeof(Weapon), typeof(NativeX3Buster) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var body = (Victoroid) Spawn(typeof(Victoroid));
        Vector start = body.Origin;
        NativeX3Buster buster = engine.Entities.Create<NativeX3Buster>(new
        {
            PlayerOwner = player, WeaponId = (byte) weaponId, Origin = player.Origin
        });
        buster.Alive = true;

        StepVictoroid(body, 1);
        Assert.Equal(evade ? 9 : 0, body.Script);
        Assert.Equal(start, body.Origin);
        StepVictoroid(body, 1);
        Assert.Equal(evade ? 10 : 0, body.Script);
        Assert.Equal(start, body.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(evade ? -0x640 : 0)), body.Velocity);
        StepVictoroid(body, 1);
        Assert.Equal(start + (0, evade ? -6 : 0), body.Origin);
        Assert.Equal(new Vector(0, evade ? -6 : 0), body.Velocity);
    }
}
