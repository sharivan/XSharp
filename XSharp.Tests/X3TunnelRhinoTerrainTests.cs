using XSharp.Bosses.X3;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using static XSharp.Bosses.X3.TunnelRhinoControl;
using static XSharp.Bosses.X3.TunnelRhinoTerrain;

namespace XSharp.Tests;

public sealed class X3TunnelRhinoTerrainTests
{
    [Theory]
    [InlineData("07", 5888, 256, 5920, true)]
    [InlineData("12", 3840, 768, 3968, false)]
    public void EntryProbesFromMove62AndLandsOnMove66(string stage, int left, int top, int eventX, bool facingRight)
    {
        var map = X3BossTerrainFixture.Arena(stage);
        var body = new TunnelRhinoControl((eventX, top + 128));
        var input = new Input
        {
            Camera = (left, top), Player = (left + 64, top + 168), PlayerGrounded = true,
            Rematch = stage == "12", CorrectRoom = true,
            Probe = p => ResolveBody(p, body.StoredVelocity, map)
        };
        Assert.True(body.Tick(input).LockPlayer);
        body.Tick(input);
        Assert.Equal(facingRight, body.FacingRight);
        for (int move = 1; move <= 65; move++)
        {
            Assert.Equal(move >= 62, body.Tick(input).ProbeTerrain);
            Assert.Equal(Phase.Drop, body.State);
            Assert.Equal(new Vector(left + 208, top - 32 + 3 * move), body.Origin);
        }

        Assert.True(body.Tick(input).ProbeTerrain);
        Assert.Equal(Phase.Landing, body.State);
        Assert.Equal(20, body.TicksLeft);
        Assert.Equal(8, body.Selector);
        Assert.Equal(new Vector(left + 208, top + 168), body.Origin);
        Assert.Equal(new Vector(0, 3), body.StoredVelocity);
    }

    [Theory]
    [InlineData("07", 5888, 256, CollisionData.DOOR)]
    [InlineData("12", 3840, 768, CollisionData.SOLID)]
    public void BodyUsesOffsetCenterAndChecksFloorAtCorrectedX(string stage, int left, int top, CollisionData entrance)
    {
        var map = X3BossTerrainFixture.Arena(stage);
        Assert.Equal(entrance, map(left + 15, top + 165));
        Assert.False(ResolveBody((left + 208, top + 164), (0, 3), map).Ground);
        Assert.Equal(new Terrain(true, false, (0, 3)), ResolveBody((left + 208, top + 165), (0, 3), map));
        Assert.Equal(new Terrain(true, true, (2, 0)), ResolveBody((left + 44, top + 168), (-4, 3), map));
        Assert.Equal(new Terrain(true, true, (-4, 0)), ResolveBody((left + 213, top + 168), (5, 3), map));
        Assert.Equal(new Terrain(true, false, (0, 0)), ResolveBody((left + 209, top + 168), (5, 3), map));
    }

    [Theory]
    [InlineData("07", 5888, 256, 16)]
    [InlineData("12", 3840, 768, 32)]
    public void SpreadUsesWideHorizontalAndNarrowAngledDrills(string stage, int left, int top, int ceiling)
    {
        var map = X3BossTerrainFixture.Arena(stage);
        var input = new DrillInput { ProbeTerrain = d => ResolveDrill(d, map) };
        var horizontal = new Drill(DrillKind.Spread, 1, (left + 186, top + 168), true);
        horizontal.Tick();
        horizontal.Tick();
        horizontal.Tick(input);
        Assert.Equal(new Vector(left + 227, top + 160), horizontal.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(128), horizontal.Velocity.X);

        var angled = new Drill(DrillKind.Spread, 2, (left + 114, top + ceiling + 33), true);
        angled.Tick();
        angled.Tick();
        angled.Tick(input);
        Assert.Equal(FixedSingle.FromSubpixels((top + ceiling + 10) * 256 - 361), angled.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(-90), angled.Velocity.Y);
    }

    [Fact]
    public void LinePreservesFractionOnFirstWallContact()
    {
        var map = X3BossTerrainFixture.Arena("07");
        var input = new DrillInput { ProbeTerrain = d => ResolveDrill(d, map) };
        var drill = new Drill(DrillKind.Line, 3, (6068, 424), true);
        for (int i = 0; i < 2 + 160 + 3; i++)
            drill.Tick(input);
        Assert.Equal(new Vector(6115.5, 416), drill.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(192), drill.Velocity.X);
        drill.Tick(input);
        Assert.Equal(new Vector(6115.5, 416), drill.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(80), drill.Velocity.X);
    }

    [Fact]
    public void CarryRetiresOnSimultaneousDoorAndFloorCorrection()
    {
        var map = X3BossTerrainFixture.Arena("07");
        Terrain hit = default;
        var input = new DrillInput { ProbeTerrain = d => hit = ResolveDrill(d, map) };
        var drill = new Drill(DrillKind.Carry, 0, (5941, 432), false);
        drill.Tick();
        drill.Tick();
        for (int i = 0; i < 29; i++)
            Assert.Equal(DrillEffect.MovePlayer, drill.Tick(input));
        Assert.Equal(new Vector(5912, 424.75), drill.Origin);
        Assert.Equal(DrillEffect.Retire, drill.Tick(input));
        Assert.Equal(new Terrain(true, true, (1, 3)), hit);
        Assert.Equal(new Vector(5912, 431.25), drill.Origin);
    }
}
