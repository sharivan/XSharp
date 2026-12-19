using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 2976, 352, PararoidS38Entrance.Assembly, true)]
    [InlineData(1, 4000, 1888, PararoidS38Entrance.Underground, true)]
    [InlineData(0, 4000, 1888, PararoidS38Entrance.Assembly, false)]
    [InlineData(1, 2976, 352, PararoidS38Entrance.Underground, false)]
    [InlineData(1, 4001, 1888, PararoidS38Entrance.Underground, false)]
    [InlineData(2, 2976, 352, PararoidS38Entrance.Unsupported, false)]
    [InlineData(0x101, 4000, 1888, PararoidS38Entrance.Unsupported, false)]
    public void PararoidS38PlacementSelectsOnlyTheReviewedEntrances(
        ushort source, int x, int y, PararoidS38Entrance entrance, bool matches)
    {
        var definition = Prepare(typeof(PararoidS38));
        var origin = new Vector(x, y) + new Vector(0.75, 0.25);
        Assert.NotNull(definition.PlacementParameters);
        var parameters = definition.PlacementParameters(source, origin);
        Assert.Null(parameters.GetType().GetProperty(nameof(PararoidS38.Subtype)));
        var body = engine.Entities.Create<PararoidS38>(parameters).Target;
        Assert.Equal(origin, body.Origin);
        Assert.Equal((ushort) 0, body.Subtype);
        Assert.Equal(entrance, body.Entrance);
        Assert.Equal(matches, body.MatchesEncounterPlacement);
    }

    [Theory]
    [InlineData(0, 2976, 352, 3022, 444, 4)]
    [InlineData(1, 4000, 1888, 4032, 2032, 7)]
    public void PararoidS38EntranceControlsChassisAndDetachedScript(
        ushort source, int x, int y, int parkedX, int parkedY, int script)
    {
        var definition = Prepare(typeof(PararoidS38));
        var origin = new Vector(x, y) + new Vector(0.75, 0.25);
        var body = engine.Entities.Create<PararoidS38>(definition.PlacementParameters(source, origin)).Target;
        body.Direction = Direction.RIGHT;
        var chassis = engine.Entities.Create<PararoidS38Junk>().Target;
        chassis.Initialize(body, origin);
        Assert.Equal(new Vector(parkedX, parkedY), chassis.Motion.Origin);
        Assert.Equal(Direction.LEFT, chassis.Motion.Facing);

        var free = engine.Entities.Create<PararoidS38Free>().Target;
        free.Initialize(body);
        Assert.Equal(script, free.Motion.Script);
        Assert.Equal(origin, free.Motion.Origin);

        var rebuilt = origin + new Vector(10, 20);
        chassis.Initialize(body, rebuilt, rebuilding: true);
        Assert.Equal(rebuilt, chassis.Motion.Origin);
        Assert.Equal(Direction.RIGHT, chassis.Motion.Facing);
    }
}
