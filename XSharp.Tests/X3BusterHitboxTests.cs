using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3OrdinaryFullChargeCanHitBehindXDuringPreparationAtTheOriginalInclusiveEdge(bool right)
    {
        engine.PlayerBuster = BusterProfile.X3;
        PrepareBusterSheet();
        Prepare(typeof(NotorBanger));
        PrepareSlidameDestruction();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var owner = Target();
        owner.Origin = (128, 128);
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(owner, owner.Origin);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        var shot = (NativeX3Buster) engine.ShootCharged(owner, owner.Origin).Target;
        StartArmWeapon(shot);
        shot.PreThink();
        shot.DoFrame();
        shot.PreThink();
        shot.DoFrame();
        Assert.True(shot.OriginalState.State == 0, $"{shot.OriginalState}; {shot.Origin}; camera={engine.Camera.Left},{engine.Camera.Top}; gun={owner.RequestedPhysicsOrigin}");
        Assert.Equal((byte) 0, shot.OriginalState.AnimationFrame);
        Assert.Equal((ushort) 0xB867, shot.OriginalState.HitboxAddress);
        Assert.Equal(40, shot.Hitbox.Width.Floor());
        Assert.Equal(32, shot.Hitbox.Height.Floor());
        Assert.Equal(right ? 117 : 99, shot.Hitbox.Left.Floor());
        Assert.Equal(right ? 157 : 139, shot.Hitbox.Right.Floor());
        var victim = Spawn(typeof(NotorBanger));
        victim.Health = 64;
        var localBox = victim.Hitbox - victim.Origin;
        victim.Origin = (right ? shot.Hitbox.Left - localBox.Right : shot.Hitbox.Right - localBox.Left, shot.Origin.Y);
        Assert.True(right ? victim.Origin.X < owner.Origin.X : victim.Origin.X > owner.Origin.X);
        Assert.True(shot.CanHit(victim)); // Original integer collision includes a touching edge.
        Vector edge = victim.Origin;
        victim.Origin += right ? Vector.LEFT_VECTOR : Vector.RIGHT_VECTOR;
        Assert.False(shot.CanHit(victim));
        victim.Origin = edge;
        shot.Hit(victim);
        Assert.Equal(55, victim.Health.Floor()); // Notor Banger receives 9 through row 03.
    }
}
