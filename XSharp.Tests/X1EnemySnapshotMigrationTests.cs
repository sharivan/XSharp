using System.Reflection;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // The named reader bypasses constructors and leaves absent or incompatible
    // fields at their CLR defaults. Recreate those defaults before the engine's
    // post-resolve callback without serializing a modern object as an old one.
    private static void ClearX1SnapshotField(object actor, Type type, string name) =>
        type.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(actor, null);

    [Theory]
    [InlineData(typeof(SlideCannon), Direction.RIGHT, 1)]
    [InlineData(typeof(SlideCannonBase), Direction.LEFT, 0)]
    public void X1SnapshotMigrationRestoresTheMissingSlideControlOnce(Type type, Direction facing, int frame)
    {
        Prepare(type);
        var actor = Spawn(type);
        actor.Direction = facing;
        actor.CurrentAnimationName = "Idle";
        actor.Animations.Items.Single(a => a.Name == "Original").Name = "Unused";
        actor.CollisionData = CollisionData.SOLID;
        ClearX1SnapshotField(actor, type, "<OriginalControl>k__BackingField");
        var origin = actor.Origin;
        int population = engine.Entities.Count;

        var listener = Assert.IsAssignableFrom<IEntitySnapshotListener>(actor);
        listener.OnSnapshotRestored();
        var control = actor is SlideCannon gun ? gun.OriginalControl : ((SlideCannonBase)actor).OriginalControl;
        Assert.Equal(origin, control.Origin);
        Assert.Equal(facing == Direction.RIGHT, control.FacesRight);
        Assert.Equal(90, control.Timer);
        Assert.Equal(frame, control.Frame);
        Assert.Equal("Original", actor.CurrentAnimationName);
        Assert.Equal(frame, actor.CurrentAnimation.CurrentFrame);
        Assert.Equal(type == typeof(SlideCannon) ? CollisionData.NONE : CollisionData.SOLID, actor.CollisionData);
        Assert.False(actor.CheckCollisionWithWorld);
        Assert.False(actor.CheckCollisionWithSolidSprites);
        Assert.Equal(population, engine.Entities.Count);

        StepSlideCannonReview(actor);
        listener.OnSnapshotRestored();
        Assert.Same(control, actor is SlideCannon cannon ? cannon.OriginalControl : ((SlideCannonBase)actor).OriginalControl);
        Assert.Equal(89, control.Timer);
        Assert.Single(actor.Animations.Items, a => a.Name == "Original");
    }

    [Fact]
    public void X1SnapshotMigrationRebuildsMoleBorerAnimationWithoutRespawning()
    {
        Prepare(typeof(MoleBorer));
        Target();
        var body = (MoleBorer)Spawn(typeof(MoleBorer));
        body.Health = 11;
        ClearX1SnapshotField(body, typeof(OriginalAnimatedEnemy), "OriginalAnimation");
        var listener = Assert.IsAssignableFrom<IEntitySnapshotListener>(body);
        listener.OnSnapshotRestored();
        StepSlideCannonReview(body);
        Assert.Equal(MoleBorerPhase.Walking, body.Phase);
        Assert.Equal(11, body.Health.Floor());
        Assert.Equal("Original", body.CurrentAnimationName);
        listener.OnSnapshotRestored();
        Assert.Equal(MoleBorerPhase.Walking, body.Phase);
    }

    [Theory]
    [InlineData(69, 0)]
    [InlineData(70, 12)]
    public void X1SnapshotMigrationRebuildsOnlyEmergedPlantyBodies(int tick, int width)
    {
        Prepare(typeof(Planty));
        Target().Origin = (50, 100);
        var plant = (Planty)Spawn(typeof(Planty));
        AdvancePlanty(plant, tick);
        ClearX1SnapshotField(plant, typeof(Planty), "body");
        Assert.IsAssignableFrom<IEntitySnapshotListener>(plant).OnSnapshotRestored();
        Assert.Equal(width, plant.Hitbox.Width.Floor());
        Assert.Equal(width != 0, plant.AcceptShots);
        Assert.Equal(tick, plant.ControllerAge);
    }

    [Fact]
    public void X1SnapshotMigrationRecoversThePatrolAnchorFromTheSavedPlacement()
    {
        var roller = SpawnRollingGabyoall(200, 0);
        AdvanceRollingGabyoall(roller, 10);
        ClearX1SnapshotField(roller, typeof(RollingGabyoall), "homeX");
        Assert.IsAssignableFrom<IEntitySnapshotListener>(roller).OnSnapshotRestored();
        AdvanceRollingGabyoall(roller, 54);
        Assert.Equal(new Vector(148, 100), roller.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-192), roller.Velocity.X);
    }
}
