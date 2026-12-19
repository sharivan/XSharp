using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(typeof(ArmorSoldier), 0x80, nameof(ArmorSoldier.StartsArmored), true)]
    [InlineData(typeof(ArmorSoldierPilot), 0, nameof(ArmorSoldier.StartsArmored), false)]
    [InlineData(typeof(DodgeBlaster), 0x40, nameof(DodgeBlaster.StartFacingRight), true)]
    [InlineData(typeof(DodgeBlaster), 0x80, nameof(DodgeBlaster.StartFacingRight), false)]
    [InlineData(typeof(Flamer), 0x80, nameof(Flamer.FollowsCarrier), true)]
    [InlineData(typeof(Flamer), 0x80, nameof(Flamer.IsFlameSegment), false)]
    [InlineData(typeof(Flamer), 0x81, nameof(Flamer.IsFlameSegment), true)]
    [InlineData(typeof(BallDeVoux), 0x100, nameof(BallDeVoux.Entry), BallDeVouxEntry.FallingLeft)]
    [InlineData(typeof(BallDeVoux), 0x7F, nameof(BallDeVoux.Entry), BallDeVouxEntry.FallingTowardPlayer)]
    [InlineData(typeof(BallDeVoux), 0x80, nameof(BallDeVoux.Entry), BallDeVouxEntry.RollingTowardPlayer)]
    [InlineData(typeof(Creeper), 0, nameof(Creeper.LaunchSpeed), CreeperLaunchSpeed.Fast)]
    [InlineData(typeof(Creeper), 1, nameof(Creeper.LaunchSpeed), CreeperLaunchSpeed.Medium)]
    [InlineData(typeof(Creeper), 2, nameof(Creeper.LaunchSpeed), CreeperLaunchSpeed.Slow)]
    [InlineData(typeof(Creeper), 0x101, nameof(Creeper.LaunchSpeed), CreeperLaunchSpeed.Unsupported)]
    [InlineData(typeof(RayField), 0x39, nameof(RayField.Pattern), RayFieldPattern.Alternating)]
    [InlineData(typeof(RayField), 0x39, nameof(RayField.DelayedCharge), true)]
    [InlineData(typeof(RayField), 0x39, nameof(RayField.TriggersSpecialEvent), true)]
    [InlineData(typeof(RayField), 10, nameof(RayField.Pattern), RayFieldPattern.Unsupported)]
    public void X1PlacementDecodesOnlyAtTheFactory(Type type, ushort source, string option, object expected)
    {
        var definition = Prepare(type);
        Vector origin = new(120, 140);
        var actor = ContentEnemyRegistration.Create(engine, definition, source, origin);
        Assert.Equal(type, actor.GetType());
        Assert.Equal(origin, actor.Origin);
        Assert.True(actor.SpawnOnNear);
        Assert.Equal((ushort) 0, actor.Subtype);
        Assert.Equal(expected, type.GetProperty(option)!.GetValue(actor));
        actor.ResetFromInitParams();
        Assert.Equal((ushort) 0, actor.Subtype);
        Assert.Equal(expected, type.GetProperty(option)!.GetValue(actor));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1PlacementMigratesBothLegacyCopiesWithoutResettingPositionOrExplicitOptions(bool named)
    {
        var field = new RayField { Subtype = 0x38 };
        field.Initialize(new { Subtype = (ushort) 2, Origin = new Vector(100, 50), DelayedCharge = false });
        field.Origin = (110, 74);
        var restored = RestoreX1Placement(field, named);
        Assert.Equal(new Vector(110, 74), restored.Origin);
        Assert.Equal(RayFieldPattern.Alternating, restored.Pattern);
        Assert.False(restored.DelayedCharge);
        Assert.True(restored.TriggersSpecialEvent);
        Assert.Equal((ushort) 0, restored.Subtype);
        restored.ResetFromInitParams();
        Assert.Equal(new Vector(100, 50), restored.Origin);
        Assert.Equal((ushort) 0, restored.Subtype);
        var again = RestoreX1Placement(restored, named);
        Assert.Equal(RayFieldPattern.Alternating, again.Pattern);
        Assert.False(again.DelayedCharge);
        Assert.True(again.TriggersSpecialEvent);

        var oldChild = new Creeper { Subtype = 2 };
        Assert.Equal(CreeperLaunchSpeed.Slow, RestoreX1Placement(oldChild, named).LaunchSpeed);
        var configured = new Creeper { Subtype = 2, LaunchSpeed = CreeperLaunchSpeed.Fast };
        Assert.Equal(CreeperLaunchSpeed.Fast, RestoreX1Placement(configured, named).LaunchSpeed);

        var soldier = new ArmorSoldier();
        soldier.Initialize(new { Subtype = (ushort) 0x80 });
        var pilot = RestoreX1Placement(soldier, named);
        Assert.True(pilot.StartsArmored);
        Assert.False(pilot.Armored);
        Assert.Equal((ushort) 0, pilot.Subtype);

        var ground = RestoreX1Placement(new GroundSineFaller { Subtype = 255 }, named);
        Assert.Equal((ushort) 0, ground.Subtype);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1PlacementCarrierMotionRetainsTheLegacyByteAcrossBothSnapshotFormats(bool named)
    {
        var motion = new FlamerMotion((100.25, 200.5), Direction.LEFT, true);
        using var stream = new MemoryStream();
        using var serializer = new XSharp.Serialization.BinarySerializer(stream);
        if (named)
            serializer.WriteSnapshotHeader();
        serializer.WriteObject(motion);
        serializer.WriteInt(0x421047);
        stream.Position = 0;
        Assert.Equal(named, serializer.ReadSnapshotHeader());
        motion = Assert.IsType<FlamerMotion>(serializer.ReadObject());
        Assert.Equal(0x421047, serializer.ReadInt());
        motion.Advance(motion.Origin, (600, 600), (_, _, _) => false, (160, 90));
        Assert.Equal(new Vector(160.25, 71.5), motion.Origin);
        Assert.Equal(200, motion.History(1));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1PlacementDirectCreeperMigratesBeforeSpawnAndKeepsAnExplicitDefault(bool explicitSpeed)
    {
        Prepare(typeof(Creeper));
        var child = engine.Entities.Create<Creeper>(new { Origin = new Vector(90, 90), Subtype = (ushort) 2 }).Target;
        child.NativeSpawnFacingRight = true;
        if (explicitSpeed)
            child.LaunchSpeed = CreeperLaunchSpeed.Fast;
        child.Spawn();
        child.CreateResources();
        child.NotifySpawn();
        child.PostSpawn();
        Assert.Equal((ushort) 0, child.Subtype);
        Assert.Equal(explicitSpeed ? CreeperLaunchSpeed.Fast : CreeperLaunchSpeed.Slow, child.LaunchSpeed);
        Assert.Equal(explicitSpeed ? 512 : 128, child.NativeState.VelocityX);
    }

    private static T RestoreX1Placement<T>(T actor, bool named) where T : ContentEnemy
    {
        using var bytes = new MemoryStream();
        using var writer = new EngineBinarySerializer(bytes);
        if (named)
            writer.WriteSnapshotHeader();
        writer.WriteObject(actor, ignoreItems: true);
        writer.WriteInt(0x78563412);
        bytes.Position = 0;
        using var reader = new EngineBinarySerializer(bytes);
        Assert.Equal(named, reader.ReadSnapshotHeader());
        var restored = Assert.IsType<T>(reader.ReadObject(ignoreItems: true));
        Assert.Equal(0x78563412, reader.ReadInt());
        return restored;
    }

    [Theory]
    [InlineData(4, CreeperLaunchSpeed.Fast)]
    [InlineData(5, CreeperLaunchSpeed.Medium)]
    [InlineData(9, CreeperLaunchSpeed.Medium)]
    [InlineData(10, CreeperLaunchSpeed.Slow)]
    public void X1PlacementMadPeckerPassesLaunchSpeedToTheChild(int draw, CreeperLaunchSpeed expected)
    {
        var control = new MadPeckerControl();
        control.Reset();
        int draws = 0;
        MadPeckerStep Tick() => control.Step(true, 0, true, () => { draws++; return (ushort) draw; });
        Tick();
        for (int i = 0; i < 17; i++)
            Assert.False(Tick().CreateChild);
        var step = Tick();
        Assert.True(step.CreateChild);
        Assert.Equal(expected, step.LaunchSpeed);
        Assert.Equal(1, draws);
    }
}
