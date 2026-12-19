using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // The old entity contained only the common placement data. A named snapshot
    // maps the inherited members by declaring type, leaving new actor fields absent.
    private sealed class LegacyX2Body : ContentEnemy
    {
        public override EnemyDefinition Definition => PararoidV1.Data;
    }

    private sealed class LegacyX2Reader(Stream stream, Type actor) : EngineBinarySerializer(stream)
    {
        public override Type ResolveTypeName(string name) =>
            name == typeof(LegacyX2Body).AssemblyQualifiedName ? actor : base.ResolveTypeName(name);
    }

    private static ContentEnemy RestoreX2Placement(ContentEnemy source, Type target, bool named = true)
    {
        using var bytes = new MemoryStream();
        using var writer = new EngineBinarySerializer(bytes);
        if (named)
            writer.WriteSnapshotHeader();
        writer.WriteObject(source, ignoreItems: true);
        writer.WriteInt(0x78563412);
        bytes.Position = 0;
        using var reader = new LegacyX2Reader(bytes, target);
        Assert.Equal(named, reader.ReadSnapshotHeader());
        var restored = Assert.IsAssignableFrom<ContentEnemy>(reader.ReadObject(ignoreItems: true));
        Assert.Equal(0x78563412, reader.ReadInt());
        Assert.Equal(target, restored.GetType());
        return restored;
    }

    [Theory]
    [InlineData(typeof(BariteLaser), 0xC1, nameof(BariteLaser.CarrierMounted), true)]
    [InlineData(typeof(BariteLaser), 0xC1, nameof(BariteLaser.FixedHeight), true)]
    [InlineData(typeof(BariteLaser), 0xC1, nameof(BariteLaser.StartsRight), true)]
    [InlineData(typeof(Morgun), 0x40, nameof(Morgun.StartsRight), true)]
    [InlineData(typeof(GasPipe), 0xC0, nameof(GasPipe.StartsRight), true)]
    [InlineData(typeof(GasPipe), 0xC0, nameof(GasPipe.FlippedVertically), true)]
    [InlineData(typeof(Tubamail), 0x01, nameof(Tubamail.Descends), true)]
    [InlineData(typeof(Tubamail), 0x02, nameof(Tubamail.Descends), false)]
    [InlineData(typeof(CannonDriver), 1, nameof(CannonDriver.Deployment), CannonDriverDeployment.Stationary)]
    [InlineData(typeof(CannonDriver), 2, nameof(CannonDriver.Deployment), CannonDriverDeployment.AlternateStationary)]
    [InlineData(typeof(CannonDriver), 0x101, nameof(CannonDriver.Deployment), CannonDriverDeployment.Unsupported)]
    [InlineData(typeof(PararoidV1), 0x40, nameof(PararoidV1.StartFacingRight), true)]
    [InlineData(typeof(PararoidS38), 1, nameof(PararoidS38.Entrance), PararoidS38Entrance.Underground)]
    [InlineData(typeof(Refleczer), 7, nameof(Refleczer.BaseAim), RefleczerAim.Downward)]
    [InlineData(typeof(Refleczer), 7, nameof(Refleczer.MountedUpsideDown), true)]
    [InlineData(typeof(Refleczer), 7, nameof(Refleczer.StartFacingRight), true)]
    [InlineData(typeof(Slidame), 3, nameof(Slidame.EncounterLayout), SlidameLayout.StageNineUpper)]
    [InlineData(typeof(Slidame), 0x103, nameof(Slidame.EncounterLayout), SlidameLayout.Fallback)]
    public void X2LegacyPlacementRestoresTheMissingOptionAcrossSaveAndRespawn(
        Type type, ushort source, string option, object expected)
    {
        var old = new LegacyX2Body { Subtype = source };
        old.Initialize(new { Subtype = source });
        var property = type.GetProperty(option)!;
        var restored = RestoreX2Placement(old, type);
        Assert.Equal(expected, property.GetValue(restored));
        Assert.Equal((ushort) 0, restored.Subtype);
        restored.ResetFromInitParams();
        Assert.Equal(expected, property.GetValue(restored));
        Assert.Equal((ushort) 0, restored.Subtype);
        var again = RestoreX2Placement(restored, type);
        Assert.Equal(expected, property.GetValue(again));
        Assert.Equal((ushort) 0, again.Subtype);
    }

    [Fact]
    public void X2LegacyPlacementDoesNotReapplyTheMapPositionOrOverwriteExplicitDefaults()
    {
        var old = new Refleczer { Subtype = 7 };
        old.Initialize(new
        {
            Origin = new Vector(100, 200),
            Subtype = (ushort) 7,
            StartFacingRight = false,
            BaseAim = RefleczerAim.Upward
        });
        old.Origin = (127, 240);
        var restored = (Refleczer) RestoreX2Placement(old, typeof(Refleczer));
        Assert.Equal(new Vector(127, 240), restored.Origin);
        Assert.False(restored.StartFacingRight);
        Assert.True(restored.MountedUpsideDown);
        Assert.Equal(RefleczerAim.Upward, restored.BaseAim);
        restored.ResetFromInitParams();
        Assert.Equal(new Vector(100, 200), restored.Origin);
        Assert.Equal((ushort) 0, restored.Subtype);
        Assert.False(restored.StartFacingRight);
        Assert.True(restored.MountedUpsideDown);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2LegacyPlacementReadsEitherRawLocationAndPreservesAnExplicitFalse(bool named)
    {
        var fieldOnly = new GasPipe { Subtype = 0xC0 };
        fieldOnly.Initialize(new { StartsRight = false });
        var pipe = (GasPipe) RestoreX2Placement(fieldOnly, typeof(GasPipe), named);
        Assert.False(pipe.StartsRight);
        Assert.True(pipe.FlippedVertically);
        Assert.Equal((ushort) 0, pipe.Subtype);

        var configOnly = new Morgun();
        configOnly.Initialize(new { Subtype = (ushort) 0x40 });
        var morgun = (Morgun) RestoreX2Placement(configOnly, typeof(Morgun), named);
        Assert.True(morgun.StartsRight);
        Assert.Equal((ushort) 0, morgun.Subtype);
    }

    [Fact]
    public void X2LegacyPlacementLeavesUnrelatedActorsAlone()
    {
        var raw = new LegacyX2Body { Subtype = 0x40 };
        var restored = RestoreX2Placement(raw, typeof(LegacyX2Body));
        Assert.Equal((ushort) 0x40, restored.Subtype);
    }
}
