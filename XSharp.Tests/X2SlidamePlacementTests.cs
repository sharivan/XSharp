using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, SlidameLayout.Intro, 0)]
    [InlineData(1, SlidameLayout.StageNineBottom, 1)]
    [InlineData(2, SlidameLayout.StageNineLower, 2)]
    [InlineData(3, SlidameLayout.StageNineUpper, 3)]
    [InlineData(4, SlidameLayout.StageNineTop, 4)]
    [InlineData(5, SlidameLayout.Fallback, 0)]
    [InlineData(0x100, SlidameLayout.Fallback, 0)]
    [InlineData(0x103, SlidameLayout.Fallback, 0)]
    [InlineData(0xFFFF, SlidameLayout.Fallback, 0)]
    public void SlidamePlacementSelectsAnEncounterLayout(int source, SlidameLayout expected, int fieldRow)
    {
        var definition = Prepare(typeof(Slidame));
        ContentEnemyRegistration.Register(engine.Content, OriginalGame.X2, [definition]);
        Vector origin = (100.5, 700.5);
        var parameters = definition.PlacementParameters((ushort) source, origin);
        Assert.Null(parameters.GetType().GetProperty(nameof(Slidame.Subtype)));
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x04, engine, (ushort) source, origin, out var result));
        var body = Assert.IsType<Slidame>(result);
        Assert.Equal(expected, body.EncounterLayout);
        Assert.Equal(fieldRow, body.Variant);
        Assert.Equal((ushort) 0, body.Subtype);
        Assert.Equal(origin, body.Origin);
        Assert.True(body.SpawnOnNear);
        Assert.False(body.UsesGenericController);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(5, false)]
    [InlineData(0x100, false)]
    public void SlidamePlacementFallbackCannotStartAnIntroMapReset(int source, bool restores)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.World))!.SetValue(engine, new World(4, 32));
        Set("partition", new Partition<Entity>(new Box(0, 0, 8192, 1024), 4, 32));
        Floor();
        SetSlidamePackage(lastMapId: 21);
        var body = SpawnSlidame((ushort) source, (6528, 688));
        Target().Origin = (100, 100);

        // The camera is outside the encounter. Only the recognized layout may
        // use the native exit program, even at the exact Intro coordinates.
        TickSlidame(body);
        Assert.Equal(restores, body.RestoringTerrain);
        Assert.False(body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<SlidameSideDevice>());
    }
}
