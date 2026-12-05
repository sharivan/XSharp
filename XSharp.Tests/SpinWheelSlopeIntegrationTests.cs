using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, false, true)]
    [InlineData(false, true, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(true, true, true)]
    public void NativeSpinWheelTraversesAnEntireContinuousRampInBothDirections(bool gentle, bool descending, bool right)
    {
        CollisionData[] materials = (gentle, descending) switch
        {
            (false, false) => [CollisionData.SLOPE_16_8, CollisionData.SLOPE_8_0],
            (false, true) => [CollisionData.SLOPE_0_8, CollisionData.SLOPE_8_16],
            (true, false) => [CollisionData.SLOPE_16_12, CollisionData.SLOPE_12_8, CollisionData.SLOPE_8_4, CollisionData.SLOPE_4_0],
            _ => [CollisionData.SLOPE_0_4, CollisionData.SLOPE_4_8, CollisionData.SLOPE_8_12, CollisionData.SLOPE_12_16]
        };
        var layout = engine.World.ForegroundLayout; int end = 128 + materials.Length * 16;
        for (int x = 64; x < 320; x += 16)
        {
            int top = x < 128 ? (descending ? 176 : 192) : x >= end ? (descending ? 192 : 176) : 192;
            for (int y = top; y <= 224; y += 16) layout.AddMap((x, y), CollisionData.SOLID2);
        }
        for (int i = 0; i < materials.Length; i++) layout.AddMap((128 + i * 16, 176), materials[i]);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(X2SpinWheelWeapon).AssemblyQualifiedName!] = new PrecacheAction(typeof(X2SpinWheelWeapon)) { Called = true };
        X2SpinWheelWeapon wheel = engine.Entities.Create<X2SpinWheelWeapon>(new { Origin = new Vector(right ? 112 : end + 16, 140), Direction = right ? Direction.RIGHT : Direction.LEFT });
        var collider = (SpriteCollider)typeof(Sprite).GetMethod("CreateWorldCollider", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(wheel, null)!;
        typeof(Sprite).GetField("worldCollider", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(wheel, collider);
        var control = new X2SpinWheelControl(); control.Begin(wheel.Origin, right); bool reached = false, rolling = false;
        for (int update = 0; update < 180 && control.Alive; update++)
        {
            control.Step(wheel, 0, 0, update); wheel.Origin = control.Origin;
            rolling |= control.Snapshot.Phase == 4;
            if (right ? wheel.Origin.X >= end + 9 : wheel.Origin.X <= 119) { reached = true; break; }
            Assert.False(control.Snapshot.Phase == 6, $"Native wheel stalled on {string.Join(',', materials)} at {wheel.Origin}, update{update}.");
        }
        Assert.True(rolling); Assert.True(reached, $"Wheel did not finish ramp: {control.Snapshot}");
    }
    [Theory]
    [InlineData(CollisionData.SLOPE_16_8, true)]
    [InlineData(CollisionData.SLOPE_16_8, false)]
    [InlineData(CollisionData.SLOPE_8_0, true)]
    [InlineData(CollisionData.SLOPE_8_0, false)]
    [InlineData(CollisionData.SLOPE_8_16, true)]
    [InlineData(CollisionData.SLOPE_8_16, false)]
    [InlineData(CollisionData.SLOPE_0_8, true)]
    [InlineData(CollisionData.SLOPE_0_8, false)]
    [InlineData(CollisionData.SLOPE_16_12, true)]
    [InlineData(CollisionData.SLOPE_16_12, false)]
    [InlineData(CollisionData.SLOPE_12_8, true)]
    [InlineData(CollisionData.SLOPE_12_8, false)]
    [InlineData(CollisionData.SLOPE_8_4, true)]
    [InlineData(CollisionData.SLOPE_8_4, false)]
    [InlineData(CollisionData.SLOPE_4_0, true)]
    [InlineData(CollisionData.SLOPE_4_0, false)]
    [InlineData(CollisionData.SLOPE_12_16, true)]
    [InlineData(CollisionData.SLOPE_12_16, false)]
    [InlineData(CollisionData.SLOPE_8_12, true)]
    [InlineData(CollisionData.SLOPE_8_12, false)]
    [InlineData(CollisionData.SLOPE_4_8, true)]
    [InlineData(CollisionData.SLOPE_4_8, false)]
    [InlineData(CollisionData.SLOPE_0_4, true)]
    [InlineData(CollisionData.SLOPE_0_4, false)]
    public void SpinWheelGroundContactDoesNotTreatTheSlopeFootBandAsAWall(CollisionData material, bool right)
    {
        engine.World.ForegroundLayout.AddMap((128, 128), material);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(X2SpinWheelWeapon).AssemblyQualifiedName!] = new PrecacheAction(typeof(X2SpinWheelWeapon)) { Called = true };
        X2SpinWheelWeapon wheel = engine.Entities.Create<X2SpinWheelWeapon>(new { Origin = new Vector(136, 96), Direction = right ? Direction.RIGHT : Direction.LEFT });
        // Exercise the production terrain adapter without graphics/audio resources.
        var collider = (SpriteCollider)typeof(Sprite).GetMethod("CreateWorldCollider", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(wheel, null)!;
        typeof(Sprite).GetField("worldCollider", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(wheel, collider);
        Assert.True(collider.TryMoveContactFloor(64)); wheel.Origin = collider.Box.Origin;
        Assert.True(wheel.WorldCollider.LandedOnSlope);
        var start = wheel.Origin;
        var contact = ((IX2SpinWheelTerrain)wheel).Resolve(start + (right ? 4 : -4, 0.25), (right ? 4 : -4, 0.25), false);
        Assert.Equal(right ? 1 : -1, (contact.Origin.X - start.X).Signal);
        Assert.True(contact.Floor);
        Assert.False(contact.Wall, $"Slope {material} {(right ? "right" : "left")} falsely entered the native wall-stall path at {contact.Origin}.");
    }
}
